# Look-development spike: render Aurum v6 in three looks.
# usage: blender -b -P lookdev.py -- <realistic|gits|eva|lore> <out.png> [frame] [action]
import bpy, sys, math, os
from mathutils import Vector

args = sys.argv[sys.argv.index("--") + 1:]
MODE, OUT = args[0], args[1]
SRC = os.path.join(os.path.dirname(os.path.abspath(__file__)), "../../golden_knight/v6/Aurum.glb")

PALETTES = {
    "lore": dict(shadow=(0.022, 0.026, 0.034), mid=(0.28, 0.32, 0.39), lit=(0.90, 0.95, 1.0),
                 t1=0.10, t2=0.40, spec=(1.0, 1.0, 1.0), spec_t=0.55,
                 rim=(1.0, 0.58, 0.22), rim_t=0.80, rim_k=0.75,
                 haze=(0.011, 0.013, 0.017), haze_near=4.0, haze_far=22.0, haze_max=0.75,
                 line=(0.0, 0.0, 0.0), line_w=1.4, world="flat"),
    "gits": dict(shadow=(0.09, 0.20, 0.20), mid=(0.42, 0.60, 0.56), lit=(1.0, 0.86, 0.62),
                 t1=0.12, t2=0.42, spec=(1.0, 0.92, 0.72), spec_t=0.55,
                 rim=(1.0, 0.55, 0.22), rim_t=0.80, rim_k=0.55,
                 haze=(0.06, 0.15, 0.14), haze_near=3.0, haze_far=18.0, haze_max=0.85,
                 line=(0.02, 0.07, 0.06), line_w=1.3, world="flat"),
    "eva": dict(shadow=(0.10, 0.03, 0.17), mid=(0.10, 0.03, 0.17), lit=(1.0, 0.90, 0.78),
                t1=0.30, t2=0.30, spec=(1.0, 1.0, 1.0), spec_t=0.62,
                rim=(1.0, 0.42, 0.08), rim_t=0.76, rim_k=1.0,
                haze=(0.20, 0.06, 0.26), haze_near=4.0, haze_far=30.0, haze_max=0.55,
                line=(0.01, 0.0, 0.02), line_w=2.1, world="gradient",
                sky_top=(0.95, 0.40, 0.08), sky_bot=(0.16, 0.04, 0.24)),
}

bpy.ops.wm.read_factory_settings(use_empty=True)
sc = bpy.context.scene
bpy.ops.import_scene.gltf(filepath=SRC)
for o in list(sc.objects):
    if o.name.startswith("Icosphere"):          # stray 2 m helper sphere in the v6 export
        bpy.data.objects.remove(o, do_unlink=True)
if len(args) > 2:
    rig = next(o for o in sc.objects if o.type == 'ARMATURE')
    act = bpy.data.actions.get(args[3] if len(args) > 3 else "Draw")
    rig.animation_data_create(); rig.animation_data.action = act
    sc.frame_set(int(args[2]))

# ---------------- environment ----------------
def mat_principled(name, color, metal=0.0, rough=0.5):
    m = bpy.data.materials.new(name); m.use_nodes = True
    b = m.node_tree.nodes["Principled BSDF"]
    b.inputs["Base Color"].default_value = (*color, 1); b.inputs["Metallic"].default_value = metal
    b.inputs["Roughness"].default_value = rough
    return m

iron = mat_principled("Env Iron", (0.05, 0.055, 0.06), 0.85, 0.35)
floor_m = mat_principled("Env Wet Floor", (0.03, 0.032, 0.035), 0.6, 0.08)
lamp_m = bpy.data.materials.new("Env Lamp"); lamp_m.use_nodes = True
lb = lamp_m.node_tree.nodes["Principled BSDF"]
lb.inputs["Emission Color"].default_value = (1.0, 0.55, 0.18, 1); lb.inputs["Emission Strength"].default_value = 30

def add(obj, m):
    obj.data.materials.append(m); return obj

bpy.ops.mesh.primitive_plane_add(size=40, location=(0, 6, 0)); add(bpy.context.object, floor_m)
# ribbed pillar, left of the knight
bpy.ops.mesh.primitive_cylinder_add(vertices=24, radius=0.5, depth=7, location=(-1.9, 1.6, 3.5)); add(bpy.context.object, iron)
for z in [0.25, 1.2, 2.4, 3.6, 4.8]:
    bpy.ops.mesh.primitive_torus_add(major_radius=0.53, minor_radius=0.07, location=(-1.9, 1.6, z)); add(bpy.context.object, iron)
# back wall with vertical ribs and a distant warm arch
bpy.ops.mesh.primitive_cube_add(size=1, location=(0, 9, 4)); w = bpy.context.object; w.scale = (24, 0.5, 8); add(w, iron)
for x in [-8, -5.5, -3, 3, 5.5, 8]:
    bpy.ops.mesh.primitive_cube_add(size=1, location=(x, 8.5, 4)); r = bpy.context.object; r.scale = (0.35, 0.6, 8); add(r, iron)
bpy.ops.mesh.primitive_cube_add(size=1, location=(0.9, 8.7, 1.6)); a = bpy.context.object; a.scale = (1.6, 0.3, 3.2); add(a, lamp_m)
# pipes along the right
for i, z in enumerate([0.35, 0.75]):
    bpy.ops.mesh.primitive_cylinder_add(vertices=20, radius=0.16, depth=14, location=(2.4, 3.0, z), rotation=(math.pi / 2, 0, 0))
    add(bpy.context.object, iron)

# ---------------- camera ----------------
cam = bpy.data.objects.new("Cam", bpy.data.cameras.new("Cam")); sc.collection.objects.link(cam); sc.camera = cam
cam.data.lens = 38
cam.location = Vector((1.9, -4.1, 0.8)); target = Vector((0.1, 0.4, 1.0))
cam.rotation_euler = (target - cam.location).to_track_quat('-Z', 'Y').to_euler()
sc.render.resolution_x, sc.render.resolution_y = 1600, 900
import os
if os.environ.get("LD_SMALL") == "1": sc.render.resolution_percentage = 25

# ---------------- lights (from the lore scenes) ----------------
def light(name, kind, loc, color, power, aim=Vector((0, 0, 1.0)), size=0.3, spot=None):
    d = bpy.data.lights.new(name, kind); d.color = color; d.energy = power
    if kind in ('AREA',): d.size = size
    if kind in ('POINT', 'SPOT'): d.shadow_soft_size = size
    if spot: d.spot_size = math.radians(spot); d.spot_blend = 0.35
    o = bpy.data.objects.new(name, d); sc.collection.objects.link(o); o.location = loc
    o.rotation_euler = (aim - Vector(loc)).to_track_quat('-Z', 'Y').to_euler()
    return o

LORE = MODE in ("lore", "realistic")
if LORE:
    light("Key shaft", 'SPOT', (0.25, -0.7, 5.6), (0.75, 0.86, 1.0), 3200, aim=Vector((0, -0.1, 0.6)), size=0.12, spot=30)
else:
    light("Key shaft", 'SPOT', (0.8, -1.2, 5.0), (0.75, 0.86, 1.0), 2600, size=0.15, spot=38)
light("Rim amber L", 'AREA', (-1.4, 1.6, 2.2), (1.0, 0.58, 0.22), 380, aim=Vector((0, 0, 1.3)), size=0.4)
light("Rim amber R", 'AREA', (1.5, 1.3, 1.5), (1.0, 0.6, 0.25), 300, aim=Vector((0, 0, 1.1)), size=0.4)
if MODE != "lore":
    light("Fill cool", 'AREA', (2.5, -3.5, 1.5), (0.6, 0.7, 0.9), 8 if LORE else 45, aim=Vector((0, 0, 1.0)), size=3)
light("Arch glow", 'POINT', (0.9, 7.8, 1.8), (1.0, 0.55, 0.2), 120 if MODE == "lore" else 1500, size=0.5)

# ---------------- world ----------------
world = bpy.data.worlds.new("W"); sc.world = world; world.use_nodes = True
wn, wl = world.node_tree.nodes, world.node_tree.links
bg = wn["Background"]

ee = sc.eevee
ee.taa_render_samples = 64
import os
if os.environ.get("LD_RAY") == "1":   # raytracing segfaults headless on this AMD driver
    try: ee.use_raytracing = True
    except Exception: pass

def mix_node(nt, blend, a, b, fac=1.0):
    m = nt.nodes.new('ShaderNodeMix'); m.data_type = 'RGBA'; m.blend_type = blend
    m.inputs['Factor'].default_value = fac
    for sock, val in ((m.inputs[6], a), (m.inputs[7], b)):
        if isinstance(val, tuple): sock.default_value = (*val, 1)
        else: nt.links.new(val, sock)
    return m.outputs[2]

def ramp_node(nt, stops):
    r = nt.nodes.new('ShaderNodeValToRGB'); r.color_ramp.interpolation = 'CONSTANT'
    els = r.color_ramp.elements
    els[0].position, els[0].color = stops[0][0], (*stops[0][1], 1)
    els[1].position, els[1].color = stops[1][0], (*stops[1][1], 1)
    for pos, col in stops[2:]:
        e = els.new(pos); e.color = (*col, 1)
    return r

def shade_value(nt, bsdf):
    s = nt.nodes.new('ShaderNodeShaderToRGB'); nt.links.new(bsdf.outputs[0], s.inputs[0])
    bw = nt.nodes.new('ShaderNodeRGBToBW'); nt.links.new(s.outputs[0], bw.inputs[0])
    return bw.outputs[0]

def toonify(m, P):
    nt = m.node_tree; N, L = nt.nodes, nt.links
    b = N.get("Principled BSDF"); outn = next(n for n in N if n.type == 'OUTPUT_MATERIAL')
    if b is None: return
    emit = b.inputs["Emission Strength"].default_value
    bc = b.inputs["Base Color"]
    base = bc.links[0].from_socket if bc.is_linked else tuple(bc.default_value[:3])
    metal = b.inputs["Metallic"].default_value
    is_env = m.name.startswith("Env")
    if emit > 0.5:                                    # optic / red falloff / lamps stay glowing
        e = N.new('ShaderNodeEmission'); e.inputs[0].default_value = b.inputs["Emission Color"].default_value
        e.inputs[1].default_value = 1.1 if is_env else (6.0 if emit > 2 else 1.5)
        L.new(e.outputs[0], outn.inputs['Surface']); return
    # diffuse bands
    diff = N.new('ShaderNodeBsdfDiffuse')
    rd = ramp_node(nt, [(0.0, P["shadow"]), (P["t1"], P["mid"]), (P["t2"] + 1e-3, P["lit"])])
    L.new(shade_value(nt, diff), rd.inputs[0])
    col = mix_node(nt, 'MULTIPLY', base, rd.outputs[0])
    # hard specular band (bigger on metals)
    gl = N.new('ShaderNodeBsdfGlossy'); gl.inputs['Roughness'].default_value = 0.28
    rs = ramp_node(nt, [(0.0, (0, 0, 0)), (P["spec_t"], P["spec"])])
    L.new(shade_value(nt, gl), rs.inputs[0])
    col = mix_node(nt, 'ADD', col, rs.outputs[0], fac=0.0 if is_env else (0.85 if metal > 0.5 else 0.25))
    # rim
    lw = N.new('ShaderNodeLayerWeight'); lw.inputs['Blend'].default_value = 0.35
    rr = ramp_node(nt, [(0.0, (0, 0, 0)), (P["rim_t"], P["rim"])])
    L.new(lw.outputs['Facing'], rr.inputs[0])
    col = mix_node(nt, 'ADD', col, rr.outputs[0], fac=0.0 if is_env else P["rim_k"])
    # distance haze
    cd = N.new('ShaderNodeCameraData'); mr = N.new('ShaderNodeMapRange')
    mr.inputs['From Min'].default_value, mr.inputs['From Max'].default_value = P["haze_near"], P["haze_far"]
    mr.inputs['To Min'].default_value, mr.inputs['To Max'].default_value = 0.0, P["haze_max"]
    L.new(cd.outputs['View Distance'], mr.inputs['Value'])
    hm = N.new('ShaderNodeMix'); hm.data_type = 'RGBA'
    L.new(mr.outputs['Result'], hm.inputs['Factor']); L.new(col, hm.inputs[6]); hm.inputs[7].default_value = (*P["haze"], 1)
    e = N.new('ShaderNodeEmission'); L.new(hm.outputs[2], e.inputs[0])
    L.new(e.outputs[0], outn.inputs['Surface'])

if MODE == "realistic":
    bg.inputs[0].default_value = (0.008, 0.010, 0.016, 1); bg.inputs[1].default_value = 1.0
    if os.environ.get("LD_NOVOL") != "1":
        vol = wn.new('ShaderNodeVolumePrincipled')
        vol.inputs['Density'].default_value = 0.006
        vol.inputs['Color'].default_value = (0.7, 0.75, 0.85, 1)
        wl.new(vol.outputs[0], wn["World Output"].inputs['Volume'])
    for mname in ("Optic",):
        m = bpy.data.materials.get(mname)
        if m: m.node_tree.nodes["Principled BSDF"].inputs["Emission Strength"].default_value = 25
    lb.inputs["Emission Strength"].default_value = 6
    sc.view_settings.view_transform = 'AgX'; sc.view_settings.look = 'AgX - Medium High Contrast'
else:
    P = PALETTES[MODE]
    iron.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (0.07, 0.075, 0.08, 1) if MODE == "lore" else (0.13, 0.14, 0.15, 1)
    floor_m.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (0.06, 0.065, 0.07, 1) if MODE == "lore" else (0.10, 0.11, 0.12, 1)
    for m in list(bpy.data.materials):
        if m.use_nodes: toonify(m, P)
    sc.view_settings.view_transform = 'Standard'
    if P["world"] == "flat":
        bg.inputs[0].default_value = (*P["haze"], 1)
    else:
        tc = wn.new('ShaderNodeTexCoord'); sep = wn.new('ShaderNodeSeparateXYZ')
        wl.new(tc.outputs['Window'], sep.inputs[0])
        r = wn.new('ShaderNodeValToRGB')
        r.color_ramp.elements[0].color = (*P["sky_bot"], 1); r.color_ramp.elements[0].position = 0.25
        r.color_ramp.elements[1].color = (*P["sky_top"], 1); r.color_ramp.elements[1].position = 0.95
        wl.new(sep.outputs['Y'], r.inputs[0]); wl.new(r.outputs[0], bg.inputs[0])
    # ink lines (Freestyle)
    sc.render.use_freestyle = True
    sc.render.line_thickness_mode = 'ABSOLUTE'; sc.render.line_thickness = 1.0
    fs = sc.view_layers[0].freestyle_settings; fs.crease_angle = math.radians(138)
    ls = fs.linesets[0] if len(fs.linesets) else fs.linesets.new("Ink")
    ls.select_by_visibility = True
    ls.select_silhouette = ls.select_border = ls.select_crease = True
    if ls.linestyle is None: ls.linestyle = bpy.data.linestyles.new("Ink")
    ls.linestyle.color = P["line"]; ls.linestyle.thickness = P["line_w"]

sc.render.filepath = OUT
bpy.ops.render.render(write_still=True)
print("WROTE", OUT)
