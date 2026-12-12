# Boxwrench v7

Open Aurum.blend and press Space to play Draw. The scene uses 30 fps and frames 1–61. Switch actions in the Dope Sheet's Action Editor with Aurum Rig selected. Set the timeline back to frame 1 when switching. For manual posing, duplicate the action first, select the armature, enter Pose Mode and toggle In Front in Armature Properties > Viewport Display to see the bones.

Import Aurum.glb as a skeletal model with animations. Use a generic skeleton and start with Scan looping. Play Draw once, holding its last frame. Play Draw backwards to return to the starting pose before resuming Scan. The clips key the full rig, so playing Scan over Draw at full weight will reset the draw pose. Use a bone mask for simultaneous playback. Use environment lighting for metallic surfaces.

Draw uses the right hand across to the left hip, with torso rotation. The scabbard follows Pelvis. Prop is a child of Hand.R with animated local transforms. For a custom held pose, copy the final Draw frame including Prop, then pose the arm. For new sheathed motion, keep Prop fixed relative to Pelvis using a constraint and bake it before export. It will otherwise follow the moving hand. The mesh uses weighted regions rather than detachable game objects.

This is an FK rig with 39 bones including two segments per finger and one per thumb. The model has no runtime IK or root motion. Cape movement is keyed. Check plate overlap at large joint angles. The cloth texture is embedded and uses projected UVs. The rest uses material colors. A second UV set called Paint is ready for custom texturing.

Walk loops over frames 1–31 and Run over 1–21. Scan and Draw use 1–61. Set the Blender playback range accordingly. The walk and run are in place with nominal speeds of 1.06 and 1.92 metres per second.

To regenerate with Blender 5.3, run blender -b -t 12 -P build.py in a copy of this folder. This overwrites the generated model files and renders. The script starts with a blank scene and performs GLB and FBX reimports at the end.

## Unity handoff

Use Aurum.fbx and Weave.png together. Start with a Generic rig so the custom optic, cape and prop bones remain available. Preview the actions ending in Scan, Draw, Walk and Run. Check a standing height of about 1.8 metres. Materials may require adjustment for your rendering pipeline. The dark Mantle should use Weave.png and render both sides. Use red emission for Optic and a dimmer red for Red falloff. Check the metal under a reflection probe before adjusting its color.

The Unity demo uses copies of the FBX and weave texture. Preserve Unity metadata when refreshing them. See the [asset flow](../../docs/architecture.md) and [verification steps](../../docs/development.md). The GLB is available separately. Use `lighting.py` with the Blender scene for a low-key material study.
