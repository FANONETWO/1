"""Small procedural 2D drawing primitives. Coordinates and widths are in design units."""
from dataclasses import dataclass
from hashlib import blake2b
import math
import random

import numpy as np
from PIL import Image, ImageDraw, ImageFilter


@dataclass(frozen=True)
class Style:
    ink: str = "#253335"
    jitter: float = 0
    step: float = 5
    echo: bool = False
    grain: float = 0
    rim: int = 0
    depth: int = 0
    edge: str = "#fffaf0"
    core: str = "#b98957"
    shadow: bool = False


def seed_for(seed, key):
    return int.from_bytes(blake2b(f"{seed}/{key}".encode(), digest_size=8).digest(), "big")


def place(point, origin, anchor=(0, 0), scale=(1, 1), degrees=0):
    """Map local point to a y-down canvas; positive angles turn clockwise."""
    x, y = ((value - a) * s for value, a, s in zip(point, anchor, scale))
    t = math.radians(degrees)
    c, s = math.cos(t), math.sin(t)
    return origin[0] + c*x - s*y, origin[1] + s*x + c*y


def ellipse(cx, cy, rx, ry, count=40):
    return [(cx + rx*math.cos(i*math.tau/count), cy + ry*math.sin(i*math.tau/count))
            for i in range(count)]


class Drawing:
    def __init__(self, size, style, seed=1, supersample=3):
        self.style, self.seed, self.s = style, seed, supersample
        self.size = tuple(size)
        self.surface = Image.new("RGBA", tuple(v*self.s for v in size))
        self.pen = ImageDraw.Draw(self.surface)

    def _stroke_points(self, key, points):
        rng = random.Random(seed_for(self.seed, key))
        result = [points[0]]
        for (x, y), (u, v) in zip(points, points[1:]):
            dx, dy = u-x, v-y
            length = math.hypot(dx, dy)
            if length == 0:
                continue
            count = max(1, math.ceil(length/self.style.step)) if self.style.jitter else 1
            for j in range(1, count):
                d = rng.uniform(-self.style.jitter, self.style.jitter)/length
                result.append((x + dx*j/count - dy*d, y + dy*j/count + dx*d))
            result.append((u, v))
        return [(round(x*self.s), round(y*self.s)) for x, y in result]

    def _ink(self, points, width, color):
        if width <= 0:
            return
        w = max(1, round(width*self.s))
        if self.style.echo and width >= 2:
            delta = round(.68*self.s)
            self.pen.line([(x+delta, y+delta) for x,y in points], "#827766", w, joint="curve")
        self.pen.line(points, color or self.style.ink, w, joint="curve")

    def line(self, key, points, width=1.5, color=None):
        self._ink(self._stroke_points(key, list(points)), width, color)

    def panel(self, key, points, fill, width=2.4, color=None):
        points = list(points)
        path = self._stroke_points(key, points + [points[0]])
        self.pen.polygon(path, fill)
        self._ink(path, width, color)

    def _texture(self):
        if not self.style.grain:
            return self.surface.copy()
        rgb = np.array(self.surface)
        h, w = rgb.shape[:2]
        rng = np.random.default_rng(seed_for(self.seed, "surface"))
        coarse = rng.normal(size=((h+4)//5, (w+4)//5)).repeat(5, 0).repeat(5, 1)
        noise = (rng.normal(size=(h,w)) + .45*coarse[:h,:w])*self.style.grain
        rgb[:,:,:3] = np.clip(rgb[:,:,:3] + noise[:,:,None], 0, 255)
        return Image.fromarray(rgb)

    def render(self, target=None):
        """Derive one outer edge from all shapes, without changing the source."""
        st, s = self.style, self.s
        target = self.size if target is None else tuple(target)
        result = Image.new("RGBA", self.surface.size)
        mask = self.surface.getchannel("A")
        if st.rim:
            mask = mask.resize(self.size, Image.Resampling.BOX)
            mask = mask.filter(ImageFilter.MaxFilter(2*st.rim+1))
            mask = mask.resize(result.size, Image.Resampling.BICUBIC)
            mask = mask.filter(ImageFilter.GaussianBlur(.55*s))

        def layer(color, alpha, dx=0, dy=0):
            sheet = Image.new("RGBA", result.size, color)
            sheet.putalpha(alpha)
            result.alpha_composite(sheet, (round(dx*s), round(dy*s)))

        if st.shadow:
            shade = mask.filter(ImageFilter.GaussianBlur(2.7*s)).point(lambda a: round(.28*a))
            layer("#2d241f", shade, 3, st.depth + 3)
        for i in range(st.depth, 0, -1):
            layer(st.core if i % 2 else "#825d40", mask, i*.42, i)
        if st.rim:
            layer(st.edge, mask)
        result.alpha_composite(self._texture())
        return result.resize(target, Image.Resampling.LANCZOS)
