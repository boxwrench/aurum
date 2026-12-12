# usage: blender -b -P retexture.py -- in.glb base_color.png out.glb
import bpy, sys
src, tex, dst = sys.argv[sys.argv.index("--")+1:][:3]
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.gltf(filepath=src)
img = bpy.data.images.load(tex)
for o in [o for o in bpy.context.scene.objects if o.type == 'MESH']:
    o.data.materials.clear()
    m = bpy.data.materials.new("knight"); m.use_nodes = True
    bsdf = m.node_tree.nodes["Principled BSDF"]
    t = m.node_tree.nodes.new("ShaderNodeTexImage"); t.image = img
    m.node_tree.links.new(t.outputs["Color"], bsdf.inputs["Base Color"])
    o.data.materials.append(m)
bpy.ops.export_scene.gltf(filepath=dst, export_format='GLB')
