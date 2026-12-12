"""Package raw frames from tests/check_animation.cjs --export as GIF previews."""
from pathlib import Path
from PIL import Image,ImageDraw
root=Path(__file__).resolve().parent
for clip,count,duration in [('idle',32,1.5),('draw',54,3.2),('walk',24,1.15)]:
    frames=[]
    for i in range(count):
        raw=Path('/tmp/knight-animation-frames',f'{clip}-{i:03d}.rgba').read_bytes()
        frame=Image.frombytes('RGBA',(320,256),raw)
        frames.append(frame.crop((90,20,245,240)).convert('RGB').resize((465,660),Image.Resampling.NEAREST))
    durations=[round(duration/count*1000)]*count
    if clip=='draw':durations[-1]=1200
    frames[0].save(root/f'{clip}.gif',save_all=True,append_images=frames[1:],duration=durations,loop=0)
names=['idle-left','idle-right','reach','unsheathed','ready','walk-a','walk-b','ready-rear']
contact=Image.new('RGB',(1280,560),(20,25,31));draw=ImageDraw.Draw(contact)
for i,name in enumerate(names):
    im=Image.frombytes('RGBA',(320,256),Path(f'/tmp/knight-{name}.rgba').read_bytes()).convert('RGB')
    contact.paste(im,(i%4*320,i//4*280+24));draw.text((i%4*320+10,i//4*280+8),name,fill='white')
contact.save(root/'animation-check.png')
print('Exported idle.gif, draw.gif, walk.gif and animation-check.png')
