"""Run in a fresh Blender background process. All dimensions in metres."""
from pathlib import Path
from math import sin, cos, tau
import bpy

base = Path(__file__).resolve().parent
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.context.scene.unit_settings.system = 'METRIC'
parts = {key: ([], []) for key in ('Iron', 'Steel', 'Black', 'Brass')}

def lathe(key, profile, count=24, angle=None, radius=0, height=0):
    verts, faces = parts[key]
    first = len(verts)
    for z, r in profile:
        for i in range(count):
            a = tau*i/count
            x, y = r*cos(a), r*sin(a)
            if angle is None:
                verts.append((x,y,z))
            else:
                c,s = cos(angle),sin(angle)
                verts.append(((radius+z)*c-x*s,(radius+z)*s+x*c,height+y))
    for row in range(len(profile)-1):
        for i in range(count):
            a = first+row*count+i
            b = first+row*count+(i+1)%count
            faces.append((a,b,b+count,a+count))
    last = first+(len(profile)-1)*count
    faces.extend([tuple(reversed(range(first,first+count))), tuple(range(last,last+count))])

def ring(key,z,r,h,b):
    lathe(key,[(z,r-b),(z+b,r),(z+h-b,r),(z+h,r-b)])

lathe('Iron',[(0,.85),(.5,.85),(1.2,.76),(4.8,.76),(5.6,.84),(11,.79),(12,.70)])
ring('Steel',0,1.08,.25,.045)
ring('Black',.22,1.01,.29,.025)
ring('Steel',.49,.94,.12,.02)
ring('Black',11,.38,4,.04)
for z in (.35,1.32,4.8,6,8,10):
    ring('Black',z-.125,.96,.25,.02)
    for offset in (-.14,.10):
        ring('Brass',z+offset,.98,.04,.009)
    for i in range(12):
        lathe('Brass',[(0,.066),(.044,.066),(.06,.051)],6,i*tau/12,.954,z)
# Tapered radial buttresses with a stepped shoulder and narrow brass inlay.
for i in range(12):
    a = tau*(i+.5)/12
    for key, width, offset in [('Steel',.078,0),('Brass',.018,.009)]:
        vs,fs = parts[key]
        start = len(vs)
        for z,r in [(.53,1.015),(.74,.994),(1.04,.89),(1.3,.87),(4.68,.87),(5.16,.945),(5.5,.88),(11,.86)]:
            for x,y in [(r-.14,-width),(r+offset,-width),(r+offset,width),(r-.14,width)]:
                vs.append((x*cos(a)-y*sin(a),x*sin(a)+y*cos(a),z))
        for j in range(7):
            for k in range(4):
                p,q = start+j*4+k,start+j*4+(k+1)%4
                fs.append((p,q,q+4,p+4))
        fs.extend([(start+3,start+2,start+1,start),tuple(range(start+28,start+32))])

for key,(vs,fs) in parts.items():
    mesh = bpy.data.meshes.new(key)
    mesh.from_pydata(vs,[],fs)
    assert not mesh.validate()
    mesh.update()
    ob = bpy.data.objects.new(key,mesh)
    bpy.context.collection.objects.link(ob)
    print(key,len(mesh.loop_triangles))
bpy.ops.export_scene.fbx(filepath=str(base.parent/'Courtyard/Assets/Resources/FlutedColumn.fbx'),
    axis_forward='-Z',axis_up='Y',bake_space_transform=True,bake_anim=False)
