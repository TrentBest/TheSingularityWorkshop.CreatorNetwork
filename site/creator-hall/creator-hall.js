import { createVisualizerBrowserRuntime } from "./vendor/visualize/browser-runtime.mjs";

const canvas = document.getElementById("world");
const shell = document.querySelector(".hall-shell");
const stateLabel = document.getElementById("runtime-state");
const notice = document.getElementById("notice");
const fallback = document.getElementById("fallback");
const arrival = document.getElementById("arrival-card");
const focusTitle = document.getElementById("focus-title");
const focusCopy = document.getElementById("focus-copy");
const focusNumber = document.getElementById("focus-number");
const sceneId = document.getElementById("scene-id");
const entityCount = document.getElementById("entity-count");
const frameCount = document.getElementById("frame-count");
const submitMs = document.getElementById("submit-ms");
const cameraPosition = document.getElementById("camera-position");
const sceneRevision = document.getElementById("scene-revision");
const studios = {
  art: { number:"01 / 05", title:"Visual Arts & Design", copy:"A studio for painting, illustration, graphic design, visual composition, and image-making. Bring a sketch, a reference, or an unfinished idea.", position:[-15.5,1.7,-7], yaw:Math.PI/2 },
  music: { number:"02 / 05", title:"Music & Performance", copy:"Make sound, write music, rehearse, sing, perform, capture motion, and build a stage around the work.", position:[-15.5,1.7,-17], yaw:Math.PI/2 },
  film: { number:"03 / 05", title:"Film & Storytelling", copy:"Plan a story, capture moving images, arrange shots, edit a sequence, add sound, and prepare a creator-reviewed publication.", position:[15.5,1.7,-7], yaw:-Math.PI/2 },
  craft: { number:"04 / 05", title:"Crafts, Trades & Making", copy:"A place for hands-on craft, engineering, model railways, workshop skills, design-for-making, and practical experimentation.", position:[15.5,1.7,-17], yaw:-Math.PI/2 },
  games: { number:"05 / 05", title:"Games & Experiences", copy:"Build interactive worlds, simulations, games, and digital experiences that people can enter, explore, and share.", position:[0,1.7,-30], yaw:0 }
};
const keys = new Set();
const touch = new Set();
let runtime;
let baseSubmission;
let position = [0,1.7,22];
let yaw = 0;
let pitch = -0.02;
let observerRevision = 1;
let dirty = true;
let busy = false;
let entered = false;
let lastFrameAt = 0;
let successfulFrames = 0;
let lookPointer = null;
let lastTouch = null;

const clamp = (value,min,max) => Math.max(min,Math.min(max,value));
const dot = (a,b) => a[0]*b[0]+a[1]*b[1]+a[2]*b[2];
function viewMatrix() {
  const forward = [Math.sin(yaw)*Math.cos(pitch), Math.sin(pitch), -Math.cos(yaw)*Math.cos(pitch)];
  const right = [Math.cos(yaw), 0, Math.sin(yaw)];
  const back = [-forward[0],-forward[1],-forward[2]];
  const up = [
    back[1]*right[2]-back[2]*right[1],
    back[2]*right[0]-back[0]*right[2],
    back[0]*right[1]-back[1]*right[0]
  ];
  return [
    right[0],up[0],back[0],0,
    right[1],up[1],back[1],0,
    right[2],up[2],back[2],0,
    -dot(right,position),-dot(up,position),-dot(back,position),1
  ];
}
function projectionMatrix() {
  const bounds = canvas.getBoundingClientRect();
  const aspect = Math.max(.5, (bounds.width || 16)/(bounds.height || 9));
  const f = 1/Math.tan(Math.PI/6);
  const near=.1, far=180;
  return [
    f/aspect,0,0,0,
    0,f,0,0,
    0,0,far/(near-far),-1,
    0,0,near*far/(near-far),0
  ];
}
function inWorld(p) {
  const [x,,z]=p, ax=Math.abs(x);
  if (z>=.5 && z<=40 && ax<=22) return true;
  if (z>=-.5 && z<=.5) return ax<=1.75;
  if (z>=-24.5 && z<=-.5 && ax<=12.4 && (z < -1.1 || ax<=1.75)) return true;
  const sideDoor = (z>=-8.8&&z<=-5.2)||(z>=-18.8&&z<=-15.2);
  const sideWing = (z>=-11.5&&z<=-2.5)||(z>=-21.5&&z<=-12.5);
  if (sideDoor && ax>12.4 && ax<=13.5) return true;
  if (sideWing && ax>13.5 && ax<=25) return true;
  if (z< -24.5 && z>=-26 && ax<=2.7) return true;
  if (z< -26 && z>=-36.5 && ax<=8) return true;
  return false;
}
function move(dt) {
  let forward=0, side=0;
  if (keys.has("w")||keys.has("arrowup")||touch.has("forward")) forward++;
  if (keys.has("s")||keys.has("arrowdown")||touch.has("back")) forward--;
  if (keys.has("d")||keys.has("arrowright")||touch.has("right")) side++;
  if (keys.has("a")||keys.has("arrowleft")||touch.has("left")) side--;
  if (!forward&&!side) return false;
  const length=Math.hypot(forward,side)||1;
  forward/=length; side/=length;
  const speed=(keys.has("shift")?8:4.2)*dt;
  const fx=Math.sin(yaw), fz=-Math.cos(yaw);
  const rx=Math.cos(yaw), rz=Math.sin(yaw);
  const dx=(fx*forward+rx*side)*speed;
  const dz=(fz*forward+rz*side)*speed;
  const next=[clamp(position[0]+dx,-25,25),1.7,clamp(position[2]+dz,-36,40)];
  if (inWorld(next)) { position=next; return true; }
  const xOnly=[next[0],1.7,position[2]];
  if (inWorld(xOnly)) { position=xOnly; return true; }
  const zOnly=[position[0],1.7,next[2]];
  if (inWorld(zOnly)) { position=zOnly; return true; }
  return false;
}
function setStudio(key) {
  const studio=studios[key];
  if (!studio) return;
  position=[...studio.position];
  yaw=studio.yaw;
  pitch=0;
  focusNumber.textContent=studio.number;
  focusTitle.textContent=studio.title;
  focusCopy.textContent=studio.copy;
  document.querySelectorAll(".studio-choice").forEach(button=>button.classList.toggle("active",button.dataset.studio===key));
  dirty=true;
  notice.textContent="Moved to "+studio.title+". Explore the room; the studio entry is an authored scene fixture.";
}
function nearbyStudio() {
  let best=null, distance=Infinity;
  for (const [key,studio] of Object.entries(studios)) {
    const d=Math.hypot(position[0]-studio.position[0],position[2]-studio.position[2]);
    if (d<distance) { distance=d; best=key; }
  }
  if (distance<5) setStudio(best);
  else notice.textContent="Move close to a studio threshold, or choose a destination from the directory.";
}
function showError(error) {
  stateLabel.textContent="WEBGPU UNAVAILABLE";
  fallback.hidden=false;
  notice.textContent=error?.message||"WebGPU initialization failed.";
}
async function renderObserver() {
  if (!runtime || !baseSubmission || busy || !dirty) return;
  busy=true;
  dirty=false;
  observerRevision++;
  const view=viewMatrix();
  const projection=projectionMatrix();
  const observer={observerId:"creator-hall-visitor",observerRevision};
  try {
    runtime.setObserverSample({...observer,observerPosition:[...position],viewMatrix:view,projectionMatrix:projection});
    const envelope={...baseSubmission,observer,view:{observerPosition:[...position],viewMatrix:view,projectionMatrix:projection}};
    const submitStartedAt=performance.now();
    await runtime.submit(envelope);
    const elapsed=Math.max(0,performance.now()-submitStartedAt);
    successfulFrames++;
    frameCount.textContent=String(successfulFrames);
    submitMs.textContent=elapsed.toFixed(1)+" ms";
    cameraPosition.textContent=position.map(value=>value.toFixed(1)).join(", ");
    notice.textContent="Browser frame submitted · fixed authored scene selection · Renderer observer refresh not connected.";
  } catch(error) {
    notice.textContent="Frame submission failed: "+error.message;
  } finally {
    busy=false;
    lastFrameAt=performance.now();
    if (dirty) requestAnimationFrame(renderObserver);
  }
}
function markDirty(){dirty=true;}
function enterHall(){
  entered=true;
  shell.classList.add("entered");
  arrival.classList.add("dismissed");
  if (position[2]>1) position=[0,1.7,1.1];
  markDirty();
  canvas.focus?.();
}
document.getElementById("begin").addEventListener("click",enterHall);
document.querySelectorAll(".studio-choice").forEach(button=>button.addEventListener("click",()=>{
  enterHall();
  setStudio(button.dataset.studio);
}));
window.addEventListener("keydown",event=>{
  const key=event.key.toLowerCase();
  if (["w","a","s","d","arrowup","arrowdown","arrowleft","arrowright","shift"].includes(key)) { keys.add(key); event.preventDefault(); }
  if (["1","2","3","4","5"].includes(key)) { enterHall(); setStudio(Object.keys(studios)[Number(key)-1]); }
  if (key==="e") nearbyStudio();
  if (key==="escape" && document.pointerLockElement) document.exitPointerLock();
});
window.addEventListener("keyup",event=>keys.delete(event.key.toLowerCase()));
canvas.addEventListener("click",()=>{
  enterHall();
  if (canvas.requestPointerLock && matchMedia("(pointer:fine)").matches) canvas.requestPointerLock();
});
document.addEventListener("pointerlockchange",()=>{
  notice.textContent=document.pointerLockElement===canvas?"Pointer locked · WASD move · mouse look · E enter nearest studio":"Click the scene to capture mouse look.";
});
document.addEventListener("mousemove",event=>{
  if (document.pointerLockElement!==canvas) return;
  yaw+=event.movementX*.0022;
  pitch=clamp(pitch-event.movementY*.0018,-1.15,1.15);
  markDirty();
});
document.querySelectorAll("[data-move]").forEach(button=>{
  const key=button.dataset.move;
  button.addEventListener("pointerdown",event=>{event.preventDefault();touch.add(key);button.setPointerCapture(event.pointerId);});
  const release=()=>touch.delete(key);
  button.addEventListener("pointerup",release);
  button.addEventListener("pointercancel",release);
  button.addEventListener("lostpointercapture",release);
});
document.getElementById("mobile-look").addEventListener("pointerdown",event=>{
  lookPointer=event.pointerId;lastTouch=[event.clientX,event.clientY];event.currentTarget.setPointerCapture(event.pointerId);
});
document.getElementById("mobile-look").addEventListener("pointermove",event=>{
  if(event.pointerId!==lookPointer||!lastTouch)return;
  const dx=event.clientX-lastTouch[0],dy=event.clientY-lastTouch[1];
  lastTouch=[event.clientX,event.clientY];yaw+=dx*.008;pitch=clamp(pitch-dy*.006,-1.15,1.15);markDirty();
});
document.getElementById("mobile-look").addEventListener("pointerup",()=>{lookPointer=null;lastTouch=null;});
document.getElementById("mobile-look").addEventListener("pointercancel",()=>{lookPointer=null;lastTouch=null;});
window.addEventListener("resize",()=>{runtime?.resize();markDirty();});

async function boot(){
  try {
    const [sceneResponse,submissionResponse]=await Promise.all([fetch("./scene.json"),fetch("./submission.json")]);
    if(!sceneResponse.ok||!submissionResponse.ok) throw new Error("Creator Hall scene package is missing from this Pages build.");
    const scene=await sceneResponse.json();
    const submissionBytes=await submissionResponse.arrayBuffer();
    baseSubmission=JSON.parse(new TextDecoder().decode(submissionBytes));
    if(scene.schema!=="creatornetwork.creator-hall-scene.v1"||baseSubmission.schema!=="visualize.browser-submission.v1") throw new Error("Creator Hall scene package schema mismatch.");
    const actual=await crypto.subtle.digest("SHA-256",submissionBytes);
    const actualHex=[...new Uint8Array(actual)].map(value=>value.toString(16).padStart(2,"0")).join("");
    if(actualHex!==scene.submissionSha256) throw new Error("Scene submission digest mismatch.");
    sceneId.textContent=scene.sceneId;
    entityCount.textContent=String(scene.entityCount);
    sceneRevision.textContent="SCENE REV "+scene.sceneRevision+" · "+scene.visualizeSourceRevision.slice(0,8);
    runtime=createVisualizerBrowserRuntime({canvas,onStateChange:state=>{
      stateLabel.textContent=state.state.toUpperCase();
      document.querySelector(".live-state").classList.toggle("ready",state.state==="ready");
    }});
    runtime.observeSize();
    await runtime.initialize();
    stateLabel.textContent="VISUALIZE READY";
    document.querySelector(".live-state").classList.add("ready");
    await renderObserver();
    notice.textContent="Scene manifested. Click ENTER THE HALL, then click the world to look around.";
    shell.classList.add("loaded");
  } catch(error) {
    showError(error);
  }
}
let previous=performance.now();
function tick(now){
  const dt=Math.min(.05,(now-previous)/1000);previous=now;
  if(move(dt)) markDirty();
  if(dirty&&!busy&&now-lastFrameAt>24) void renderObserver();
  requestAnimationFrame(tick);
}
requestAnimationFrame(tick);
boot();
