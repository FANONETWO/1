"""Global relay station. Independent of world sheets, room data and episode palettes."""
from artkit import Drawing,Style,ellipse
from pathlib import Path
from math import cos,sin,radians
import random
out=Path(__file__).resolve().parents[1]/'Assets/Resources/Terminal'
out.mkdir(exist_ok=True,parents=True)
ink='#28282a'; navy='#33434a';slate='#57696a';steel='#9b9b88';fog='#c6c4ab'
ivory='#eadebf';white='#fff4d6';orange='#bc5032'; ice='#a2c5b6'
def start(name,w,h,j=.42,grain=5):
 global d,key,r
 r=random.Random(714)
 key=name
 d=Drawing((w,h),Style(ink=ink,jitter=j,grain=grain,echo=j>.35,step=5),seed=714,supersample=2)
def end():d.render().save(out/(key+'.png'))
def L(p,c=ink,b=1.3):d.line(str(p),p,b,c)
def P(p,c,b=1.6,e=ink):d.panel(str(p),p,c,b,e)
def B(x,y,w,h,c,e=None,b=1):
 P([(x,y),(x+w,y),(x+w,y+h),(x,y+h)],c,b,e or c)
def line(x,y,X,Y,c=ink,b=1):L([(x,y),(X,Y)],c,b)
def ring(x,y,a,b,t,u,clr,weight=1):
 L([(x+a*cos(radians(i)),y+b*sin(radians(i))) for i in range(t,u+1,2)],clr,weight)
def sky(w,h):
 B(-2,-2,w+4,h+4,'#d5ceaf')
 for i in range(57):
  x=r.randrange(0,w);y=r.randrange(h*2//3);a=r.randrange(32,210)
  c=r.choice(['#e4dbbd','#ece2bd','#bbc3b1','#f8ebcc'])
  P([(x-a,y),(x-20,y-r.randrange(4,18)),(x+12,y-6),(x+a,y-4),(x+22,y+3)],c,1,c)
 for j in range(25):
  x=r.randrange(w);y=r.randrange(h*2//3)
  line(x,y,x+85,y-3,white,1)
def skyline(w,y,level):
 c1,c2,c3=[('#b3b39b','#939f91','#cdc4a9'),('#829388','#657d78','#c1bfaa'),(slate,navy,steel)][level]
 x=0
 while x<w:
  width=r.randrange(11,47);top=y-r.randrange(12,154)
  B(x,top,width,245,c1,c2)
  B(x+width*.69,top+1,width*.3,244,c2)
  if r.random()>.45:
   B(x+4,top-10,width*.52,10,c2)
   line(x+7,top-10,x+7,top-r.randrange(20,62),c2,1.4)
  for j in range(r.randrange(1,9)):line(x+4,top+6+j*7,x+width*.56,top+6+j*7,c3,1)
  x+=width+2
def portal(x,y,radius):
 def v(a,t):return (x+cos(radians(a))*t*radius,y+sin(radians(a))*t*radius)
 for a in (1.17,1.22,.71,.69):
  ring(x,y,a*radius,a*radius,0,360,steel,1)
 for i in range(0,360,9):
  L([v(i,1.17),v(i,1.18 if i%15 else 1.22)],slate,1.3)
 for a in range(0,360,15):
  if a in (30,45,120,225,330):continue
  z=1.06 if a%60==0 else 1
  def band(lo,hi,color,t,u,edge):
   P([v(n,lo) for n in range(t,u+1)]+[v(n,hi) for n in range(u,t-1,-1)],color,1.45,edge)
  band(.79,z,navy,a,a+14,ink)
  band(.86,z,ivory if a%45 else steel,a,a+13,ink)
  band(.8,.825,ice,a+1,a+12,slate)
  if a%30==0:
   band(.98,1.09,orange if a%90==0 else ink,a+1,a+5,ink)
  for t in range(a+7,a+10):L([v(t,.88),v(t,.92)],slate,1.2)
  L([v(a,.95),v(a+5,.95)],ink,2)
 for a in (38,223,341,126):
  for i in range(6):
   t=r.uniform(.75,1.25);u=a+r.randrange(-6,7)
   P([v(u,t),v(u+3,t),v(u+2,t+.045),v(u-1,t+.04)],r.choice([ink,ivory,orange]),1)
 # Floating prism, suspended between two axes
 line(x,y-radius*1.4,x,y+radius*1.38,white,3)
 for side,c in [(-1,navy),(1,slate)]:
  P([(x,y-radius*.47),(x+side*radius*.17,y),(x,y+radius*.46)],c,2)
  L([(x,y-radius*.35),(x+side*radius*.12,y),(x,y+radius*.36)],ice,2)
 P([(x,y-radius*.17),(x+radius*.05,y),(x,y+radius*.17),(x-radius*.05,y)],orange,1)
def frame(x,y,reverse=1):
 def pt(u,v):return (x+u*reverse,y+v)
 P([pt(-18,335),pt(-12,-47),pt(2,-125),pt(20,-110),pt(20,36),pt(51,76),pt(62,335)],navy,3)
 P([pt(0,-65),pt(14,-94),pt(15,180),pt(1,230)],steel)
 for i in range(7):L([pt(-7,40+i*14),pt(8,32+i*14)],ink,4)
 L([pt(13,51),pt(36,89),pt(37,230)],orange,5)
 L([pt(0,-113),pt(0,-178)],ink,2)
 for i in range(3):
  L([pt(1,-36+i*24),pt(120,32+i*12),pt(215,46+i*11),pt(300,33+i*9)],navy,1.4)
def traveler(x,y):
 for s in (-1,1):
  L([(x+s*7,y-48),(x+s*9,y-24),(x+s*14,y-3),(x+s*21,y-2)],ink,9)
 P([(x-17,y-82),(x-26,y-64),(x-35,y-34),(x-9,y-46),(x+15,y-35),(x+24,y-46),(x+13,y-82)],navy,2)
 P([(x-20,y-80),(x-42,y-62),(x-78,y-55),(x-127,y-22),(x-70,y-38),(x-80,y-26),(x-21,y-33),(x+13,y-60),(x+14,y-80)],ivory,2)
 L([(x-14,y-67),(x-49,y-46),(x-89,y-39)],steel,3)
 P([(x-14,y-87),(x-11,y-102),(x-2,y-108),(x+11,y-105),(x+17,y-92),(x+9,y-76),(x-9,y-75)],ink)
 L([(x+15,y-94),(x+11,y-101),(x,y-104)],ice,2)
 L([(x+17,y-79),(x-22,y-76),(x-71,y-85),(x-138,y-73)],orange,6)
 L([(x-30,y-77),(x-90,y-66),(x-118,y-48)],orange,3)
start('Aperture',1280,720,.82,14)
sky(1280,720)
skyline(1280,531,0)
portal(886,294,221)
skyline(1280,621,1);skyline(1280,714,2)
frame(568,410);frame(1245,366,-1)
for i in range(4):line(479,574+i*8,1280,550+i*9,navy,2)
P([(434,719),(765,587),(1016,587),(1279,713),(1279,730)],slate,3)
for i in range(9):line(765+i*31,588,477+i*103,722,ink,2)
for j in [2,10,26,50,84,130]:
 line(765-2.45*j,587+j,1016+2.2*j,587+j,ink,2)
for side in (-1,1):
 x=890+side*128;endx=890+side*410
 for i in range(5):
  p=i/4
  line(x+(endx-x)*p,587+130*p,x+(endx-x)*p,564+97*p,ink,4)
 line(x,564,endx,661,ink,5)
 line(x,590,endx,720,ice,4)
traveler(888,592)
# The cover is a pinned folder sitting over a hand-inked landscape print.
def torn(x,y,h):
 return [(x+r.randint(-6,5),v) for v in range(y,y+h,6)]
for i,c in enumerate(['#453728','#9c683f','#bc8854','#d2ac74']):
 x=495-7*i
 P([(-3,-5),(x,-5)]+torn(x,0,726)+[(-5,726)],c,1,c)
for y in range(0,720,6):
 line(479,y,491,y-2,'#795034',1.6)
for x in (17,29,448,454):line(x,0,x,720,'#947047',1.5)
for y in range(6,720,13):line(39,y,39,y+6,ivory,2)
for j in range(340):
 x=r.randint(0,470);y=r.randint(0,720);line(x,y,x+6,y-2,'#b58c59',.7)
for dx,dy,c in [(6,9,'#6c513a'),(2,4,'#ad8554'),(0,0,ivory)]:
 P([(54+dx,54+dy),(438+dx,41+dy),(445+dx,303+dy),(418+dx,330+dy),(58+dx,333+dy)],c,1.7,'#6f553c')
L([(65,65),(428,53),(434,299),(412,319),(68,322),(65,65)],'#998567',1.6)
for x in (80,373):
 P([(x,33),(x+51,45),(x+46,76),(x-8,63)],'#c7b181',1,'#99825b')
for y in (368,441,519,595):
 line(68,y,420,y-3,'#b68a59',1)
for j in range(16):line(83+6*j,651,83+6*j,666,ink,1+j%4)
L([(88,258),(255,247),(397,250),(317,256),(146,264)],orange,2.4)
for a in range(7):
 x=r.randrange(620,1220);y=r.randrange(575,708)
 for j in range(6):line(x+j*5,y,x+9+j*5,y-20,ink,1)
end()
start('Transit',800,304,.73,12)
sky(800,304)
skyline(800,320,0)
portal(410,141,119)
for side in (1,-1):
 def mirror(x):return x if side==1 else 800-x
 def M(pts,c):P([(mirror(x),y) for x,y in pts],c,2)
 M([(0,0),(108,0),(247,93),(247,284),(0,308)],navy)
 for i in range(5):
  x=i*46;y=i*21
  M([(x,0),(x+29,0),(x+36,48+y),(x+36,247),(x,285)],steel if i%2 else slate)
  line(mirror(x+31),y+65,mirror(x+31),230,ice,3)
  for j in range(6):line(mirror(x+5),y+62+j*7,mirror(x+19),y+62+j*7,navy,2)
 M([(0,0),(315,0),(245,45),(0,95)],ink)
 M([(0,14),(270,4),(209,21),(0,60)],slate)
 M([(0,280),(255,228),(400,232),(400,307),(0,307)],slate)
 for x in (0,76,140,210,292,365):line(mirror(212+x*.4),233,mirror(x),306,navy,2)
 line(mirror(297),232,mirror(132),304,orange,4)
for y in (239,250,270,296):line(0,y,800,y,ink,2)
B(0,0,800,6,ink);B(0,299,800,6,ink)
end()
# Open chipboard folder, cloth hinge, layered index pages and split pins.
start('Console',1280,720,.78,14)
B(-4,-4,1288,728,'#88613f')
for j in range(4):
 B(11+j*3,8+j*2,1252,697,'#a77a4d' if j%2==0 else '#765031','#573d31',2)
B(13,7,1250,694,'#ba935f','#6f4b2f',2)
for i in range(850):
 x=r.randrange(0,1280);y=r.randrange(0,720)
 line(x,y,x+r.randrange(2,12),y-2,r.choice(['#a48051','#cda977']),1)
for i in range(0,720,7):
 line(1265,i,1274,i-1,'#ddbc80',2)
for x in (24,872,882,915,1253):line(x,14,x,694,'#785538',2)
B(883,-6,30,733,navy,ink,2)
for y in range(4,720,10):
 for x in (889,907):line(x,y,x,y+4,'#af9d79',1.4)
for x,y,w,h,c in [(929,19,321,674,'#805633'),(922,12,325,679,'#c7ad7c'),(927,14,325,674,ivory)]:
 P([(x,y+6),(x+w,y),(x+w+3,y+h-16),(x+w-16,y+h),(x+3,y+h+3)],c,1.7,'#775a39')
for i in range(7):line(941,400+22*i,1246,400+22*i,'#bbad8d')
for y in (105,260,459,607):
 for x in (869,937):
  P(ellipse(x,y,10,10),'#ad936b',1)
  P(ellipse(x,y,7,7),ink)
 L([(867,y),(873,y-5),(932,y-7),(938,y)],ink,10)
 L([(867,y-2),(873,y-7),(932,y-9),(938,y-2)],steel,6)
 line(875,y-8,932,y-10,white,2)
end()
start('Pilot',310,228,.93,13)
for i in range(10):line(15,13+22*i,296,13+22*i,'#c5b89b')
for rad in (91,99):
 ring(154,113,rad,rad,4,354,steel,1)
for x in (13,297):
 for y in (11,217):
  L([(x+(14 if x<150 else -14),y),(x,y),(x,y+(14 if y<100 else -14))],slate,2)
# field jacket, high collar, communications receiver
P([(39,225),(50,189),(109,162),(122,130),(205,130),(215,169),(254,194),(270,225)],slate,3)
P([(72,225),(76,186),(126,159),(217,174),(253,225)],ivory,3)
P([(105,144),(111,97),(193,94),(215,169),(151,207)],ink,3)
P([(98,82),(110,43),(143,23),(176,24),(202,40),(222,80),(212,131),(171,158),(127,143)],ivory,3)
P([(105,65),(137,52),(201,60),(217,83),(207,117),(170,131),(133,113),(107,111)],ink,3)
P([(139,65),(204,67),(211,85),(198,104),(172,109),(132,89)],slate)
L([(138,78),(201,83),(209,81)],ice,5)
line(170,89,191,91,white,2)
P([(128,109),(155,118),(184,136),(205,122),(200,146),(161,157),(129,137)],steel)
P([(137,31),(152,23),(177,24),(159,46),(142,51)],orange)
for j in range(9):line(142+5*j,93+j,137+5*j,99+j,navy,1.5)
for i in (27,20,11):
 P(ellipse(112,99,i,i+3),{27:steel,20:ink,11:orange}[i],2)
L([(94,90),(81,51),(74,14)],ink,5)
line(74,14,77,28,orange,4)
P([(95,135),(135,149),(206,162),(184,187),(134,178),(96,163)],orange,3)
P([(38,225),(47,188),(88,160),(76,129),(114,140),(160,194),(147,225)],ivory,3)
L([(84,142),(109,153),(119,174),(91,161),(100,190),(83,222)],steel,4)
P([(171,225),(185,190),(228,149),(222,180),(252,193),(270,225)],ivory,3)
L([(196,220),(214,189),(241,203)],slate,6)
for i in range(6):line(50+i*4,217,60+i*4,197,navy)
B(50,222,209,4,ink)
end()
# Thick stock. The edge and shadow are built from the union mask in artkit.
for name,fill,edge in [('Binding','#e5d6b7','#796344'),('Inset','#d1bc93','#70583d'),('Slate','#e9dbbb','#8d744e'),('Active','#ecc079','#7a4728'),('Strip','#405956','#293735'),('Tag','#f5e8c9','#806342'),('Over','#f5dea4','#8b582f'),('Dormant','#b7a784','#7f7053'),('Tile','#dfceaa','#96764e'),('Muted','#baa780','#856c46')]:
 start(name,276,90)
 d=Drawing((276,90),Style(ink=ink,jitter=.68,echo=True,grain=13,step=6,depth=4,core='#ab774b',rim=1,edge='#f2d59c',shadow=True),seed=714,supersample=2)
 P([(5,6),(268,4),(269,74),(264,80),(5,81)],fill,1.65,edge)
 line(9,9,263,8,'#f1deb1' if name!='Strip' else '#698683',1.25)
 line(9,77,262,76,edge,1)
 for x in (10,262):
  line(x,13,x,70,edge,1)
 end()
start('Stroke',400,4,.2)
line(1,1,399,2,steel,1);end()
start('Emblem',96,96)
for a in (0,90,180,270):
 ring(48,48,39,39,a+6,a+78,ink,6)
P([(48,13),(65,48),(48,84),(31,48)],navy,2)
P([(48,26),(48,70),(58,48)],orange,1)
end()
for i in range(5):
 start('Badge'+str(i),100,100,.45)
 P([(10,26),(49,5),(90,26),(90,73),(50,95),(10,73)],navy,3,steel)
 if i==0:
  P([(19,39),(40,28),(38,45),(78,26),(68,53),(48,63),(50,79),(23,61)],ivory)
  line(32,57,73,39,orange,5)
 if i==1:
  for sign in (-1,1):P([(49,41),(49+sign*27,27),(49+sign*27,61),(49,76)],ivory)
  line(49,23,49,66,orange,5)
 if i==2:
  for x,h in enumerate([7,14,25,8,19,12,5]):line(23+x*9,50-h,23+x*9,50+h,ice if x!=2 else orange,5)
 if i==3:
  P([(23,31),(50,19),(77,31),(69,63),(50,81),(31,63)],ivory)
  line(50,32,50,61,orange,9);line(35,47,65,47,orange,9)
 if i==4:
  ring(50,50,21,21,0,360,ivory,4)
  for a in range(0,360,90):line(50+cos(radians(a))*16,50+sin(radians(a))*16,50+cos(radians(a))*32,50+sin(radians(a))*32,ice,3)
  P(ellipse(50,50,6,6),orange)
 end()

start('Inverse',96,96)
for a in (0,90,180,270):
 ring(48,48,39,39,a+6,a+78,ivory,6)
P([(48,13),(65,48),(48,84),(31,48)],ice,2)
P([(48,26),(48,70),(58,48)],orange,1)
end()

start('Clip',104,62,.49,9)
P([(18,26),(91,24),(82,52),(25,53)],navy,2)
L([(22,31),(85,29)],steel,3)
for x in (34,68):
 L([(x,42),(x-5,11),(x+3,5),(x+10,8),(x+10,27)],ink,5)
 L([(x,42),(x-5,11),(x+3,5),(x+10,8),(x+10,27)],steel,2)
end()
start('Stamp',130,130,1.2,11)
for a in (54,49,34):ring(65,65,a,a,0,359,orange,2)
for i in range(0,360,10):
 t=radians(i);line(65+40*cos(t),65+40*sin(t),65+45*cos(t),65+45*sin(t),orange,2)
L([(44,63),(59,79),(87,44)],orange,7)
end()
start('Tack',50,50,.43,8)
for j,c in [(19,navy),(16,steel),(9,ink)]:P(ellipse(25,25,j,j),c,1)
line(12,14,21,9,white,2)
end()
start('Stub',780,310,.6,14)
P([(4,7),(770,4),(775,302),(8,306)],ivory,3,'#836643')
for x in range(21,771,18):
 for y in (4,306):P(ellipse(x,y,5,6),'#a27e51',1,'#886843')
for y in range(17,294,13):line(609,y,609,y+7,'#715837',2)
for j in range(24):
 x=638+j*4
 line(x,242,x,275,ink,1+j%3)
end()
