// Mirrors ShadeVerseGame rope-constraint pendulum.
let p={x:0,y:16,z:0},v={x:0,y:0,z:14};
for(let c=0;c<10;c++){let a={x:p.x*0.4,y:32,z:p.z+20};
 let rope=Math.hypot(a.x-p.x,a.y-p.y,a.z-p.z);
 for(let i=0;i<70;i++){const dt=1/60;v.y-=9.8*dt;v.z+=3*dt;p.x+=v.x*dt;p.y+=v.y*dt;p.z+=v.z*dt;
  let d={x:p.x-a.x,y:p.y-a.y,z:p.z-a.z};const L=Math.hypot(d.x,d.y,d.z);
  if(L>rope){d={x:d.x/L,y:d.y/L,z:d.z/L};p={x:a.x+d.x*rope,y:a.y+d.y*rope,z:a.z+d.z*rope};
   const r=v.x*d.x+v.y*d.y+v.z*d.z; if(r>0){v.x-=d.x*r;v.y-=d.y*r;v.z-=d.z*r;}}
  if(p.y<2)v.y=Math.abs(v.y)*0.6+4;}
 v.x*=1.05;v.y*=1.05;v.z*=1.05;
 for(let i=0;i<25;i++){const dt=1/60;v.y-=9.8*dt;p.x+=v.x*dt;p.y+=v.y*dt;p.z+=v.z*dt;}}
console.log('after 10 swings',p);
if(!(p.z>200 && Number.isFinite(p.x+p.y+p.z))) throw new Error('fail');
console.log('PASS pendulum travels forward, finite');
