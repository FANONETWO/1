"""Notebook labels, keepsakes and the exchange office. All strokes are local geometry."""
from artkit import Drawing,Style,ellipse
from pathlib import Path
import random
out=Path(__file__).resolve().parents[1]/'Assets/Resources/Night'
out.mkdir(parents=True,exist_ok=True)
k='#161e29';paper='#ddcfad'; teal='#648886';brown='#805944'; gold='#ebba65';red='#a34837'
def start(name,w,h):
 global d,key
 key=name
 d=Drawing((w,h),Style(ink=k,jitter=.65,grain=7,echo=True),seed=913,supersample=2)
def end():d.render().save(out/(key+'.png'))
def P(pts,c,b=2,edge=k):d.panel(key+str(pts),pts,c,b,edge)
def B(x,y,w,h,c,b=2,edge=k):P([(x,y),(x+w,y),(x+w,y+h),(x,y+h)],c,b,edge)
def L(pts,c=k,w=2):d.line(key+str(pts),pts,w,c)
def O(x,y,r,h,c,b=2):P(ellipse(x,y,r,h),c,b)
for n,c in [('Tag',paper),('Active',red),('Strip','#303e4a'),('Slate','#24333f')]:
 start(n,540,85)
 P([(4,8),(159,5),(531,3),(536,66),(523,78),(115,81),(6,78)],c,2)
 L([(12,14),(529,10)],'#bca890' if n=='Tag' else '#788283',1)
 L([(12,72),(522,70)],k,1)
 for x in (12,515):
  L([(x,35),(x+7,49)],'#96846f',3)
 end()
for j in range(5):
 start('Badge'+str(j),120,120)
 O(60,60,54,54,'#b8ab8f',3);O(60,60,47,47,k,1)
 if j==0:
  P([(34,79),(26,46),(42,25),(76,29),(90,55),(75,95),(44,99)],brown)
  for i in range(4):B(30+i*13,31+i*2,14,28,paper,2)
  P([(32,72),(43,49),(70,54),(66,66),(51,64),(47,79)],gold)
  B(37,80,41,14,red)
 if j==1:
  P([(18,36),(44,32),(60,43),(78,30),(100,36),(98,85),(77,80),(60,89),(43,82),(21,87)],paper)
  L([(60,43),(60,88)])
  for y in range(44,79,8):L([(29,y),(45,y-1),(54,y+4)],brown)
  L([(71,45),(87,62),(70,71),(71,45)],red,3)
 if j==2:
  P([(18,29),(87,29),(87,69),(57,69),(34,86),(39,69),(18,69)],paper)
  P([(55,57),(101,57),(101,86),(94,86),(97,98),(78,86),(55,86)],teal)
  for x in (33,49,65):O(x,46,3,3,k)
 if j==3:
  B(32,29,56,64,gold,5);B(43,22,34,13,teal)
  B(24,62,72,34,brown);L([(29,71),(91,71)],paper)
  B(54,46,12,32,paper,1);B(44,56,32,12,paper,0,paper)
 if j==4:
  for i in (38,27,14):O(60,60,i,i,red if i==14 else paper,3)
  for x,y in [(0,1),(1,0)]:L([(60-45*x,60-45*y),(60+45*x,60+45*y)],k,3)
 end()
start('Gate',760,294)
for x in range(25,740,22):L([(x,5),(x,286)],'#324452',1)
for y in range(13,291,22):L([(8,y),(751,y)],'#324452',1)
for i in range(10):
 x=18+i*30;y=9+i*10
 L([(x,277),(x,y),(760-x,y),(760-x,277)],'#425360' if i%2 else '#768485',2)
 L([(x,277),(380,203),(760-x,277)],'#556672',1)
for x in (56,152,525,622):
 B(x,62,78,161,k,3,'#889296')
 for j in range(6):
  B(x+5,68+j*25,68,20,'#475561')
  B(x+27,72+j*25,26,6,paper,1)
for y in range(213,287,12):B(306-(y-213),y,148+(y-213)*2,11,'#4c5860')
B(317,49,126,166,k,4,gold)
P([(323,55),(409,73),(409,200),(323,212)],brown,3)
for i in range(7):L([(331+i*10,63+i*2),(331+i*10,203-i)],'#5f4235',2)
O(396,142,5,5,gold)
L([(435,57),(435,208),(481,270)],gold,4)
O(381,31,23,22,paper,2)
L([(381,14),(381,31),(392,39)],red,3)
for x in (102,655):
 L([(x,9),(x,49)],k,3);P([(x-23,49),(x-10,32),(x+9,32),(x+23,49)],gold)
end()


# Twelve-pixel nine-slice edges used by Folio.cs. Keep all ornaments outside the stretch zone.
for name,body,edge,trim in [
 ('Binding','#1e303d','#0d151d','#65767b'),
 ('Inset','#121e29','#09141b','#46555c'),
 ('Leaf','#e5dbc1','#8d8069','#bcad92'),
 ('Caption','#d1be96','#665544','#e5d6b3'),
 ('Waymark','#26282c','#110f14','#b59157')]:
 start(name,260,96)
 P([(3,9),(10,3),(250,3),(256,9),(256,87),(250,93),(9,93),(3,88)],body,2,edge)
 L([(8,30),(8,12),(13,8),(246,8),(252,13),(252,33)],trim,1)
 L([(8,29),(8,83),(13,88),(245,88),(251,83),(252,32)],trim,1)
 end()
start('Tape',170,44)
P([(7,7),(164,2),(160,9),(166,15),(160,22),(164,30),(158,40),(6,42),(12,35),(5,27),(10,20),(4,14)],'#b5a27c',1,'#887452')
for x in range(14,154,8):L([(x,38),(x+5,9)],'#a29272',1)
end()
start('Bookmark',46,132)
P([(4,1),(42,1),(43,125),(23,103),(4,128)],red,2)
L([(9,4),(9,110),(22,96),(37,111),(37,4)],'#df9770',2)
end()
start('Stroke',600,8)
L([(2,4),(256,3),(598,5)],'#6b7b7e',2)
end()
