"""Export articulated voxel surfaces into the character's single-canvas viewer."""
from pathlib import Path
import numpy as np,base64,json
p=Path(__file__).resolve().parent
v=np.load(p/'volume.npy'); labels=np.load(p/'parts.npy'); occupied=v[...,3]>0
# x,y,z, face direction, RGB, bone. Keep internal joint faces to avoid open holes.
records=[]
for direction,(dz,dy,dx) in enumerate(((0,0,-1),(0,0,1),(0,-1,0),(0,1,0),(-1,0,0),(1,0,0))):
 padded=np.pad(labels,1)
 neighbour=padded[1+dz:177+dz,1+dy:59+dy,1+dx:77+dx]
 surface=occupied&(neighbour!=labels)
 z,y,x=np.nonzero(surface)
 records.append(np.column_stack([x,y,z,np.full(len(z),direction),v[z,y,x,:3],labels[z,y,x]]).astype(np.uint8))
faces=np.concatenate(records)
payload={'faces':base64.b64encode(faces.tobytes()).decode(),'faceCount':len(faces)}
html=(p/'animation.html').read_text().replace('/*__RIG__*/null',json.dumps(payload))
(p/'animated.html').write_text(html)
(p/'index.html').write_text(html)
print('Exported',len(faces),'rig surface faces')
