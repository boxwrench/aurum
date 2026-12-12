# usage: blender -b -P blender_closeup.py -- in.glb out.png z_lo_frac z_hi_frac [azimuth_deg]
import bpy, sys, math
from mathutils import Vector
a = sys.argv[sys.argv.index("--")+1:]
src, out, lo, hi = a[0], a[1], float(a[2]), float(a[3]); az = float(a[4]) if len(a) > 4 else 0
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.gltf(filepath=src)
objs = [o for o in bpy.context.scene.objects if o.type == 'MESH']
pts = [o.matrix_world @ Vector(c) for o in objs for c in o.bound_box]
mn = Vector((min(p.x for p in pts), min(p.y for p in pts), min(p.z for p in pts)))
mx = Vector((max(p.x for p in pts), max(p.y for p in pts), max(p.z for p in pts)))
H = mx.z - mn.z; zlo = mn.z + lo*H; zhi = mn.z + hi*H
ctr = Vector(((mn.x+mx.x)/2, (mn.y+mx.y)/2, (zlo+zhi)/2))
sc = bpy.context.scene; sc.render.engine = 'BLENDER_WORKBENCH'
sc.display.shading.light = 'STUDIO'; sc.display.shading.color_type = 'TEXTURE'
sc.render.resolution_x = 700; sc.render.resolution_y = int(700*(zhi-zlo)/ (0.62*H)) if False else 700
sc.world = bpy.data.worlds.new("w"); sc.world.color = (0.93,0.94,0.96)
cam = bpy.data.objects.new("c", bpy.data.cameras.new("c")); sc.collection.objects.link(cam); sc.camera = cam
cam.data.type = 'ORTHO'; cam.data.ortho_scale = max(zhi-zlo, 0.5*H)
r = math.radians(az); d = H*3
cam.location = ctr + Vector((d*math.sin(r), -d*math.cos(r), 0))
cam.rotation_euler = (ctr - cam.location).to_track_quat('-Z','Y').to_euler()
sc.render.filepath = out; bpy.ops.render.render(write_still=True)
