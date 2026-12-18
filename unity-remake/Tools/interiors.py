"""Hand-built room elevations aligned to 80 px cells. Rear wall occupies the first 160 px."""
from ledger import *
import json, numpy as np
from PIL import Image
data=json.loads((out.parent/'Apartment.json').read_text(encoding='utf8'))
import ledger
navy='#18202b'; light='#9bb2ad';pine='#385754';iron='#52626a';fire='#ca6548'
def window(x,w=126):
 B(x,26,w,102,navy,4);B(x+6,31,w-12,91,'#36506a')
 for j in range(12):
  u=x+R.randint(9,w-12);v=R.randint(36,102)
  L([(u,v),(u-5,v+12)],'#879fa9',1)
 for u in range(x+6,x+w-17,17):
  y=R.randint(71,109);B(u,y,16,121-y,'#243345',1)
  if y<90:B(u+3,y+4,5,6,gold,1)
 for i in (1,2):L([(x+w*i/3,30),(x+w*i/3,123)],k,5)
 L([(x,67),(x+w,67)],navy,4);B(x-6,124,w+12,9,iron)
 if room in ('room_402','guest_room','empty_room'):
  for u,sign in [(x,1),(x+w,-1)]:
   P([(u-sign*6,19),(u+sign*35,19),(u+sign*10,91),(u+sign*22,153),(u-sign*9,153)],'#693f41')
   L([(u+sign*12,27),(u,89),(u+sign*7,138)],'#ad7760')
def lamp(x,color):
 L([(x,6),(x,31)],k,4)
 P([(x-32,44),(x-12,26),(x+12,26),(x+32,44)],navy)
 B(x-24,43,48,6,color,1)
 sources.append((x, fifty,114, color))
def poster(x,y,w=47,h=62):
 P([(x,y+3),(x+w,y),(x+w-4,y+h),(x+2,y+h-4)],paper)
 B(x+8,y+10,w-17,6,red,1)
 for v in range(24,h-6,7):L([(x+8,y+v),(x+w-R.randint(9,17),y+v-2)],brown,1)
 L([(x+w/2-7,y-1),(x+w/2+7,y)],'#ad976b',5)
def locker(x,y,w=66,h=108):
 B(x+4,y+5,w,h,k)
 B(x,y,w,h,iron,3)
 B(x+7,y+7,w-14,h-13,pine)
 for i in range(3):L([(x+15,y+14+i*6),(x+w-16,y+14+i*6)],k,3)
 B(x+13,y+h*.55,5,17,paper)
 B(x+23,y+38,22,12,paper,1)
def pack(x,y):
 B(x,y,54,38,'#bda78a',3);B(x+20,y-6,14,6,iron)
 B(x+21,y+6,11,26,red,1,red);B(x+13,y+14,27,10,red,1,red)
def crate(x,y,w=62):
 B(x+3,y+5,w,49,navy);B(x,y,w,49,'#946a48')
 B(x,y,w,14,'#b9895b');B(x+w*.42,y,10,46,'#cab080',1)
 L([(x+6,y+28),(x+16,y+28)],k,3)
def desk(x,y,w=88):
 for u in (x+6,x+w-13):B(u,y+20,9,40,brown)
 B(x,y+14,w,22,'#633e31')
 P([(x,y+21),(x+8,y-11),(x+w-7,y-11),(x+w,y+21)],'#a47854')
 for u in range(x+14,x+w-12,16):L([(u,y+15),(u+4,y-6)],brown,1)
def screen(x,y):
 B(x+22,y+30,10,17,k);B(x,y,57,40,k)
 B(x+5,y+5,47,28,'#54776d')
 for i in range(5):L([(x+7,y+9+i*5),(x+R.randint(23,49),y+9+i*5)],'#a4d5b7',1)
def jar(x,y):
 B(x,y,13,22,'#855038');B(x,y+6,13,9,paper,1);B(x-1,y-5,15,6,red,1)
def bed(x,y):
 B(x+4,y-7,91,102,navy)
 B(x,y-23,89,98,brown,4)
 B(x+3,y-8,83,93,'#a9a592')
 B(x+11,y-9,62,27,paper)
 P([(x+2,y+28),(x+88,y+17),(x+87,y+86),(x+4,y+84)],'#537170')
 for i in range(7):L([(x+9+i*11,y+34),(x+6+i*11,y+73)],pine,1)
 L([(x+4,y+36),(x+85,y+25)],light,4)
def pipes(x):
 for i in range(2):
  u=x+i*19;L([(u,12),(u,96),(u+14,106),(u+14,158)],k,15)
  L([(u,12),(u,96),(u+14,106),(u+14,158)],iron,9)
  B(u-7,63,14,9,light,2)
 O(x+22,85,15,15,red,3);O(x+22,85,7,7,k)
def gate(x):
 B(x+5,24,69,134,navy,3,gold);B(x+10,30,55,126,brown,3)
 B(x+20,42,34,13,paper);O(x+54,105,5,5,gold)
 L([(x+68,39),(x+68,151)],gold,3)
def mark(x,y):
 for i in range(11):
  u=x+R.randint(-27,26);v=y+R.randint(-17,17)
  O(u,v,R.randint(2,12),R.randint(1,5),'#692d32',1)
def play(r):
 global room,R,sources,fifty
 room=r['id'];R=random.Random(room);sources=[];fifty=50
 rows=r['tiles'];w=len(rows[0])*80;h=len(rows)*80+80
 start('Room_'+room,w,h)
 B(12,10,w-24,h-24,navy,5)
 wall,base,floor={
 'duty_room':('#526867','#283f42','#586463'),
 'room_402':('#8b6f5c','#573e37','#785848'),
 'guest_room':('#766153','#3f4344','#735746'),
 'lobby':('#6a6860','#495958','#686762'),
 'exit_hall':('#644b43','#483a3e','#514b49'),
 'storage':('#665b4a','#494844','#655d56'),
 'utility':('#445f5d','#384747','#515b57')
 }.get(room,('#4c5961','#304249','#505862'))
 B(37,21,w-76,151,wall)
 B(40,99,w-80,66,base);L([(41,102),(w-41,102)],light)
 for x in range(54,w-52,11):
  y=R.randrange(18,50);L([(x,22),(x-6,y)],base,1)
 for j in range(14):
  x=R.randrange(80,w-84);y=R.randrange(41,128)
  L([(x,y),(x+9,y+5),(x+5,y+16),(x+14,y+22)],base,1)
 B(40,155,w-80,12,navy)
 for y in range(160,h-80,80):
  for x in range(80,w-80,80):
   B(x,y,80,80,floor,1,'#2b3539')
   if room in ('room_402','guest_room','storage','empty_room'):
    for v in (26,52):L([(x,y+v),(x+80,y+v)],'#463930',1)
   else:L([(x+3,y+76),(x+76,y+76)],'#70756e',1)
   for j in range(6):
    u=x+R.randrange(6,55);v=y+R.randrange(3,75)
    L([(u,v),(u+R.randrange(3,19),v-2)],'#404749',1)
 for x in (23,w-78):
  B(x,15,56,h-39,base,4)
  for y in range(23,h-41,14):L([(x+4,y+9),(x+50,y-3)],navy,1)
 B(20,h-80,w-40,54,base,4);L([(25,h-76),(w-25,h-76)],iron,6)
 for x in range(33,w-34,15):L([(x,h-36),(x+12,h-68)],navy,1)
 # Unique architectural landmarks
 if room=='stair_hall':
  B(82,19,223,140,iron,5)
  for y in range(30,155,11):L([(85,y),(302,y)],k,3)
  for a,b in [(50,133),(133,50)]:
   L([(90,a),(298,b)],k,17);L([(90,a),(298,b)],brown,12)
  B(151,77,87,30,red);L([(163,92),(226,92)],paper,4)
  pipes(340);poster(432,63);window(542);lamp(463,gold)
  for i in range(5):B(81,160+13*i,94,13,iron)
  crate(595,184);crate(642,223);crate(615,159)
 elif room.startswith('corridor'):
  for x in range(140,w-150,305):
   window(x);poster(x+160,46);lamp(x+216,'#95e9b9' if room.endswith('n') else fire)
  pipes(w-160)
  for j in range(5):L([(600,180+j*6),(685,209+j*4),(878,197+j*7)],'#703637',3)
 elif room=='duty_room':
  locker(108,41);poster(199,54)
  B(305,23,228,118,k)
  for x in (316,386,456):
   for y in (30,81):screen(x,y)
  window(562);lamp(273,'#aee8d3')
  sources.append((412,119,160,'#7acbbe'))
 elif room=='storage':
  for x in (95,222,349,476):
   B(x,21,121,140,navy)
   for y in (42,99):
    crate(x+7,y,47);crate(x+60,y,49)
  lamp(606,gold)
  for x,y in [(98,302),(160,360),(98,350),(505,188)]:crate(x,y)
 elif room in ('room_402','guest_room','empty_room'):
  window(107,133);window(461,135)
  if room=='room_402':
   B(300,34,96,76,brown);B(308,42,80,60,paper)
   for x in (329,361):O(x,64,11,13,navy);B(x-11,78,22,19,iron)
   desk(496,182,116);jar(516,159);jar(536,158);lamp(393,gold)
  elif room=='guest_room':
   locker(318,40);lamp(399,fire);mark(341,319)
  else:
   B(285,40,99,72,base,2);lamp(439,'#9eb9d6');crate(127,351)
 elif room=='lobby':
  window(130);window(694);lamp(323,gold);lamp(623,gold)
  for x in (111,738):desk(x,182,117);screen(x+30,140)
  mark(440,341)
 elif room=='utility':
  for x in (107,185,289,405,535):pipes(x)
  lamp(355,'#8fd2c3')
  L([(457,374),(594,261)],brown,9);O(483,382,31,18,iron)
  for i in range(8):L([(446+i*5,373),(435+i*5,399)],light,3)
  poster(563,48)
 elif room=='exit_hall':
  B(271,22,258,138,navy)
  for x in (283,401):B(x,36,112,120,pine);B(x+14,49,83,47,navy);B(x+7,113,95,10,iron)
  B(364,17,75,19,'#96e9b5')
  for i in range(3):L([(608+14*i,62),(615+9*i,120)],red,5)
  lamp(202,fire);pipes(107);mark(627,262)
 L([(79,14),(w*.32,33),(w*.48,8),(w*.7,44),(w-81,14)],k,4)
 for i in range(3):
  x=R.randrange(109,w-157);y=R.randrange(179,h-112)
  P([(x,y),(x+28,y-7),(x+35,y+14),(x+7,y+20)],'#a19b86',1)
  for v in (4,9):L([(x+9,y+v),(x+23,y+v-3)],iron,1)
 for j,row in enumerate(rows):
  for i,t in enumerate(row):
   x=i*80;y=80+j*80
   if t=='T':
    desk(x-8,y+8,98)
    if room=='duty_room' and i==5:screen(x+16,y-26)
    else: B(x+14,y+6,30,18,paper,1);jar(x+48,y-4)
   if t=='B':bed(x-4,y-8)
   if t=='C':locker(x+6,y-21,67,95)
   if t=='E':
    B(x+3,y+4,74,72,pine,3,light);L([(x+40,y+61),(x+40,y+16),(x+20,y+38),(x+40,y+16),(x+60,y+38)],'#aaf5b7',6)
   if t=='X':mark(x+40,y+32)
   if t=='D':
    if j==0:gate(x)
    else:
     B(x+3,y+3,74,72,brown,3,gold)
     for u in (15,31,47,63):L([(x+u,y+5),(x+u,y+74)],k,1)
     if j==len(rows)-1:L([(x+17,y+28),(x+40,y+51),(x+63,y+28)],gold,6)
     else:
      sign=1 if i<len(row)/2 else -1
      L([(x+40+sign*12,y+17),(x+40-sign*11,y+40),(x+40+sign*12,y+63)],gold,6)
 for s in r['spots']:
  if s['id']=='medkit_box':pack(80*s['pos']['x']+8,80*s['pos']['y']+104)
 a=np.array(ledger.d.render(),dtype=float);Y,X=np.mgrid[:h,:w]
 a[:,:,:3]*=(.94-.32*(np.abs(2*X/w-1)**3+np.abs(2*Y/h-1)**4))[:,:,None]
 for x,y,radius,col in sources:
  f=np.exp(-((X-x)**2+(Y-y)**2)/radius**2)
  beam=(Y>y)&(np.abs(X-x)<25+(Y-y)*.43)
  hue=np.array(list(bytes.fromhex(col[1:])))
  a[:,:,:3]+=((.31*f+.12*beam*np.exp(-np.maximum(Y-y,0)/250))[:,:,None])*hue
 Image.fromarray(np.clip(a,0,255).astype('uint8')).save(out/('Room_'+room+'.png'))
for roomdata in data['rooms']:play(roomdata)

