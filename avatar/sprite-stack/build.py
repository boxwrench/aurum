"""Character-specific preparation; upstream slicer and viewer remain unmodified."""
from pathlib import Path
import sys, json
import numpy as np
from collections import deque
from PIL import Image, ImageDraw
ROOT=Path(__file__).resolve().parent
sys.path.insert(0,str(ROOT/'vendor'))
import views_to_slices as ss
H,W,L=176,76,58
source=Image.open(ROOT/'reference.png').convert('RGBA')
def extract(box, width):
    a=np.array(source.crop(box))
    a=ss.remove_background(a, tol=46)
    rgb=a[...,:3].astype(int)
    bg=np.median(np.array([rgb[0,0],rgb[0,-1]]),axis=0)
    close=np.abs(rgb-bg).max(axis=-1)<48
    # Clear enclosed parchment gaps in the lower legs, preserving armor highlights.
    close[:int(len(a)*.76)]=False
    a[close,3]=0
    mask=a[...,3]>0; seen=np.zeros(mask.shape,bool); biggest=[]
    for sy,sx in zip(*np.nonzero(mask)):
        if seen[sy,sx]: continue
        q=deque([(sy,sx)]); seen[sy,sx]=True; component=[]
        while q:
            y,x=q.popleft(); component.append((y,x))
            for ny,nx in ((y-1,x),(y+1,x),(y,x-1),(y,x+1)):
                if 0<=ny<len(mask) and 0<=nx<mask.shape[1] and mask[ny,nx] and not seen[ny,nx]:
                    seen[ny,nx]=True; q.append((ny,nx))
        if len(component)>len(biggest): biggest=component
    a[...,3]=0
    for y,x in biggest: a[y,x,3]=255
    # Eliminate cast-shadow residue below the feet by keeping the main figure bounds.
    im=Image.fromarray(a)
    bounds=im.getbbox()
    im=im.crop(bounds)
    im=im.resize((width,H),Image.Resampling.LANCZOS)
    a=np.array(im); a[...,3]=np.where(a[...,3]>160,255,0)
    return a
front=extract((205,13,449,552),W)
back=extract((205,550,445,1081),W)
side=extract((1065,13,1263,557),L)
# Top is inferred: a rounded footprint, with depth read from the side silhouette.
top=Image.new('RGBA',(W,L)); d=ImageDraw.Draw(top)
d.rounded_rectangle((0,0,W-1,L-1),radius=10,fill=(80,75,60,255))
top=np.array(top)
# Match source palettes and align side nose to +Y, back to front coordinates.
top,side,front,back=ss.one_palette([top,side,front,back],48)
# Preserve the tiny red visor which palette reduction otherwise loses.
front[16:18,36:39,:3]=(230,28,12)
side_aligned=side[:,::-1].copy(); back_aligned=back[:,::-1].copy()
# Rounded anatomical cross sections avoid the rectangular slabs of a visual hull.
# The cape is a thin rear shell, rather than a solid extrusion through the legs.
vol=np.zeros((H,L,W,4),dtype=np.uint8)
yy,xx=np.mgrid[:L,:W]
labels3d=np.zeros((H,L,W),dtype=np.uint8)
active_part=0
def part(row, x0, x1, cy, depth, source_view=front, cape=False, use_side=False):
    lo=max(0,int(x0)); hi=min(W,int(x1)+1)
    valid=np.flatnonzero(source_view[row,lo:hi,3]>0)+lo
    if len(valid)<2:return
    left,right=valid[0],valid[-1]
    cx=(left+right)/2; rx=(right-left+1)/2
    nx=(xx-cx)/rx
    if row/H<.18: depth=min(depth,max(1.2,rx*.85))
    # Elliptic armor, with a broad gently curved rear cape surface.
    half=depth*np.sqrt(np.maximum(0,1-nx*nx))
    if cape: half=np.full_like(half,depth)
    mask=(np.abs(nx)<=1)&(np.abs(yy-cy)<=half)
    z=H-1-row
    f=front[row,np.clip(xx,0,W-1),:3].astype(float)
    b=back_aligned[row,np.clip(xx,0,W-1),:3].astype(float)
    # Continuous front/back transition along the curved cross-section.
    t=np.clip((yy-cy)/max(depth,1)*.7+.5,0,1)[...,None]
    if cape: colour=b
    else:
        colour=f*t+b*(1-t)
        side_colour=side_aligned[row,np.clip(yy,0,L-1),:3].astype(float)
        side_valid=(side_aligned[row,np.clip(yy,0,L-1),3]>0)
        # The full side-view image includes an arm over the torso: projecting it
        # onto every part paints a second arm on the body. Only use it on the head.
        side_weight=(np.clip(np.abs(nx),0,1)**4*.8*side_valid*use_side)[...,None]
        colour=colour*(1-side_weight)+side_colour*side_weight
        # A restrained side tone makes curves read as a solid surface.
        shading=(.78+.22*np.sqrt(np.maximum(0,1-nx*nx)))[...,None]
        colour*=shading
    colour=np.clip(colour,0,255).astype(np.uint8)
    vol[z,mask,:3]=colour[mask]; vol[z,mask,3]=255
    labels3d[z,mask]=active_part
for row in range(H):
    r=row/H
    # Waist-hung skirt immediately behind the legs (rear leg edge is Y=23).
    # Start below the belt and exclude the arms from its source crop.
    # Backpack is farther rearward, Y=11..19; skirt stays at Y=20..22.
    if .46<r<.90:
        flare=np.clip((r-.46)/(.90-.46),0,1)
        inset=.23-.12*flare
        active_part=11
        part(row,W*inset,W*(1-inset),21,1.5,back_aligned,True)
    if r<.18:
        active_part=1
        part(row,W*.22,W*.78,30,11,use_side=True)
    elif r<.46:
        active_part=2
        part(row,W*.23,W*.77,30,11 if r<.37 else 9)
        active_part=3 if r<.34 else 4
        part(row,0,W*.24,29,7)
        active_part=5 if r<.34 else 6
        part(row,W*.76,W-1,29,7)
    else:
        if r<.62:
            active_part=4
            part(row,0,W*.18,30,5)
            active_part=6
            part(row,W*.82,W-1,30,5)
        # Low toe box tapering back to the ankle, rather than a tall foot prism.
        foot_fraction=np.clip((H-1-row)/14,0,1)
        depth=7 if r<.92 else 7+5*(1-foot_fraction)**.65
        cy=30 if r<.92 else 30+4*(1-foot_fraction)
        active_part=7 if r<.70 else 8
        part(row,W*.19,W*.46,cy,depth)
        active_part=9 if r<.70 else 10
        part(row,W*.54,W*.81,cy,depth)
    # Backpack is a separate shallow rear box, with the wrench from the back view.
    if .19<r<.40:
        active_part=12
        part(row,W*.31,W*.69,15,4,back_aligned,True)
# Compress the source's dark sole band into two slices. Preserve total ankle
# height by using the upper boot material above the sole.
original=vol[:15].copy(); original_labels=labels3d[:15].copy()
for z in range(15):
    source_z=round(z*3.5) if z<=2 else round(7+(z-2)*7/12)
    vol[z]=original[source_z]; labels3d[z]=original_labels[source_z]
# Lengthen the toe toward +Y independently of sole height. Keep the heel and
# ankle fixed; the extension fades out toward the top of the foot.
for z in range(15):
    stretch=1+.6*(1-z/14)**1.3
    source_y=np.arange(L,dtype=float)
    source_y=np.where(source_y>30,30+(source_y-30)/stretch,source_y)
    source_y=np.rint(source_y).astype(int)
    vol[z]=vol[z,source_y].copy()
    labels3d[z]=labels3d[z,source_y].copy()
# Remove isolated voxel steps by a local 3D majority pass; keep source colours.
occ=vol[...,3]>0
for _ in range(2):
    pad=np.pad(occ,1)
    neighbours=sum(pad[1+dz:H+1+dz,1+dy:L+1+dy,1+dx:W+1+dx].astype(np.uint8)
                   for dz,dy,dx in ((0,0,0),(1,0,0),(-1,0,0),(0,1,0),(0,-1,0),(0,0,1),(0,0,-1)))
    occ=occ&(neighbours>=4)
vol[...,3]=occ.astype(np.uint8)*255
# Export interoperable ground-first strips and reproducible metadata.
Image.fromarray(np.concatenate(list(vol),axis=1)).save(ROOT/'knight_slices.png')
views=[top,side,front,back]
for name,a in zip(['top_inferred','side','front','back'],views): Image.fromarray(a).save(ROOT/(name+'.png'))
ss.build_preview(vol,views,ROOT/'check.png')
ss.build_html_viewer(vol,views,ROOT/'static.html','Brass Knight — Sprite Stack')
# A near-level camera suits the tall character and avoids exposing every layer.
viewer=ROOT/'static.html'
html=viewer.read_text().replace('squash: 0.75','squash: 0.28').replace('scale: 6','scale: 3')
html=html.replace('min="0.45" max="1"','min="0.15" max="1"').replace('value="0.75"','value="0.28"').replace('>0.75</output>','>0.28</output>').replace('value="6"','value="3"')
viewer.write_text(html)
np.save(ROOT/'volume.npy',vol)
labels3d[vol[...,3]==0]=0
feet=labels3d[:15]
feet[feet==8]=13
feet[feet==10]=14
np.save(ROOT/'parts.npy',labels3d)
# Use the same low camera for an inspectable three-quarter still.
im=ss.render_stack_image(vol,35,squash=.28,spacing=1)
bg=Image.new('RGBA',im.size,(23,27,33,255)); bg.alpha_composite(im)
bg.resize((im.width*4,im.height*4),Image.Resampling.NEAREST).save(ROOT/'three-quarter.png')
# Inspect the skirt/backpack depth relationship and both rear arm silhouettes.
detail=Image.new('RGB',(4*348,2*720),(23,27,33)); labels=ImageDraw.Draw(detail)
for i,angle in enumerate((0,35,90,145,180,215,270,325)):
    im=ss.render_stack_image(vol,angle,squash=.28,spacing=1)
    im=im.resize((348,663),Image.Resampling.NEAREST)
    detail.paste(im,(i%4*348,i//4*720+30),im)
    labels.text((i%4*348+12,i//4*720+10),f'{angle} degrees',fill='white')
detail.save(ROOT/'detail-check.png')
frames=[]
for angle in range(0,360,5):
    im=ss.render_stack_image(vol,angle,squash=.28,spacing=1)
    bg=Image.new('RGBA',im.size,(23,27,33,255));bg.alpha_composite(im)
    frames.append(bg.convert('RGB').resize((im.width*3,im.height*3),Image.Resampling.NEAREST))
frames[0].save(ROOT/'turntable.gif',save_all=True,append_images=frames[1:],duration=65,loop=0)
(ROOT/'stack.json').write_text(json.dumps({'slices':H,'sliceWidth':W,'sliceHeight':L,'sheet':'knight_slices.png','source':'reference.png','inferred':['rounded anatomical cross-sections','hidden depth'],'method':'rounded anatomical stacks with blended view projection','camera':{'squash':.28,'spacing':1}},indent=2))
print('Built',vol.shape, 'voxels:',int((vol[...,3]>0).sum()))
