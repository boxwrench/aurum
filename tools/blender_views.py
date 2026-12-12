# usage: blender -b -P blender_views.py -- in.glb out_prefix
import bpy, sys, math
from mathutils import Vector
argv = sys.argv[sys.argv.index("--")+1:]
src, prefix = argv[0], argv[1]
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.gltf(filepath=src)
objs = [o for o in bpy.context.scene.objects if o.type == 'MESH']
pts = [o.matrix_world @ Vector(c) for o in objs for c in o.bound_box]
mn = Vector((min(p.x for p in pts), min(p.y for p in pts), min(p.z for p in pts)))
mx = Vector((max(p.x for p in pts), max(p.y for p in pts), max(p.z for p in pts)))
ctr = (mn+mx)/2; size = mx-mn
print("BBOX", tuple(mn), tuple(mx), "SIZE", tuple(size))
sc = bpy.context.scene
sc.render.engine = 'BLENDER_WORKBENCH'
sc.display.shading.light = 'STUDIO'; sc.display.shading.color_type = 'TEXTURE'
sc.render.resolution_x = 600; sc.render.resolution_y = 900
sc.render.film_transparent = False
sc.world = bpy.data.worlds.new("w"); sc.world.color = (0.93,0.94,0.96)
cam = bpy.data.objects.new("c", bpy.data.cameras.new("c")); sc.collection.objects.link(cam); sc.camera = cam
cam.data.type = 'ORTHO'
h = max(size)*1.1; cam.data.ortho_scale = h
d = max(size)*3
# glTF import is Y-up -> Blender Z-up; views around Z
for name, az in [("front",0),("right",90),("back",180),("left",270)]:
    a = math.radians(az)
    cam.location = ctr + Vector((math.sin(a)*-d*-1*0 + d*math.sin(a), -d*math.cos(a), 0))
    direction = ctr - cam.location
    cam.rotation_euler = direction.to_track_quat('-Z','Y').to_euler()
    sc.render.filepath = f"{prefix}_{name}.png"
    bpy.ops.render.render(write_still=True)
