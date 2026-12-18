"""Geometry only. No source images. Full and compact share the foot at 70,174."""
from artkit import Drawing,Style,ellipse
from pathlib import Path
out=Path(__file__).resolve().parents[1]/'Assets/Resources/Night'
out.mkdir(parents=True,exist_ok=True)
ink='#161c28'; dark='#303344'; pale='#e0d5b7'; grey='#938c7b'; red='#c64e39'
def figure(kind,small):
    d=Drawing((140,180),Style(ink=ink,jitter=.62,echo=not small,grain=9,rim=3 if small else 0,edge='#f6dfb0'),seed=913)
    def P(pts,c,w=2.8):d.panel(kind+str(pts),pts,c,w)
    def L(pts,w=2,c=ink):d.line(kind+str(pts),pts,w,c)
    def O(x,y,r,h,c,w=2):P(ellipse(x,y,r,h),c,w)
    def limb(pts,c,width):
        L(pts,width+5);L(pts,width,c)
    def hatch(x,y,num):
        if not small:
            for i in range(num): L([(x+i*4,y),(x+i*4-6,y+9)],1.1)
    infected=kind not in ('Witness','Chen','Gui')
    low=kind in ('Crawler','Cadaver')
    heavy=kind in ('Porter','Swollen')
    scream=kind=='Scream'
    coat={'Witness':'#cf953e','Chen':'#5b7375','Gui':'#b1b6ac','Porter':'#48556b','Scream':'#9b5957','Walker':'#887660','Swollen':'#76806a','Cadaver':'#776c68'}.get(kind,'#73818a')
    if low:
        limb([(92,120),(116,135),(103,165),(117,168)],dark,11)
        limb([(69,118),(39,132),(46,166),(26,169)],grey,8)
        P([(35,110),(62,91),(94,100),(114,116),(97,137),(65,128),(49,138)],coat)
        hatch(58,111,10)
        limb([(89,124),(80,150),(99,167),(115,168)],coat,10)
        limb([(56,116),(52,144),(20,168),(10,168)],grey,8)
        x,y=31,125
    else:
        stride=17 if infected else 9
        for side in (-1,1):
            knee=70+side*stride-(11 if infected else 0)
            foot=70+side*(stride+7)
            limb([(70+side*11,106),(knee,137),(foot,164)],dark if side<0 else '#454450',16 if heavy else 12)
            P([(foot-7,157),(foot+7,158),(foot+9,164),(foot+side*17,169),(foot+side*16,173),(foot-8,172)],ink,2)
            L([(foot-6,159),(foot+5,160)],1.5,grey)
        x,y=(48,53) if infected else (71,35)
        if heavy:x,y=62,36
        if scream:x,y=64,36
        w=41 if heavy else 24
        if infected:
            limb([(61,77),(38,82),(11,76)],coat,11)
            for i in range(3): L([(15,75),(6,74+i*4)],2.6)
        elif kind=='Witness':
            P([(47,55),(29,61),(24,105),(49,110)],'#625246')
            L([(29,78),(42,81)])
        else:limb([(53,70),(39,101),(35,120)],coat,12)
        P([(x-14,y+17),(70-w,70),(69-w,95),(63-w,122),(57,119),(66,126),(76,115),(77+w,119),(71+w,71),(x+17,y+14)],coat)
        if heavy:O(72,92,40,34,coat)
        L([(x,y+20),(63,87),(66,120)],2)
        hatch(72,103,6)
        if kind=='Gui':
            for i in range(6):L([(48+7*i,65),(45+8*i,116)],1.5,'#556473')
        if kind=='Porter':
            L([(34,71),(45,105),(91,105),(102,70)],6,ink)
            P([(55,79),(85,78),(85,98),(55,99)],dark)
            L([(62,84),(76,84)],3,pale)
        if kind=='Witness':
            P([(42,50),(71,58),(96,45),(94,62),(66,73),(43,63)],'#80412d')
            L([(48,62),(84,116)],6,dark)
            P([(48,92),(65,94),(64,109),(46,106)],coat,2)
            limb([(89,70),(98,95),(114,86)],coat,13)
            limb([(111,85),(121,82)],dark,9)
            L([(123,76),(127,86)],4,'#ffe4a1')
            limb([(51,71),(43,88),(55,109)],coat,12)
            O(56,112,6,7,dark)
        elif infected:
            limb([(84,74),(69,96),(35,105)] if not heavy else [(99,70),(115,104),(107,132)],coat,19 if heavy else 12)
            if heavy:O(108,134,12,12,grey)
            else:
                for i in range(4):L([(37,104),(22+i*3,106+i*2),(19+i*3,113+i*2)],2.6)
            L([(66,64),(75,77),(69,96)],4,red)
        else:
            limb([(88,69),(96,91),(78,103)],coat,12)
            O(76,103,7,6,pale)
            if kind=='Chen': L([(77,102),(86,104),(91,171)],4,'#724c34')
    # Angular faces. Profiles and headwear distinguish jobs.
    P([(x-19,y-9),(x-10,y-20),(x+12,y-18),(x+20,y-4),(x+15,y+13),(x+4,y+23),(x-11,y+19),(x-18,y+7)],'#aca994' if infected else pale)
    if kind=='Witness':
        P([(x-24,y+10),(x-25,y-10),(x-13,y-25),(x+9,y-27),(x+24,y-11),(x+24,y-6),(x+7,y-9),(x-8,y+1),(x-11,y+19)],coat)
        L([(x-19,y-10),(x-10,y-20),(x+7,y-22)],2,pale)
        P([(x-8,y+7),(x+18,y+3),(x+12,y+18),(x+1,y+21),(x-8,y+16)],dark)
        L([(x+6,y-1),(x+15,y-3)],3)
    elif kind=='Chen':
        P([(49,38),(48,21),(61,13),(87,17),(94,29),(67,22),(57,28),(56,40)],'#b6b6aa')
        for i in (-7,10):O(x+i,y,7,6,'#98aaa7')
        L([(x-2,y),(x+4,y)])
        L([(x-5,y+11),(x+7,y+10)],3,grey)
    else:
        P([(x-19,y-2),(x-23,y-16),(x-9,y-15),(x-13,y-24),(x+12,y-18),(x+21,y-9),(x+18,y+8),(x+6,y-5),(x+1,y-1),(x-4,y-10)],dark)
        if kind=='Porter':
            P([(34,24),(37,11),(81,12),(85,27),(47,29),(27,33)],dark)
            O(58,19,4,4,'#dbb467')
        for i in (-10,4):
            O(x+i,y+1,5,4,ink,1)
            O(x+i-1,y+1,2,1.6,red if infected else pale,0)
        if scream:O(x-1,y+12,8,12,ink)
        else:L([(x-10,y+12),(x,y+10),(x+5,y+13)],2)
        if infected:L([(x-10,y+15),(x-9,y+28)],3,red)
        hatch(x+9,y+4,2)
    d.render((70,90) if small else (420,540)).save(out/(kind+('Map' if small else 'Study')+'.png'))
for name in 'Witness Chen Gui Walker Infected Crawler Cadaver Porter Swollen Scream'.split():
    for compact in (True,False):figure(name,compact)


