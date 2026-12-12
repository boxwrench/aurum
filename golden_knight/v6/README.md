# Boxwrench v6

Open Aurum.blend and press Space to play Draw. The scene uses 30 fps and frames 1–61. Switch actions in the Dope Sheet's Action Editor with Aurum Rig selected. Set the timeline back to frame 1 when switching. For manual posing, duplicate the action first, select the armature, enter Pose Mode and toggle In Front in Armature Properties > Viewport Display to see the bones.

Import Aurum.glb as a skeletal model with animations. Use a generic skeleton and start with Scan looping. Play Draw once, holding its last frame. Play Draw backwards to return to the starting pose before resuming Scan. The clips key the full rig, so playing Scan over Draw at full weight will reset the draw pose. Use a bone mask for simultaneous playback. Use environment lighting for metallic surfaces.

Draw uses the right hand across to the left hip, with torso rotation. The scabbard follows Pelvis. Prop is a child of Hand.R with animated local transforms. For a custom held pose, copy the final Draw frame including Prop, then pose the arm. For new sheathed motion, keep Prop fixed relative to Pelvis using a constraint and bake it before export. It will otherwise follow the moving hand. The mesh uses weighted regions rather than detachable game objects.

This is an FK rig with no finger controls, runtime IK, collision shapes, root motion, walking clips or engine controller. Cape movement is keyed. Check plate overlap at large joint angles. The cloth texture is embedded and uses projected UVs. The rest uses material colors. For a custom paint job make a separate unwrapped UV set.

To regenerate with Blender 5.3, run blender -b -t 12 -P build.py in a copy of this folder. This overwrites the generated model files and renders. The script starts with a blank scene and performs GLB and FBX reimports at the end.

## Unity handoff

Use Aurum.fbx and Weave.png together. Start with a Generic rig so the custom optic, cape and prop bones remain available. Preview the actions ending in Scan and Draw. Check a standing height of about 1.8 metres. Materials may require adjustment for your rendering pipeline. The dark Mantle should use Weave.png and render both sides. Use red emission for Optic and a dimmer red for Red falloff. Check the metal under a reflection probe before adjusting its color.

## Environment workflow

For a playable demo, build a small section of the world first. In Unity, block out a walkway with a bend, one large column, a low pipe run and a distant arch. Test camera clearance and the knight's silhouette at game scale. In Blender, replace each block with a reusable mesh using metre units and a shared grid. Keep collision shapes simple and separate from decorative rivets. In Unity, assemble the modules and add wet floor materials, reflection probes, light pools, fog and rain. Test the frame time on the target machine before expanding.

For a rendered cinematic, keep the environment in Blender. The included lighting.py renders a low-key material study when run against Aurum.blend. The scene contains the character and studio lights only.
