# usage: blender -b -P blender_decimate.py -- in.glb out.glb target_faces
import bpy, sys
src, dst, target = sys.argv[sys.argv.index("--")+1:][:3]
target = int(target)
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.gltf(filepath=src)
meshes = [o for o in bpy.context.scene.objects if o.type == 'MESH']
total = sum(len(o.data.polygons) for o in meshes)
print("FACES_BEFORE", total)
ratio = min(1.0, target/total)
for o in meshes:
    bpy.context.view_layer.objects.active = o
    m = o.modifiers.new("d", 'DECIMATE'); m.ratio = ratio
    bpy.ops.object.modifier_apply(modifier=m.name)
print("FACES_AFTER", sum(len(o.data.polygons) for o in meshes))
bpy.ops.export_scene.gltf(filepath=dst, export_format='GLB')
