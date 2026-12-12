# Run on a copy of the open Aurum scene to render a low-key material study.
import bpy as b,os
from mathutils import Vector
s=b.context.scene;s.frame_set(1);s.world.color=(.016,.023,.038)
c=s.camera;c.location=(-3.7,-4,1.42);c.rotation_euler=(Vector((0,0,1.31))-c.location).to_track_quat('-Z','Y').to_euler();c.data.ortho_scale=1.18
for l,(pos,power,col,size) in zip([o for o in s.objects if o.type=='LIGHT'],[((-3,-2,4),115,(.72,.82,1),.6),((2,-3,1.6),44,(1,.74,.43),.4),((1,2,4),320,(.8,.89,1),1.2)]):
 l.location=pos;l.data.energy=power;l.data.color=col;l.data.size=size;l.rotation_euler=(Vector((0,0,1.26))-l.location).to_track_quat('-Z','Y').to_euler()
s.render.resolution_x=880;s.render.resolution_y=880;s.cycles.samples=14;s.render.film_transparent=False;s.render.filepath=os.path.abspath('steel.png')
b.ops.render.render(write_still=True)
