import bpy as b, math as m, os
from mathutils import Vector
b.ops.wm.read_factory_settings(use_empty=True)
S=b.context.scene
V=[]; F=[]; M=[]; groups={}; bones={}
def bone(name,p,a,c):
 global g
 g=name; bones[g]=(p,a,c); groups[g]=[]
def mesh(v,f,k):
 i=len(V); V.extend([tuple(t*.01 for t in a) for a in v]); groups[g].extend(range(i,len(V)))
 F.extend([tuple(i+t for t in a) for a in f]); M.extend([k]*len(f))
def loft(x,y,rows,k,n=12,axis=0):
 v=[];f=[]
 for j,(z,r,d) in enumerate(rows):
  for h in range(n):
   a=(h+.5)*m.tau/n; u=r*m.sin(a); w=-d*m.cos(a)
   v.append((x+u,y+w,z) if not axis else (x+u,y-z,axis+w))
   i=j*n+h;l=j*n+(h+1)%n
   if j:f.append((i-n,l-n,l,i))
 f+=[tuple(reversed(range(n))),tuple(range(len(v)-n,len(v)))]
 mesh(v,f,k)
def box(x,y,z,w,d,h,k):
 loft(x,y,[(z-h/2,w*.7071,d*.7071),(z+h/2,w*.7071,d*.7071)],k,4)
def disk(x,y,z,r,k,n=8):
 loft(x,y,[(0,r,r),(1,r,r)],k,n,z)
def ball(x,y,z,r,k):
 if r<.9:
  loft(x,y,[(z-r,.12*r,.12*r),(z,r,r),(z+r,.12*r,.12*r)],k,5)
  return
 loft(x,y,[(z+r*m.sin(a),r*m.cos(a),r*m.cos(a)) for a in (-1.32,-.7,0,.7,1.32)],k,10)
def plate(x,y,z,pts,k=2,s=1,back=False):
 n=len(pts);q=1 if back else -1
 v=[(x+s*u*r,y+q*d,z+w*r) for r,d in [(1,-2),(1,0),(.92,.6),(.80,.6),(.74,.9)] for u,w in pts]
 for j,col in enumerate([3,1,1,3]):
  a=j*n
  mesh(v,[(a+i,a+(i+1)%n,a+n+(i+1)%n,a+n+i) for i in range(n)],col)
 mesh(v,[tuple(range(n*4,n*5)),tuple(reversed(range(n)))],k)
def panel(x,y,z,w,h,k=2,back=False):
 plate(x,y,z,[(a*w/2,c*h/2) for a,c in [(-.7,-1),(.7,-1),(1,-.7),(1,.7),(.7,1),(-.7,1),(-1,.7),(-1,-.7)]],k,1,back)
def stud(x,y,z,r=.58):
 loft(x,0,[(-y-.66,r,r),(-y+.43,r,r),(-y+.57,r*.68,r*.68)],1,6,z)
def band(x,z,r,d,h=1.3,k=1,y=0):
 loft(x,y,[(z,r-.4,d-.4),(z+.35,r,d),(z+h,r,d)],k)
def bend(i,fn):
 for a in range(i,len(V)):
  x,y,z=[u*100 for u in V[a]];V[a]=tuple(t*.01 for t in fn(x,y,z))
bone('Pelvis',None,(0,0,92),(0,0,105))
loft(0,0,[(81,9,9),(89,17,12),(102,17,12)],0)
band(0,97,21,14,10,0)
for j in range(14):
 a=j*m.tau/14;i=len(V)
 panel(0,-14,102,8.4,9,3 if j else 1)
 disk(0,-15,102,2.25,0);disk(0,-15.4,102,1.6,3)
 bend(i,lambda x,y,z:(x*m.cos(a)-(y-6)*m.sin(a),x*m.sin(a)+y*m.cos(a),z))
bone('Spine','Pelvis',(0,0,105),(0,0,121))
loft(0,0,[(104,16,11),(123,20,13)],0)
for j in range(5):
 z=107+j*2.9
 band(0,z,10+.55*j,14+.3*j,2.5,2)
 for s in [-1,1]:stud(s*(7+.42*j),-10,z+1,.4)
bone('Chest','Spine',(0,0,121),(0,0,147))
# Fitted panels and raised seams
def line(points,r,k,n=4):
 v=[];f=[]
 for j,p in enumerate(points):
  tangent=(Vector(points[min(j+1,len(points)-1)])-Vector(points[max(0,j-1)])).normalized()
  u=tangent.cross(Vector((0,1,0))).normalized()
  if u.length<.01:u=Vector((1,0,0))
  w=tangent.cross(u)
  for h in range(n):
   a=h*m.tau/n
   v.append(Vector(p)+r*(u*m.cos(a)+w*m.sin(a)))
   if j:
    i=j*n+h;l=j*n+(h+1)%n;f.append((i-n,l-n,l,i))
 mesh(v,f,k)
def fitted(pts,fn,k,border=.19):
 n=len(pts);cx=sum(x for x,z in pts)/n;cz=sum(z for x,z in pts)/n
 ring=[fn(x,z) for x,z in pts]
 inner=[fn(.92*x+.08*cx,.92*z+.08*cz) for x,z in pts]
 mesh(ring+inner+[fn(cx,cz)],[(j,(j+1)%n,n+(j+1)%n,n+j) for j in range(n)]+[(n+j,n+(j+1)%n,2*n) for j in range(n)],k)
 line(ring+[ring[0]],border,1)
def riv(p,r=.4):
 x,y,z=p
 loft(x,0,[(-y-r,r,r),(-y,r,r),(-y+r*.72,r*.76,r*.76),(-y+r,r*.35,r*.35)],1,6,z)
loft(0,0,[(117,17,12),(132,23,15),(141,21,14),(146,13,11)],0,20)
for s in [-1,1]:
 def chest(x,z):
  return (s*x,-19+.023*x*x+.014*(z-132)**2,z)
 for pts,k in [
 ([(6,139),(12,145),(18,141),(8,135)],8),
 ([(8,135),(18,141),(20,132),(16,125),(9,129)],8),
 ([(9,129),(16,125),(15,121),(6,125)],8),
 ([(6,125),(15,121),(17,115),(14,116),(11,120),(5,123)],1),
 ([(16,125),(20,132),(21,126),(17,115),(15,121)],8),
 ([(0,124),(5,124),(3,118),(0,118)],2),
 ([(0,139),(6,139),(11,145),(0,144)],2)]:
  fitted(pts,chest,k)
 for a,c in [((9,141.8),(12,137.4)),((13,144.2),(16,140)),((16,139),(18,132)),((10,128),(8,124)),((12,122),(14,118)),((4,140),(6,143))]:
  line([chest(*a),chest(*c)],.135,1)
 for x,z in [(10,140),(12,143),(16,141),(17.8,137),(18.6,132),(16,126),(14,123),(16,117),(11,124),(9,130),(9,134),(6,123),(3,119),(4,141)]:
  riv(chest(x,z),.39)
for j,(r,k) in enumerate([(9,3),(8.6,1),(8.2,2),(6.3,1),(5.9,0)]):disk(0,-18.6-j*.27,132,r,k,6)
for j in range(6):riv((7.2*m.cos(j*m.pi/3),-20,132+7.2*m.sin(j*m.pi/3)),.42)
# Hollow gorget
def collar(a,h):
 r=13+4*h;d=12+3*h
 return (r*m.sin(a),-d*m.cos(a),143+11*h-2.8*h*m.cos(a))
for j in range(24):
 a=j*m.pi/12;c=(j+1)*m.pi/12
 p=[collar(a,0),collar(c,0),collar(c,1),collar(a,1)]
 mesh(p+[(x*.92,y*.92,z) for x,y,z in p],[(0,1,2,3),(2,6,7,3),(4,7,6,5),(0,4,5,1)],2)
 if j%2==0:
  line([p[0],p[3]],.095,3)
  for h in [.11,.91]:riv(collar(a,h),.46)
for h in [0,1]:line([collar(j*m.pi/24,h) for j in range(49)],.32,1,8)
loft(0,0,[(141,9,9),(155,9,9)],0)
def side(i,s,x=0,y=0):
 bend(i,lambda u,v,z:(x-s*v,y+s*u,z))
def port(x,y,z,r,s):
 i=len(V)
 for j,(ratio,k) in enumerate([(1,0),(.91,1),(.81,8),(.59,3),(.48,0),(.3,2)]):
  loft(0,0,[(j*.33,r*ratio,r*ratio),(j*.33+.45,r*ratio,r*ratio)],k,10,z)
 for j in range(6):
  a=j*m.pi/3;riv((.7*r*m.sin(a),-1.12,z+.7*r*m.cos(a)),.26)
 side(i,s,x,y)
# pack with chamfered top and base
loft(0,20,[(109,12,6),(113,17,9),(143,17,9),(147,14,8),(149,12,6)],3,8)
panel(0,28,129,31,37,3,True);panel(0,29,129,27,34,0,True)
for z in [121,126,131,136]:panel(6,30,z,10,4,3,True)
for s in [-1,1]:
 i=len(V)
 panel(0,-16,129,15,36,3);panel(0,-17,125,10,24,0)
 panel(0,-18,123,6,18,3)
 for h in [-1,1]:
  for z in [117,123,129,141]:riv((h*6.1,-16.7,z),.44)
 side(i,s,0,20)
 port(s*17,20,138,6.5,s)
 for y in [16,24]:box(8*s,y,150,4,3,6,3)
 box(8*s,20,153,4,10,2.5,8)
 for z in [114,144]:box(s*10,30,z,1,2,1,1)
box(-4,31,129,3,2,23,2)
for z,r in [(118,4.5),(139,6)]:
 disk(-4,33,z,r,2,6);disk(-4,34,z,r*.67,0,6)
bone('Helm','Chest',(0,0,149),(0,0,180))
def arc(rows,k,start=-1.65,end=1.65,n=20):
 v=[];f=[]
 for j,(rx,ry,z) in enumerate(rows):
  for h in range(n+1):
   a=start+(end-start)*h/n
   v.append((rx*m.sin(a),-ry*m.cos(a),z+.36*m.sin(a)**2))
   i=len(v)-1
   if j and h:f.append((i-n-2,i-n-1,i,i-1))
 mesh(v,f,k)
loft(0,0,[(150,8.6,9.5),(160,9.5,10.1),(161,9.4,9.6),(165.8,9.4,9.6)],6,32)
loft(0,0,[(165.6,10,11.4),(169,9.8,11),(172,8.7,10),(175,6.55,7.6),(177,3.4,4),(177.6,1,1)],8,32)
def dome(a,z):
 rows=[(165.6,10,11.4),(169,9.8,11),(172,8.7,10),(175,6.55,7.6),(177,3.4,4),(177.6,1,1)]
 for (h,x,y),(l,u,v) in zip(rows,rows[1:]):
  if z<=l:
   t=(z-h)/(l-h);return ((x+t*(u-x))*m.sin(a),-(y+t*(v-y))*m.cos(a),z)
for s in [-1,1]:
 for a in [.31,.9,1.42,2.12,2.72]:
  line([dome(s*a,z) for z in [165.8,169,172,175,177]],.12,1)
  riv(dome(s*a,166.8),.47)
 line([dome(s*a,z) for a,z in [(.32,173),(.57,169.4),(.76,171.5),(.97,173)]],.105,1)
 riv(dome(s*.57,169.4),.53)
# Continuous arched comb
def crest(a,r,x):
 return (x,-(11.45+r)*m.cos(a),165.6+(12+r)*m.sin(a))
for j in range(26):
 a=j*m.pi/26;c=(j+1)*m.pi/26
 edge=[(-1.7,-.7),(-1.7,2.15),(-1.38,2.5),(1.38,2.5),(1.7,2.15),(1.7,-.7)]
 v=[crest(t,r,x) for t in (a,c) for x,r in edge]
 for h,k in enumerate([3,1,8,1,3]):mesh(v,[(h,h+1,h+7,h+6)],k)
for s in [-1,1]:
 for r in [.15,2.1]:line([crest(j*m.pi/26,r,s*1.71) for j in range(27)],.14,1)
 for a in [.5,1.55,2.6]:
  x,y,z=crest(a,1.1,s*1.7);ball(x,y,z,.41,1)
 arc([(10.6,11.4,151),(10.1,11,156),(9.9,10.8,165)],8,s*.81,s*3.14159,16)
 arc([(10.75,11.6,151),(10.68,11.55,152)],1,s*.81,s*3.14159,16)
 for a in [.85,1.25,1.94,2.38,2.87]:
  line([(s*r*m.sin(a),-d*m.cos(a),z) for r,d,z in [(10.65,11.5,151),(10.2,11.1,156),(10,11,165)]],.16,1)
  ball(s*10.52*m.sin(a),-11.35*m.cos(a),153,.38,1)
 port(s*10.12,0,161,4.4,s)
for z,r,d,h,k in [(165,10.25,11.8,.7,1),(164.77,10.15,11.55,.26,3)]:
 loft(0,0,[(z,r,d),(z+h,r,d)],k,32)
fitted([(-3,165.3),(-1.5,167.8),(1.5,167.8),(3,165.3),(0,164.8)],lambda x,z:(x,-13.0,z),1)
riv((0,-13.1,166.5),.72)
# black horizontal recess
def slot(w,h,y,k):
 v=[]
 for s in [1,-1]:
  for j in range(9):
   a=m.pi*(j/8-.5)
   x=s*(w+h*m.cos(a));v.append((x,y+.054*max(0,abs(x)-2.8)**2,s*h*m.sin(a)+163.13))
 mesh(v,[tuple(range(len(v)))],k)
arc([(9.5,11.15,160.4),(9.8,11.2,164.87)],6,-1.15,1.15,24)
slot(6.5,1.24,-11.26,3);slot(6.5,1.05,-11.31,6)
for s in [-1,1]:
 def face(x,z):return (s*x,-12.2+.05*x*x+.12*(z-155),z)
 fitted([(2.6,159),(4,160.7),(8.85,160.5),(9.5,153),(5,150),(4.3,149.6)],face,2,.27)
 fitted([(4.3,149.6),(6,152.4),(9.5,154.1),(9.5,153),(5,150)],face,8,.16)
 line([face(5,160.3),face(6,152.5)],.13,1)
 for x,z in [(4.3,159.7),(7.8,159.7),(5.75,152.7),(9,155)]:riv(face(x,z),.46)
 line([face(8.85,160.5), (s*8.7,-6.15,165)],.24,1)
fitted([(-5,160.6),(0,161.75),(5,160.6),(3,158.8),(0,160),(-3,158.8)],lambda x,z:(x,-12+.066*x*x,z),1)
for j in range(6):
 z=158.5-1.43*j;w=2.15+j*.31
 for s in [-1,1]:
  mesh([(0,-11.45,z),(s*w,-10.6,z-1.6),(s*w,-10.4,z-2.5),(0,-11.2,z-.92)],[(0,1,2,3)],3)
bone('Optic','Helm',(0,-10.3,163.13),(0,-11,163.13))
loft(0,0,[(11.36,.83,.36),(11.5,.64,.26)],4,16,163.13)
for s in [-1,1]:
 mesh([(s*x,-11.4,163.13+z) for x,z in [(.46,-.32),(3.5,0),(.46,.32)]],[(0,1,2)],7)
for s,t in [(1,'.L'),(-1,'.R')]:
 x=14*s
 bone('Thigh'+t,'Pelvis',(10*s,0,92),(16*s,-1,58))
 i=len(V)
 loft(x,0,[(56,7,8),(69,8,9),(82,9.6,11),(94,9,10)],0)
 for j in range(4):
  start=len(V)
  loft(x,0,[(75+j*4,9.2,10.55),(76+j*4,9.6,11),(77+j*4,9.2,10.4)],0,16)
  bend(start,lambda u,v,w:(u,v,w+s*(u-x)*(.21 if j%2 else -.18)))
 for z in [64,86]:band(x,z,9,10,2,3)
 panel(x+s*6,-8,79,6,33,5)
 bend(i,lambda x,y,z:(x+s*(76-z)*.14,y,z))
 x=s*16
 bone('Shin'+t,'Thigh'+t,(x,-1,58),(20*s,0,13))
 i=len(V)
 loft(x,0,[(11,5,6),(28,6,7),(46,8,9),(57,7,8)],3)
 j0=len(V)
 plate(x,-8,33,[(-5,-16),(5,-16),(7,14),(0,19),(-7,14)],2)
 for z in [18,44]:
  for h in [-1,1]:stud(x+h*(4 if z==18 else 5.5),-9,z,.48)
 for h in [-1,1]:
  for z in [25,33,40]:stud(x+h*4.45,-8.48,z,.46)
 bend(j0,lambda u,y,z:(u,y+.047*(u-x)**2,z))
 ball(x,0,58,8.85,0)
 j0=len(V)
 plate(x,-10,58,[(-7,-3),(-3,-10),(1,-11),(7,-5),(7,6),(4,10),(-5,10),(-8,5)],1)
 plate(x,-11,58,[(-5,-2),(0,-8),(5,-2),(4,6),(-4,6)],2)
 for h in [-1,1]:stud(x+h*5,-11,62)
 bend(j0,lambda u,y,z:(u,y+.081*(u-x)**2+.022*(z-58)**2,z))
 j=len(V)
 plate(0,-7,56,[(-6,1),(0,-8),(6,-2),(5,5),(-4,7)],8)
 side(j,s,x)
 port(x+s*7.3,0,57,3.2,s)
 for z,r,d in [(46,8.6,9.4),(22,6.3,7.7)]:band(x,z,r,d,1.3,1)
 # curved calf shell
 j=len(V)
 arc([(5.5,7,16),(6.5,8,28),(8,9.3,42),(8.2,9.5,47),(7,9,51)],2,-1.5,1.65,12)
 side(j,s,x)
 for a in [-1.04,-.45,.3,1.1]:
  line([(x+s*r*m.cos(a),d*m.sin(a),z) for z,r,d in [(16,5.7,7),(28,6.6,8),(42,8.1,9.4),(49,7.9,9.4)]],.21,1 if abs(a)>1 else 3)
  for z,r,d in [(22,6.3,7.7),(46,8.5,9.4)]:ball(x+s*r*m.cos(a),d*m.sin(a),z,.43,1)
 band(x,14,6,7.5,2.2,1,-1.25)
 bend(i,lambda x,y,z:(x+s*(58-z)*.085,y+max(0,30-z)*.065,z))
 x=20*s
 bone('Boot'+t,'Shin'+t,(x,0,13),(x,-17,5))
 i=len(V)
 loft(x,-6,[(0,9,16),(3.5,9,16),(4,8,15)],0)
 loft(x,-6,[(4,8,15),(7,8,15),(10,7,12),(14,6,6)],3)
 loft(x,-15,[(4,8,8),(7,7.7,8),(9,6,6),(10,4,4)],1)
 for h in [-1,1]:
  stud(x+4*h,-21,7,.6)
  disk(x+h*3,-22,6,.83,3)
 for y,z in [(-13,9),(-9,10),(-5,11)]:
  loft(x,y,[(z-2,7,3),(z,6.6,2.7),(z+1,5,2)],1)
 for h in [-1,1]:
  j=len(V)
  for l,r in enumerate([3.8,3,2.1]):disk(0,-6-l*.5,12,r,[1,3,1][l])
  bend(j,lambda u,y,z:(x-h*y,u,z))
 j=len(V)
 plate(0,-7.2,8,[(-12,-4),(9,-4),(8,1),(1,6),(-4,3)],3)
 side(j,1,x)
 j=len(V);plate(0,-7.2,8,[(-9,-4),(12,-4),(4,3),(-1,6),(-8,1)],3);side(j,-1,x)
 band(x,11,7,9,2,1,-2)
 for h in [-1,1]:stud(x+h*5,-21,6)
 bend(i,lambda x,y,z:(x-s*y*.26,y,z))
 x=27*s
 bone('Arm'+t,'Chest',(x,0,137),(30*s,0,114))
 i=len(V)
 ball(x,0,136,10,0)
 loft(x,0,[(114,6,7),(133,7,8)],2)
 for z in [116,130]:band(x,z,7.4,8.4)
 panel(x,-7,124,8,15,2)
 for a in [-.88,-.29,.29,.88]:
  line([(x+s*r*m.cos(a),d*m.sin(a),z) for r,d,z in [(6.35,7.4,117),(6.96,8,131)]],.16,3)
  ball(x+s*7*m.cos(a),8*m.sin(a),117,.45,1)
 bend(i,lambda x,y,z:(x+s*(137-z)*.14,y,z))
 i=len(V)
 rows=[(132,11.7,13.9),(136,11.4,13.5),(141,10,12),(145,7.5,9.8),(147,5.3,7),(148.5,2.1,3)]
 loft(x,0,rows,8,24)
 def shell(a,j):
  z,r,d=rows[j];return (x+s*r*m.cos(a),d*m.sin(a),z)
 for j in [0,2,4]:line([shell(h*m.pi/16,j) for h in range(33)],.36 if not j else .15,1,6)
 for h in range(-3,4):
  a=h*m.pi/6
  line([shell(a,j) for j in range(6)],.17,1)
  for j in [1,3]:
   u,v,w=shell(a,j);ball(u,v,w,.51,1)
 band(x,131.2,11.8,14,.85,3)
 bend(i,lambda u,y,z:(u,y,z-s*(u-x)*.32))
 x=32*s
 bone('Forearm'+t,'Arm'+t,(30*s,0,114),(34*s,0,88))
 i=len(V)
 ball(x,0,113,6.8,0)
 loft(x,0,[(87,4.7,5),(105,6.5,7),(110,6,6)],2)
 plate(x,-6,98,[(-4,-9),(4,-9),(5,7),(0,11),(-5,7)],2)
 plate(x,-7,110,[(-6,0),(1,-6),(6,-3),(5,5),(-2,6)],1,s)
 for z,r in [(87,5.8),(109,7)]:band(x,z,r,r+1)
 j=len(V)
 plate(0,-6.6,109,[(-5,1),(0,-6),(5,-2),(5,3),(0,6)],8)
 for h in [-1,1]:riv((h*3,-7.2,110))
 side(j,s,x)
 for a in [-1,-.5,0,.5,1]:
  line([(x+s*r*m.cos(a),d*m.sin(a),z) for r,d,z in [(4.95,5.5,88),(6.55,7,105)]],.18,1 if abs(a)==1 else 3)
  ball(x+s*5.65*m.cos(a),6.6*m.sin(a),88,.41,1)
 bend(i,lambda x,y,z:(x+s*(100-z)*.14,y,z))
 x=34*s
 bone('Hand'+t,'Forearm'+t,(x,0,88),(x,0,71))
 loft(x,0,[(76,5,5),(86,4.8,5)],0)
 panel(x+s*2,-4,82,7,10,2)
 j=len(V);panel(0,-4.7,82,10,9,2)
 for h in [-1,1]:riv((h*3,-5.35,84),.43)
 side(j,s,x)
 for h in range(4):
  y=-4+h*2.5
  finger=['Index','Middle','Ring','Little'][h]
  bone(finger+t,'Hand'+t,(x,y,77),(x,y,73+h*.45))
  loft(x,y,[(72+h*.45,1.5,1),(75,2.1,1.22),(78,1.9,1.2)],0,8)
  bone(finger+'Tip'+t,finger+t,(x,y,73+h*.45),(x-s*3.5,y,73+h*.45))
  ball(x-s*1.25,y,72.7+h*.45,1.47,0)
  box(x-s*2.6,y,73.2+h*.45,2.7,2,2.2,0)
 bone('Thumb'+t,'Hand'+t,(x-s*3,-3,81),(x-s*4,-3,75))
 box(x-s*4,-3,78,3,4,7,0)
 # inset rails and fasteners
 g='Forearm'+t
 for h in [-1,1]:
  for z in [90,103]:stud(s*(32+(100-z)*.14)+h*3.2,-6.38,z,.45)
 g='Chest'
 panel(s*16.6,20,129,3,28,1,True)
g='Pelvis'
def mount(i):
 bend(i,lambda x,y,z:(x+20+(101-z)*.19,y-21+(101-z)*.585,104+(z-101)*.81))
i=len(V)
loft(0,0,[(37,.6,1),(41,2,3),(92,2.5,3)],3)
for z in [39,87,91]:band(0,z,2.65,3.15,1.4)
box(2,0,66,.6,2,50,1)
mount(i)
box(21,-12,96,9,10,6,0);panel(21,-17,96,8,6,1)
bone('Prop','Hand.R',(20,-21,104),(20,-21,111))
i=len(V)
loft(0,0,[(39,.05,.05),(46,1.8,.7),(94,1.9,.7)],2,4)
box(0,0,94,12,3,1.7,1);ball(0,0,109,2,1)
band(0,94,1.45,1.5,15,3)
for z in [96,99,102,105,108]:band(0,z,1.55,1.6,.6)
mount(i)
for j in range(3):
 z=116-32*j
 bone('Cape'+str(j),'Chest' if not j else 'Cape'+str(j-1),(0,17+j*4,z),(0,21+j*4,z-32))
 def edge(i,j):
  a=(i-24)/24
  return (a*(18+5*j),19+j*4.6+(1.5+.38*j)*m.cos(i*m.pi/2)-a*a*(14+2*j),116-32*j+.7*m.cos(i*m.pi/2))
 mesh([edge(i,q) for q in (j,j+1) for i in range(49)],[(i,i+1,i+50,i+49) for i in range(48)],5)
data=b.data.meshes.new('Knight');data.from_pydata(V,[],F);data.update()
def obj(name,d):
 o=b.data.objects.new(name,d);S.collection.objects.link(o);return o
o=obj('Aurum',data)
for i,(name,c) in enumerate(zip(['Joint','Gold','Silver','Gunmetal','Optic','Mantle','Visor','Red falloff','Champagne'],[(.015,.02,.024),(.73,.435,.15),(.52,.6,.67),(.065,.09,.115),(1,0,0),(.026,.034,.047),(.001,.001,.002),(.25,0,0),(.55,.435,.30)])):
 a=b.data.materials.new(name);a.use_nodes=True;a.diffuse_color=(*c,1);p=a.node_tree.nodes.get('Principled BSDF').inputs
 p['Base Color'].default_value=(*c,1);p['Metallic'].default_value=.87 if i in (1,2,3,8) else .1;p['Roughness'].default_value=.205 if i!=5 else .9
 if i==6:p["Roughness"].default_value=.54;p["Specular IOR Level"].default_value=.12
 if i in (4,7):p['Emission Color'].default_value=(*c,1);p['Emission Strength'].default_value=4 if i==4 else 1.6
 data.materials.append(a)
for p,k in zip(data.polygons,M):p.material_index=k
rig=obj('Aurum Rig',b.data.armatures.new('Skeleton'));b.context.view_layer.objects.active=rig;rig.select_set(True)
b.ops.object.mode_set(mode='EDIT')
B=rig.data.edit_bones
for n,(parent,a,c) in bones.items():
 e=B.new(n);e.head=Vector(a)*.01;e.tail=Vector(c)*.01
 if parent:e.parent=B[parent]
b.ops.object.mode_set(mode='OBJECT')
for n,v in groups.items():o.vertex_groups.new(name=n).add(v,1,'REPLACE')
o.parent=rig;o.modifiers.new('Rig','ARMATURE').object=rig
rig.data.display_type='STICK'
path=os.path.dirname(os.path.abspath(__file__))+'/'
b.context.view_layer.objects.active=o;rig.select_set(False);o.select_set(True)
b.ops.object.mode_set(mode='EDIT');b.ops.mesh.select_all(action='SELECT');b.ops.mesh.remove_doubles(threshold=.000001);b.ops.mesh.normals_make_consistent();b.ops.object.mode_set(mode='OBJECT')
for v in data.vertices:
 for w in v.groups:w.weight=1/len(v.groups)
for mat in data.materials:
 mat.use_backface_culling=False
for poly in data.polygons:
 if poly.material_index in (1,2,3,8):poly.use_smooth=True
b.ops.object.shade_smooth_by_angle(angle=m.radians(39))
print('Triangles',sum(len(p.vertices)-2 for p in data.polygons))
from mathutils import Matrix,Vector
import numpy as np
# woven cloth tile in the exported material
uv=data.uv_layers.new(name='WeaveUV')
for loop in data.loops:
 x,y,z=data.vertices[loop.vertex_index].co
 uv.data[loop.index].uv=(x*8,z*8)
tile=b.data.images.new('Charcoal weave',128,128)
yy,xx=np.indices((128,128));a=xx*m.pi/4;c=yy*m.pi/4
l=np.where((xx//8+yy//8)%2,np.sin(a)**2,np.sin(c)**2)
rgb=(.085+.12*l+.015*np.cos(a+c))
tile.pixels.foreach_set(np.stack([rgb*.88,rgb,rgb*1.09,np.ones_like(rgb)],-1).astype('f').ravel());tile.update()
nt=data.materials[5].node_tree;tex=nt.nodes.new('ShaderNodeTexImage');tex.image=tile;tex.location=(-500,300)
nt.links.new(tex.outputs[0],nt.nodes.get('Principled BSDF').inputs[0])
# A second non-overlapping atlas for future paint work
b.context.view_layer.objects.active=o
data.uv_layers.new(name='Paint')
data.uv_layers.active_index=1
b.ops.object.mode_set(mode='EDIT');b.ops.mesh.select_all(action='SELECT')
b.ops.uv.smart_project(angle_limit=1.15,island_margin=.001)
b.ops.object.mode_set(mode='OBJECT')
data.uv_layers.active_index=0;data.uv_layers[0].active_render=True
S.render.fps=30;S.frame_start=1;S.frame_end=61
pb=rig.pose.bones
def key(p,f):
 for field in ['location','rotation_quaternion']:p.keyframe_insert(data_path=field,frame=f,group=p.name)
def place(n,head,rot,f):
 p=pb[n];p.matrix=Matrix.Translation(head)@rot@p.bone.matrix_local.to_3x3().to_4x4()
 b.context.view_layer.update();key(p,f)
def ease(t):
 t=min(1,max(0,t));return t*t*(3-2*t)
def A(n):return pb[n].bone.head_local.copy()
def align(a,c):return a.rotation_difference(c).to_matrix().to_4x4()
rig.animation_data_create()
for clip in ['Walk','Run','Scan','Draw']:
 rig.animation_data.action=None
 for p in pb:p.matrix_basis=Matrix.Identity(4)
 b.context.view_layer.update()
 frames={'Walk':30,'Run':20}.get(clip,60)
 for f in range(1,frames+2):
  S.frame_set(f)
  if f in (1,frames+1):
   for p in pb:key(p,f)
  if clip in ('Walk','Run'):
   run=clip=='Run';phase=(f-1)/frames
   q=phase*m.tau
   shift=Vector((.023*m.sin(q),0,-(.084 if run else .066)+.019*m.cos(q*2+m.pi)))
   place('Pelvis',A('Pelvis')+shift,Matrix.Identity(4),f)
   place('Chest',A('Chest')+shift,Matrix.Rotation(.11*m.cos(q),4,'Z')@Matrix.Rotation(.17 if run else .055,4,'X'),f)
   for sign,t in [(1,'.L'),(-1,'.R')]:
    a=(phase+(0 if sign==1 else .5))%1
    stride=.32 if run else .265
    dy=stride*((4*a-1) if a<.5 else m.cos((a-.5)*m.tau))
    lift=(.235 if run else .135)*max(0,-m.sin(a*m.tau))**1.5
    hip=A('Thigh'+t)+shift;goal=A('Boot'+t)+Vector((-.065*sign,dy,lift))
    u=A('Shin'+t)-A('Thigh'+t);v=A('Boot'+t)-A('Shin'+t)
    d=(goal-hip).length;axis=(goal-hip).normalized()
    k=(d*d+u.length_squared-v.length_squared)/(2*d)
    pole=Vector((.08*sign,-1,0));pole=(pole-axis*pole.dot(axis)).normalized()
    mid=hip+axis*k+pole*m.sqrt(max(0,u.length_squared-k*k))
    place('Thigh'+t,hip,align(u,mid-hip),f)
    place('Shin'+t,mid,align(v,goal-mid),f)
    place('Boot'+t,goal,Matrix.Rotation(-lift*1.15,4,'X'),f)
    for part,angle in [('Arm',sign*(.5 if run else .28)*m.cos(q)),('Forearm',-.86 if run else -.21)]:
     p=pb[part+t];p.rotation_quaternion=p.bone.matrix_local.to_quaternion().inverted()@Matrix.Rotation(angle,4,'X').to_quaternion()@p.bone.matrix_local.to_quaternion();key(p,f)
   for j in range(3):
    p=pb['Cape'+str(j)];p.rotation_quaternion=Matrix.Rotation(.095+.055*m.sin(q-j*.6),4,'X').to_quaternion();key(p,f)
   b.context.view_layer.update()
   place('Prop',A('Prop')+shift,Matrix.Identity(4),f)
   continue
  if clip=='Scan':
   p=pb['Optic'];p.location.x=.027*m.sin((f-1)*m.pi/30);key(p,f)
   for j in range(3):
    p=pb['Cape'+str(j)];p.rotation_quaternion=Matrix.Rotation(.028*m.sin((f-1)*m.pi/30-j*.6),4,'X').to_quaternion();key(p,f)
   continue
  reach=ease((f-1)/17);pull=ease((f-21)/24);settle=ease((f-45)/16)
  for name in ['Index','Middle','Ring','Little','Thumb']:
   p=pb[name+'.R'];p.rotation_quaternion=Matrix.Rotation(.34*m.sin(reach*m.pi)-.16*reach,4,'Z').to_quaternion();key(p,f)
  twist=Matrix.Rotation(.55*reach*(1-settle),4,'Z')
  place('Chest',A('Chest'),twist,f)
  place('Helm',A('Helm'),Matrix.Rotation(.18*reach*(1-settle),4,'Z'),f)
  shoulder=A('Arm.R');elbow=A('Forearm.R');wrist=A('Hand.R')
  grip=wrist+Vector((.025,0,-.103))
  target=A('Prop')+Vector((-.11,-.34,.47))*pull
  target=target.lerp(Vector((-.37,-.475,1.14)),settle)
  palm=grip.lerp(target,reach)+Vector((-.03,-.22,.03))*m.sin(reach*m.pi)
  u=elbow-shoulder;v=grip-elbow
  shoulder=twist@shoulder
  delta=palm-shoulder;d=delta.length;axis=delta.normalized()
  if d>u.length+v.length+.0001:print('overreach',f,d-u.length-v.length)
  k=(u.length_squared-v.length_squared+d*d)/(2*d)
  pole=Vector((-1,-.88,-.45));pole=(pole-axis*pole.dot(axis)).normalized()
  mid=shoulder+axis*k+pole*m.sqrt(max(0,u.length_squared-k*k))
  mid=elbow.lerp(mid,ease((f-1)/4))
  R=align(v,palm-mid)
  place('Arm.R',shoulder,align(u,mid-shoulder),f)
  place('Forearm.R',mid,R,f)
  place('Hand.R',mid+R@(wrist-elbow),R,f)
  place('Prop',target,Matrix.Rotation(-1.57*settle,4,'X'),f)
 rig.animation_data.action.name=clip
 rig.animation_data.action.use_fake_user=True
for title in ['Walk','Run']:
 rig.animation_data.action=b.data.actions[title];errors=[]
 for f in range(1,int(rig.animation_data.action.frame_range[1])+1):
  S.frame_set(f)
  errors.append((pb['Prop'].head-pb['Pelvis'].head-(A('Prop')-A('Pelvis'))).length)
 print('Hip deviation',title,max(errors),flush=True)
rig.animation_data.action=b.data.actions['Draw']
S.frame_set(1)
b.ops.export_scene.gltf(filepath=path+'Aurum.glb',export_animations=True,export_animation_mode='ACTIONS')

tile.filepath_raw=path+'Weave.png';tile.file_format='PNG';tile.save();tile.filepath='//Weave.png'
b.ops.export_scene.fbx(filepath=path+'Aurum.fbx',object_types={'ARMATURE','MESH'},add_leaf_bones=False,bake_anim=True,bake_anim_use_nla_strips=False,bake_anim_use_all_actions=True,bake_anim_simplify_factor=0,path_mode='COPY',embed_textures=True)
tile.filepath=path+'Weave.png';tile.pack()
S.frame_set(1)
S.world=b.data.worlds.new('Studio');S.world.color=(.13,.15,.19)
def aim(a,pos):
 a.location=pos;a.rotation_euler=(Vector((0,0,.93))-a.location).to_track_quat('-Z','Y').to_euler()
for pos,power in [((-2,-3,3),160),((3,-2,2),100),((1,2,3),230)]:
 l=b.data.lights.new('Softbox','AREA');l.energy=power;l.size=1;l.shape="RECTANGLE";l.size_y=4;aim(obj('Studio',l),pos)
S.camera=obj('Portrait',b.data.cameras.new('Camera'));aim(S.camera,(2,-5,1.8));S.camera.data.type='ORTHO';S.camera.data.ortho_scale=1.94
S.render.engine='CYCLES';S.cycles.samples=8;S.render.resolution_x=420;S.render.resolution_y=720;S.render.filepath=path+'preview.png'
o.select_set(False);rig.select_set(True);b.context.view_layer.objects.active=rig
for area in b.context.screen.areas:
 if area.type=='VIEW_3D':
  space=area.spaces.active;space.region_3d.view_distance=3;space.region_3d.view_location=(0,0,.92);space.shading.color_type='MATERIAL';space.overlay.show_extras=False
b.ops.wm.save_as_mainfile(filepath=path+'Aurum.blend')
S.render.film_transparent=True
S.render.resolution_x=500;S.render.resolution_y=960
for name,pos in [('right',(-6,0,.93)),('left',(6,0,.93)),('angle',(-4,-6,1.35)),('rear',(-5,6,1.35)),('front',(0,-6,.93))]:
 aim(S.camera,pos);S.render.filepath=path+name+'.png';b.ops.render.render(write_still=True)
S.render.resolution_x=720;S.render.resolution_y=720
for name,center,scale in [('helmet',1.642,.39),('armor',1.396,.902)]:
 S.camera.location=(0,-6,center);S.camera.rotation_euler=(m.pi/2,0,0);S.camera.data.ortho_scale=scale
 S.render.filepath=path+name+'.png';b.ops.render.render(write_still=True)
S.camera.data.ortho_scale=1.94
S.render.resolution_x=500;S.render.resolution_y=720
for f in [20,45,61]:
 S.frame_set(f);aim(S.camera,(3,-6,1.4));S.render.filepath=path+str(f)+'.png';b.ops.render.render(write_still=True)
rig.animation_data.action=b.data.actions['Walk']
S.render.resolution_x=320;S.render.resolution_y=432;S.cycles.samples=2
aim(S.camera,(-5,-3,1.3))
for f in range(1,31,2):
 S.frame_set(f);S.render.filepath=path+'motion/%03d.png'%f;b.ops.render.render(write_still=True)
b.ops.wm.read_factory_settings(use_empty=True)
b.ops.import_scene.gltf(filepath=path+"Aurum.glb")
for ob in b.context.scene.objects:
 if ob.type=="MESH":print("Verified",len(ob.vertex_groups),all(abs(sum(w.weight for w in v.groups)-1)<.001 for v in ob.data.vertices),sum(len(v.groups)>1 for v in ob.data.vertices),flush=True)

print('Clips',[(a.name,tuple(a.frame_range)) for a in b.data.actions],flush=True)

b.ops.wm.read_factory_settings(use_empty=True)
b.ops.import_scene.fbx(filepath=path+'Aurum.fbx')
print('FBX check',[(o.name,len(o.data.bones)) for o in b.context.scene.objects if o.type=='ARMATURE'],[(a.name,tuple(a.frame_range)) for a in b.data.actions],flush=True)
