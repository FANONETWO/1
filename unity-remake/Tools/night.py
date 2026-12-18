"""New procedural artwork for the apartment. Run python -B Tools/night.py."""
from artkit import Drawing, Style, ellipse
from pathlib import Path
from PIL import Image,ImageDraw
import random, numpy as np, json
out=Path(__file__).resolve().parents[1]/'Assets/Resources/Night'
out.mkdir(parents=True,exist_ok=True)
seed=913
ink='#151e27'
paper='#e0d6bd'
chalk='#afbdba'
red='#ce5542'
gold='#ffca71'
green='#91ddb8'
def box(x,y,w,h):return [(x,y),(x+w,y),(x+w,y+h),(x,y+h)]
def start(key,size=(64,64)):
    global d,asset
    asset=key
    d=Drawing(size,Style(ink=ink,jitter=.48,grain=8,echo=True),seed=seed)
def line(points,c=ink,w=1.5):
    d.line(asset+str(points),points,w,c)
def face(points,c,w=2,edge=ink):
    d.panel(asset+str(points),points,c,w,edge)
def save():
    d.render(tuple(v*2 for v in d.size)).save(out/(asset+'.png'))
start('Wall')
face(box(0,0,64,64),'#151e29')
face(box(1,2,62,38),'#45505a',2)
for x in range(-32,64,5):
    line([(max(1,x),min(40,40+x)),(min(63,x+38),max(2,x-23))],'#242f3b',1.6)
line([(1,40),(64,40)],chalk)
for x in range(3,64,6):line([(x,44),(x-2,60)],'#313945',1)
save()
for i in range(3):
    start('Floor'+str(i))
    face(box(0,0,64,64),['#687477','#646f71','#697475'][i],1,'#333e47')
    for x in (4,22,46):line([(x,58-i*14),(x+9,56-i*14)],'#515f65',.7)
    if i==1:line([(0,32),(10,29),(15,34),(26,31)],'#435057',1)
    save()
for key in ['Door','Exit','Bed','Table','Cabinet','Stairs','Danger','Note','Player','Threat','Seal','Underline']:
    start(key)
    if key in ['Door','Exit']:
        c=gold if key=='Door' else green
        face(box(9,3,46,58),ink,2,c)
        face([(13,8),(47,13),(47,59),(13,56)],'#824839' if key=='Door' else '#28463f',2,c)
        face(box(20,18,17,7),c,1)
        face(ellipse(40,39,3,3),c,1)
        line([(50,9),(50,56)],c,3)
        if key=='Exit':line([(24,38),(36,38),(30,31),(36,38),(30,45)],green,3)
    if key=='Bed':
        face(box(11,4,42,56),'#858d90')
        face(box(16,7,32,14),paper)
        face([(12,26),(52,21),(52,57),(12,57)],'#4f6674')
        for x in range(16,48,6):line([(x,30),(x-2,51)],chalk,1)
    if key in ['Table','Cabinet']:
        face(box(6,17,52,39),'#564136')
        face(box(5,8,54,28 if key=='Cabinet' else 35),'#ae9071')
        for x in range(10,55,7):line([(x,11),(x-3,33)],'#876647',1)
        if key=='Cabinet':
            line([(32,37),(32,55)])
            for x in (18,42):line([(x,45),(x+5,45)],gold,2)
        else:face([(13,16),(27,13),(31,31),(17,33)],paper,1)
    if key=='Stairs':
        for y in range(4,55,9):face(box(5,y,54,9),chalk,1.5)
        line([(32,50),(32,12),(22,23),(32,12),(42,23)],'#923931',4)
    if key=='Danger':
        for i in (0,4):line([(9,10+i),(54,52+i)],red,3)
        line([(13,53),(52,10)],red,5)
    if key=='Note':
        face([(9,10),(51,4),(56,49),(18,60)],gold,3)
        for y in (22,31,40):line([(21,y),(44,y-4)],ink,3)
    if key in ['Player','Seal']:
        c=red if key=='Seal' else green
        for i in range(2):line(ellipse(31+i,32-i,29,26+i),c,2)
    if key=='Threat':
        face([(32,4),(61,56),(4,56)],'#aa3229',2,paper)
        line([(32,21),(32,39)],paper,5)
        line([(32,44),(32,49)],paper,5)
    if key=='Underline':line([(1,28),(31,24),(62,25),(10,34),(55,32)],'#a52e26',3)
    save()

# A single page spread with independent geometry from the tile atlas.
rng=random.Random(seed)
im=Image.new('RGB',(1280,720),'#1a2430')
pen=ImageDraw.Draw(im)
for y in range(0,720,20): pen.line((0,y,918,y),'#293440')
for x in range(0,918,20): pen.line((x,0,x,720),'#26333f')
for y in [96,554,645]:pen.line((38,y,871,y-1),'#58626b')
pen.polygon([(906,0),(1280,0),(1280,720),(900,720)]+[(rng.randint(895,907),y) for y in range(718,0,-5)],paper)
for y in range(58,720,26):pen.line((909,y,1280,y),'#c5bfae')
pen.line((944,0,944,720),'#bd8275')
for y in range(21,720,38):
    for x in (878,922):pen.ellipse((x-6,y-6,x+6,y+6),'#10161b')
    pen.line((878,y-1,922,y-1),'#101419',6)
    pen.line((878,y-3,922,y-3),'#999586',2)
r=np.random.default_rng(seed)
a=np.array(im,dtype=float)
Y,X=np.mgrid[:720,:1280]
a+=(r.normal(0,5,X.shape)-19*((X-640)**2/640**2+(Y-360)**2/360**2)-34*np.exp(-abs(X-903)/16))[:,:,None]
Image.fromarray(np.clip(a,0,255).astype('uint8')).save(out/'Spread.png')
print('Night',len(list(out.glob('*.png'))))

# Low, narrow four-legged threat. Facing left.
start('Hound')
face([(5,30),(10,25),(9,15),(17,22),(22,16),(21,25),(32,26),(46,21),(51,25),(60,14),(55,29),(50,32),(54,40),(52,51),(44,52),(48,48),(46,43),(40,38),(36,36),(24,39),(19,52),(10,52),(16,48),(16,36),(8,39),(2,34)],'#acaaa2',2)
face([(18,27),(34,29),(44,25),(38,33),(23,36)],'#692c30',1)
for x in range(22,38,4):line([(x,27),(x+2,33)],paper,1.6)
line([(12,29),(15,28)],red,3)
line([(9,35),(14,34)],ink,2)
save()
start('Smear')
for i in range(17):
    y=16+rng.randrange(32)
    x=rng.randrange(10)
    line([(x,y),(x+18,y-4),(rng.randrange(26,64),y-7)],'#562931',rng.choice([.5,1,2]))
save()
start('Paper')
for x,y in [(14,23),(37,13),(29,36)]:
    face([(x,y),(x+12,y-5),(x+17,y+12),(x+4,y+15)],'#bbb5a2',1)
    for dy in (2,5,8): line([(x+4,y+dy),(x+10,y+dy-2)],ink,.7)
save()

