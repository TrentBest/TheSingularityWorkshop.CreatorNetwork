(() => {
const $ = id => document.getElementById(id);
const defaults = {
 name:"The Creative Lab",
 tagline:"Making things, exploring ideas, sharing the journey.",
 accent:"#69e5df",
 items:[
  {id:"sample-1",title:"Building in public: the first prototype",kind:"video",url:"",description:"A behind-the-scenes look at what I'm making and why.",sample:true},
  {id:"sample-2",title:"Notes from the workbench",kind:"writing",url:"",description:"Ideas, experiments, and lessons worth sharing.",sample:true},
  {id:"sample-3",title:"A world you can step inside",kind:"experience",url:"",description:"An interactive project that goes beyond a traditional post.",sample:true}
 ]
};
let state = load();
let activeChannel = "featured";
let activeView = "home";
let followed = false;
function load(){try{const saved=JSON.parse(localStorage.getItem("creatornetwork.studio.v1"));return saved&&saved.name&&Array.isArray(saved.items)?saved:structuredClone(defaults)}catch{return structuredClone(defaults)}}
function initials(name){return name.trim().split(/\s+/).slice(0,2).map(x=>x[0]||"").join("").toUpperCase()||"CN"}
function safeUrl(value){try{const u=new URL(value);return ["https:","http:"].includes(u.protocol)?u.href:""}catch{return ""}}
function youtubeEmbed(value){const u=safeUrl(value);if(!u)return "";try{const x=new URL(u);let id=x.hostname.includes("youtu.be")?x.pathname.slice(1):x.searchParams.get("v");if(x.pathname.includes("/embed/"))id=x.pathname.split("/embed/")[1];return id&&/^[\w-]{6,20}$/.test(id)?"https://www.youtube-nocookie.com/embed/"+id:""}catch{return ""}}
function render(){
 document.documentElement.style.setProperty("--accent",state.accent||defaults.accent);
 $("cover-name").textContent=state.name;$("profile-name").textContent=state.name;$("profile-tagline").textContent=state.tagline;$("cover-tagline").textContent=state.tagline;$("avatar").textContent=initials(state.name);
 $("creator-name").value=state.name;$("creator-tagline").value=state.tagline;$("accent-color").value=state.accent||defaults.accent;
 $("item-count").textContent=String(state.items.length).padStart(2,"0")+" ITEMS";
 const filtered=state.items.filter(item=>activeChannel==="featured"||activeChannel==="videos"&&item.kind==="video"||activeChannel==="writing"&&item.kind==="writing"||activeChannel==="experiences"&&item.kind==="experience");
 $("feed-heading").textContent=activeChannel==="featured"?"A home for everything you make.":({videos:"Videos & streams",writing:"Writing & ideas",experiences:"Experiences to step inside"})[activeChannel];
 $("content-grid").innerHTML="";
 $("empty-state").hidden=filtered.length>0;
 for(const item of filtered){
  const card=document.createElement("article");card.className="content-card";
  const art=document.createElement("div");art.className="content-art "+item.kind;
  const embed=youtubeEmbed(item.url||"");
  const directMedia=/\\.(mp4|webm|ogg)(?:[?#].*)?$/i.test(item.url||"");
  art.textContent=item.kind==="video"?"▶":item.kind==="writing"?"✎":item.kind==="experience"?"✧":"◇";
  if(embed){const frame=document.createElement("iframe");frame.src=embed;frame.title=item.title+" video";frame.loading="lazy";frame.allow="accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture; web-share";frame.allowFullscreen=true;frame.referrerPolicy="strict-origin-when-cross-origin";art.textContent="";art.append(frame)}
  else if(directMedia){const video=document.createElement("video");video.src=safeUrl(item.url);video.controls=true;video.preload="metadata";video.setAttribute("aria-label",item.title);art.textContent="";art.append(video)}
  const info=document.createElement("div");info.className="content-info";
  const kind=document.createElement("div");kind.className="content-kind";kind.textContent=({video:"VIDEO / STREAM",writing:"WRITING / ARTICLE",experience:"INTERACTIVE EXPERIENCE",art:"CREATIVE WORK"})[item.kind]||"CREATIVE WORK";
  const title=document.createElement("h4");title.textContent=item.title;
  const desc=document.createElement("p");desc.textContent=item.description||"Published from this creator space.";
  info.append(kind,title,desc);
  if(item.url&&safeUrl(item.url)){const link=document.createElement("a");link.href=safeUrl(item.url);link.target="_blank";link.rel="noopener noreferrer";link.textContent="Open original ↗";info.append(link)}
  else if(embed){const link=document.createElement("a");link.href=embed;link.target="_blank";link.rel="noopener noreferrer";link.textContent="Watch video ↗";info.append(link)}
  card.append(art,info);$("content-grid").append(card);
 }
 document.querySelectorAll(".channel-tab").forEach(b=>b.classList.toggle("active",b.dataset.channel===activeChannel));
 document.querySelectorAll(".rail-link").forEach(b=>b.classList.toggle("active",b.dataset.view===activeView));
}
function notify(message){$("status-message").textContent=message;$("toast").textContent=message;$("toast").classList.add("show");setTimeout(()=>$("toast").classList.remove("show"),2200)}
function save(){try{localStorage.setItem("creatornetwork.studio.v1",JSON.stringify(state));$("saved-indicator").textContent="● SAVED IN THIS BROWSER";notify("Your creator space is saved in this browser.");}catch{$("saved-indicator").textContent="● EXPORT RECOMMENDED";notify("Browser storage is unavailable. Export your space to keep a copy.");}}
function exportSpace(){const payload={schema:"creator-network.creator-space-demo/1",exportedAt:new Date().toISOString(),prototype:true,notice:"Demo snapshot only. This file is not a live publication or an authenticated CreatorNetwork account.",creator:{name:state.name,tagline:state.tagline,accent:state.accent},items:state.items};const blob=new Blob([JSON.stringify(payload,null,2)],{type:"application/json"});const url=URL.createObjectURL(blob);const a=document.createElement("a");a.href=url;a.download="my-creator-space.json";a.click();URL.revokeObjectURL(url);notify("Portable JSON snapshot exported.");}
$("creator-name").addEventListener("input",e=>{state.name=e.target.value||"Your creator space";renderPreviewOnly()});
$("creator-tagline").addEventListener("input",e=>{state.tagline=e.target.value;renderPreviewOnly()});
$("accent-color").addEventListener("input",e=>{state.accent=e.target.value;renderPreviewOnly()});
function renderPreviewOnly(){$("cover-name").textContent=state.name;$("profile-name").textContent=state.name;$("profile-tagline").textContent=state.tagline;$("cover-tagline").textContent=state.tagline;$("avatar").textContent=initials(state.name);document.documentElement.style.setProperty("--accent",state.accent)}
$("add-item").addEventListener("click",()=>{const title=$("item-title").value.trim();if(!title){$("item-title").focus();notify("Give your work a title first.");return}const url=$("item-url").value.trim();if(url&&!safeUrl(url)){notify("Use a complete http or https link.");return}state.items.unshift({id:crypto.randomUUID?crypto.randomUUID():String(Date.now()),title,kind:$("item-kind").value,url,description:$("item-description").value.trim(),sample:false});$("item-title").value="";$("item-url").value="";$("item-description").value="";activeChannel="featured";activeView="home";render();notify("Added to your creator space preview.");});
$("save-space").addEventListener("click",save);
$("export-space").addEventListener("click",exportSpace);
$("export-top").addEventListener("click",exportSpace);
$("follow-demo").addEventListener("click",()=>{followed=!followed;$("follow-demo").textContent=followed?"✓ Following preview":"＋ Follow preview";notify(followed?"Preview follow saved only in this session.":"Preview follow removed.");});
document.querySelectorAll(".channel-tab").forEach(b=>b.addEventListener("click",()=>{activeChannel=b.dataset.channel;render()}));
document.querySelectorAll(".rail-link").forEach(b=>b.addEventListener("click",()=>{activeView=b.dataset.view;render();if(activeView==="identity")$("creator-name").focus();else if(activeView==="library")$("item-title").focus();else $("stage-title").textContent="Your corner of the internet.";}));
render();
})();