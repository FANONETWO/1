"""A hand-drafted elevation on the reverse of the field notes."""
from artkit import Drawing,Style,ellipse
from pathlib import Path
import random
rng=random.Random(913)
d=Drawing((1280,720),Style(ink='#10141d',jitter=.83,echo=True,grain=9,step=7),seed=913,supersample=2)
black='#0d141f'; steel='#495760'; chalk='#9aa4a1'; sand='#ebcf93'; red='#cc513a'
def L(pts,c=black,w=2): d.line(str(pts),pts,w,c)
def P(pts,c,w=2.5,edge=black): d.panel(str(pts),pts,c,w,edge)
def B(x,y,w,h,c,b=2,edge=black): P([(x,y),(x+w,y),(x+w,y+h),(x,y+h)],c,b,edge)
B(-5,-5,1290,730,'#1b2733')
for x in range(0,1281,25):L([(x,0),(x,720)],'#293846',1)
for y in range(0,721,25):L([(0,y),(1280,y)],'#293846',1)
L([(63,0),(63,720)],'#773e3c',2)
for y in range(36,720,60):
    P(ellipse(26,y,8,8),black,1,steel)
    L([(0,y+2),(26,y+1)],black,9)
    L([(0,y-1),(26,y-2)],chalk,2)
P(ellipse(991,194,156,156),'#bdb7a1',2,chalk)
for i in range(105):
    x=rng.randrange(480,1320);y=rng.randrange(0,655)
    L([(x,y),(x-15,y+37)],steel,1)
for x in range(482,1290,52):
    y=rng.randint(300,530)
    B(x,y,54,690-y,'#24313d',1)
    for j in range(y+10,650,24):
        if rng.random()<.44:B(x+7,j,10,9,steel,1)
# Rooftop tank, aerial, cables
for x in (723,804): L([(x,120),(x,192)],black,7)
B(705,95,119,61,steel)
for y in (99,107,142,149):L([(705,y),(822,y)],black,3)
P(ellipse(765,95,59,9),'#6d7676')
for x in range(719,759,8):L([(x,112),(x-7,136)],black,1)
for x,y in [(1082,85),(891,122),(638,136)]:
    L([(x,185),(x,y)],black,4)
    for i in range(3):L([(x-24,y+i*12),(x+25,y+i*12-9)],black,3)
for i in range(4):
    L([(463,96+13*i),(581,153+6*i),(638,142),(771,175+i*8),(932,187+i*9),(1082,109+i*12),(1202,168+i*7),(1286,151+i*9)],black,2)
B(588,182,585,482,'#394750',4)
for i in range(4):
    y=190+117*i
    # Left and right flats are separated by the open stairwell.
    B(764,y,230,116,black)
    for x in (603,1004):
        B(x,y+5,155,105,'#303944')
        for k in range(10):L([(x+5+k*14,y+6),(x+k*14,y+26)],black,1)
        for j in range(2):
            u=x+9+73*j; v=y+23
            lit=(i,j,x)==(0,1,603)
            B(u,v,60,66,sand if lit else '#141d28',3)
            if lit:
                P(ellipse(u+35,v+27,8,10),black)
                P([(u+24,v+38),(u+43,v+35),(u+51,v+65),(u+16,v+65)],black)
            else:
                for z in range(3):L([(u+5+z*8,v+28),(u+19+z*8,v+5)],steel,1)
            L([(u+28,v),(u+28,v+66)],steel,3)
            L([(u,v+15),(u+59,v+15)],steel,2)
            B(u-4,v+66,68,5,steel,1)
    def X(t): return 780+t if i%2 else 979-t
    for k in range(13):
        u=X(k*15);v=y+9*k
        B(min(u,X(k*15+15)),v,15,10,steel,1)
        L([(u,v),(X(k*15+15),v)],chalk,2)
        if k%2==0:L([(u,v),(u,v-30)],steel,3)
    L([(X(0),y-30),(X(195),y+87)],chalk,2)
    for x in (588,980):B(x,y+108,194,9,steel)
    B(872,y+9,20,5,sand,1)
    for x in (589,1168):L([(x,y),(x,y+120)],'#121926',6)
B(574,171,613,15,steel,4)
L([(575,171),(1187,171)],chalk,2)
for x in (582,765,991,1178):L([(x,179),(x,664)],black,5)
for j in (0,3):L(ellipse(715,245+j,52+j,49),red,3)
L([(710,288),(747,349),(739,431),(794,511),(872,549),(854,657),(775,686),(531,681),(361,649)],red,3)
for i in range(3):L([(517,662+i*9),(983,666+i*6),(1277,656+i*12)],black,3)
for i in range(5):
    x=1130+i*8
    L([(x,611),(x+16,580)],red,3)
L([(1125,589),(1174,603)],red,2)
d.render().save(Path(__file__).resolve().parents[1]/'Assets/Resources/Night/Facade.png')

