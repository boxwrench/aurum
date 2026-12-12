const fs=require('fs'),vm=require('vm'),path=require('path'),assert=require('assert');
const root=path.resolve(__dirname,'..');
const html=fs.readFileSync(path.join(root,'animated.html'),'utf8');
const script=html.match(/<script>([\s\S]*?)<\/script>/)[1];
const elements=new Map(); let latest;
const context2d={createImageData:(w,h)=>({data:new Uint8ClampedArray(w*h*4)}),putImageData:im=>{latest=im.data.slice()}};
const el=id=>{if(!elements.has(id))elements.set(id,{width:320,height:256,getContext:()=>context2d,setAttribute(){},setPointerCapture(){},textContent:'',value:'',tagName:'DIV'});return elements.get(id)};
const sandbox={Uint8Array,Uint32Array,Uint8ClampedArray,Float32Array,Math,Infinity,console,atob:s=>Buffer.from(s,'base64').toString('binary'),document:{getElementById:el,querySelectorAll:()=>[]},window:{addEventListener(){}},requestAnimationFrame(){}};
vm.createContext(sandbox);vm.runInContext(script,sandbox);const api=sandbox.window.knightAnimation;
for(const [clip,t,angle,name] of [['idle',0,-25,'idle-left'],['idle',.38,-25,'idle-right'],['draw',.65,-25,'reach'],['draw',1.7,-25,'unsheathed'],['draw',2.7,-25,'ready'],['walk',.15,-25,'walk-a'],['walk',.72,-25,'walk-b'],['draw',2.7,155,'ready-rear']]){
 api.setClip(clip);api.setAngle(angle);api.seek(t);fs.writeFileSync('/tmp/knight-'+name+'.rgba',latest);console.log(name,api.state());
}

// Evaluate the exact renderer and pose functions without needing a browser session.
api.setClip('walk');
for(let t=0;t<1.15;t+=.05){
 api.seek(t);
 const values=vm.runInContext('poseAt(time).bones.map(fn=>fn([38,30,94]).slice(0,3))',sandbox);
 assert(values.every(p=>p.every(Number.isFinite)),'finite joint transforms');
 const contacts=vm.runInContext(`[poseAt(time).bones[13]([25,30,0])[2],poseAt(time).bones[14]([51,30,0])[2]]`,sandbox);
 assert(Math.min(...contacts)<.01,'one foot planted during every walk phase');
 assert(Math.min(...contacts)>-.01,'ankle targets stay above the ground');
}
api.setClip('idle');api.seek(.38);const eyeRight=Buffer.from(latest);api.seek(1.12);assert(!eyeRight.equals(Buffer.from(latest)),'scanner moves while idle');
api.setClip('draw');api.seek(2.7);const held=Buffer.from(latest);api.seek(4);assert(!held.equals(Buffer.from(latest)),'visor continues after sword draw');
console.log('PASS: renderer, planted foot targets, finite joints, scanning idle and sword hold');
if(process.argv.includes('--export')){
 const dir='/tmp/knight-animation-frames';fs.mkdirSync(dir,{recursive:true});
 for(const [clip,count,duration] of [['idle',32,1.5],['draw',54,3.2],['walk',24,1.15]]){
  api.setClip(clip);api.setAngle(-25);
  for(let i=0;i<count;i++){api.seek(i*duration/count);fs.writeFileSync(path.join(dir,clip+'-'+String(i).padStart(3,'0')+'.rgba'),latest)}
  console.log('Exported',clip,count,'frames');
 }
}
