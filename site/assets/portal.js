(() => {
  const nodes = {
    work: {
      index: "01 / 04",
      title: "Your content has an origin.",
      copy: "Keep the canonical copy of your work on a server and domain you control. Publish finalized Experiences there instead of making a third-party platform the only place your audience can reach them.",
      foot: "YOUR CONTENT · YOUR CANONICAL ORIGIN · PORTABLE EXPERIENCES"
    },
    discovery: {
      index: "02 / 04",
      title: "Set the rules for being found.",
      copy: "Choose how your work is described, indexed, grouped, and promoted. A network can offer transparent search and independent indexes without pretending one opaque recommendation system should decide who gets seen.",
      foot: "OPEN DISCOVERY · EXPLAINABLE ORDER · LABELED PROMOTION"
    },
    delivery: {
      index: "03 / 04",
      title: "Distribution becomes your choice.",
      copy: "Serve the work directly, use an independent host, or syndicate previews and copies to YouTube and other platforms. Those channels can bring people in without owning the only path back to your content.",
      foot: "DIRECT DELIVERY · OPTIONAL SYNDICATION · PORTABLE ROUTES"
    },
    origin: {
      index: "04 / 04",
      title: "Your server. Your operating choice.",
      copy: "Run the content server yourself or choose a provider whose terms you understand. Your domain and publication origin remain portable; uptime, security, backups, bandwidth, and support still need an owner.",
      foot: "YOUR INFRASTRUCTURE · CLEAR RESPONSIBILITY · PORTABILITY"
    }
  };
  const buttons = [...document.querySelectorAll(".orbit-node")];
  const index = document.getElementById("inspector-index");
  const title = document.getElementById("inspector-title");
  const copy = document.getElementById("inspector-copy");
  const foot = document.getElementById("inspector-foot");
  function selectNode(key) {
    const data = nodes[key];
    if (!data) return;
    buttons.forEach(button => {
      const active = button.dataset.node === key;
      button.classList.toggle("is-selected", active);
      button.setAttribute("aria-pressed", String(active));
    });
    index.textContent = data.index;
    title.textContent = data.title;
    copy.textContent = data.copy;
    foot.textContent = data.foot;
  }
  buttons.forEach(button => button.addEventListener("click", () => selectNode(button.dataset.node)));

  const resourceExamples = {
    experience: {
      label: "EXPERIENCE ARTIFACT",
      id: "42",
      kind: "experience-artifact",
      version: "1.2.0",
      digest: "SHA-256 · exact digest",
      origin: "MicroBundleRepository",
      action: "Resolve the exact ExperienceArtifactAddress, retrieve the immutable artifact, verify its digest, then hand composition to the host."
    },
    microbundle: {
      label: "MICROBUNDLE ARTIFACT",
      id: "108",
      kind: "microbundle-artifact",
      version: "0.4.0",
      digest: "SHA-256 · exact digest",
      origin: "MicroBundleRepository",
      action: "Resolve the exact bundle identity, version, and digest. Reuse the verified persistent cache; FSM_COS owns dependency closure and composition."
    },
    media: {
      label: "FINALIZED MEDIA / RESOURCE",
      id: "content:scene-01",
      kind: "media",
      version: "provider asset revision",
      digest: "SHA-256 · finalized descriptor",
      origin: "Creator-selected provider",
      action: "Bind the publication reference to the provider's finalized descriptor by ID, media type, byte length, and digest before the manifest is committed."
    },
    shop: {
      label: "ECONOMY CREATOR SHOP",
      id: "4d92a1c8-0f67-4b31-9e52-7c6a0d2f8135",
      kind: "creator-shop-catalog",
      version: "Catalog schema v1 · no snapshot revision",
      digest: "Not pinned · discovery pointer only",
      origin: "Creator-selected shop origin · untrusted hint",
      action: "Resolve the canonical Economy shop GUID at the creator-selected origin under host policy. Economy owns the catalog, products, variants, and offers. This pointer does not copy catalog data or authorize checkout, stock mutation, payment, or fulfillment."
    }
  };
  const resourceButtons = [...document.querySelectorAll("[data-resource]")];
  const resourceFields = {
    label: document.getElementById("resource-identity-label"),
    id: document.getElementById("resource-identity-id"),
    kind: document.getElementById("resource-kind-value"),
    version: document.getElementById("resource-version-value"),
    digest: document.getElementById("resource-digest-value"),
    origin: document.getElementById("resource-origin-value"),
    action: document.getElementById("resource-action-value")
  };
  function selectResource(key) {
    const data = resourceExamples[key];
    if (!data) return;
    resourceButtons.forEach(button => {
      const active = button.dataset.resource === key;
      button.classList.toggle("is-active", active);
      button.setAttribute("aria-pressed", String(active));
    });
    resourceFields.label.textContent = data.label;
    resourceFields.id.textContent = data.id;
    resourceFields.kind.textContent = data.kind;
    resourceFields.version.textContent = data.version;
    resourceFields.digest.textContent = data.digest;
    resourceFields.origin.textContent = data.origin;
    resourceFields.action.textContent = data.action;
  }
  resourceButtons.forEach(button => button.addEventListener("click", () => selectResource(button.dataset.resource)));

  const sampleItems = [
    {id:"a",domain:"workshop",name:"Workshop Dispatch",title:"Why your creative home should have an origin",description:"A practical look at canonical sources, portable publication references, and keeping a direct route to your work.",time:1764453600,icon:"⌂",reason:"You selected this domain"},
    {id:"b",domain:"fieldnotes",name:"Field Notes",title:"The hidden cost of opaque discovery",description:"An essay about feeds that explain their sources and let readers choose the rules.",time:1764446400,icon:"⌕",reason:"You selected this domain"},
    {id:"c",domain:"playground",name:"Open Playground",title:"A tiny physics experiment you can change",description:"A playable experiment with adjustable inputs and visible outcomes.",time:1764439200,icon:"∿",reason:"You selected this domain"},
    {id:"d",domain:"workshop",name:"Workshop Dispatch",title:"A portable link is more than a URL",description:"How a stable reference can resolve to an exact publication revision at its canonical origin.",time:1764432000,icon:"↗",reason:"You selected this domain"},
    {id:"e",domain:"studio",name:"Studio Window",title:"Making the first cut: process notes",description:"A creator shares the decisions behind a work in progress.",time:1764424800,icon:"✳",reason:"You selected this domain"}
  ];
  const stream=document.getElementById("feed-stream");
  const count=document.getElementById("feed-count");
  const mode=document.getElementById("stream-mode");
  const rule=document.getElementById("feed-rule-note");
  const domainInputs=[...document.querySelectorAll("[data-domain]")];
  const orderButtons=[...document.querySelectorAll("[data-order]")];
  let order="time";
  function renderFeed(){
    const selected=domainInputs.filter(x=>x.checked).map(x=>x.dataset.domain);
    let items=sampleItems.filter(x=>selected.includes(x.domain));
    if(order==="time") items.sort((a,b)=>b.time-a.time);
    if(order==="domain") items.sort((a,b)=>a.name.localeCompare(b.name)||b.time-a.time);
    if(order==="shuffle") items=[...items].sort((a,b)=>((a.id.charCodeAt(0)*17)%11)-((b.id.charCodeAt(0)*17)%11));
    count.textContent=selected.length+" domains · "+items.length+" items";
    mode.textContent="ORDER: "+({time:"CHRONOLOGICAL",domain:"BY DOMAIN",shuffle:"MIXED DEMO"}[order]);
    rule.textContent=({time:"Newest first. No hidden relevance score.",domain:"Grouped by the domain you chose. Source is always visible.",shuffle:"A repeatable mixed order for this demo—not a personalized ranking."}[order]);
    stream.innerHTML=items.length?items.map(x=>'<article class="feed-item"><div class="feed-item-icon" aria-hidden="true">'+x.icon+'</div><div class="feed-item-copy"><span class="feed-item-meta">'+x.name.toUpperCase()+' · SAMPLE PUBLICATION</span><h3>'+x.title+'</h3><p>'+x.description+'</p></div><div class="feed-why"><b>WHY IT APPEARS</b>'+x.reason+'</div></article>').join(''):'<div class="feed-empty">Your stream is empty. Select a domain to let its publications into this view.</div>';
  }
  domainInputs.forEach(x=>x.addEventListener("change",renderFeed));
  orderButtons.forEach(x=>x.addEventListener("click",()=>{order=x.dataset.order;orderButtons.forEach(b=>{const active=b===x;b.classList.toggle("is-active",active);b.setAttribute("aria-pressed",String(active));});renderFeed();}));
  document.getElementById("reset-feed")?.addEventListener("click",()=>{domainInputs.forEach(x=>x.checked=x.dataset.domain!=="studio");order="time";orderButtons.forEach(b=>{const active=b.dataset.order===order;b.classList.toggle("is-active",active);b.setAttribute("aria-pressed",String(active));});renderFeed();});
  renderFeed();
  document.querySelectorAll(".encounter").forEach((tile,i)=>{tile.setAttribute("tabindex","0");tile.setAttribute("role","button");tile.setAttribute("aria-label","Explore "+tile.querySelector("b").textContent);const activate=()=>{const target=document.getElementById("feed-lab");target?.scrollIntoView({behavior:reduceMotion?"auto":"smooth"});const first=domainInputs.find(x=>x.dataset.domain===["fieldnotes","workshop","playground","playground","studio"][i]);if(first){domainInputs.forEach(x=>x.checked=x===first);renderFeed();}};tile.addEventListener("click",activate);tile.addEventListener("keydown",e=>{if(e.key==="Enter"||e.key===" "){e.preventDefault();activate();}});});
  const sceneLinks=[...document.querySelectorAll(".scene-dock a[href^='#']")];
  const sceneTargets=sceneLinks.map(link=>({link,target:document.querySelector(link.getAttribute("href"))})).filter(x=>x.target);
  if ("IntersectionObserver" in window && sceneTargets.length) {
    const sceneObserver=new IntersectionObserver(entries=>{
      entries.forEach(entry=>{
        if(!entry.isIntersecting)return;
        sceneTargets.forEach(({link,target})=>{
          if(target===entry.target){link.setAttribute("aria-current","location");}
          else{link.removeAttribute("aria-current");}
        });
      });
    },{rootMargin:"-24% 0px -62% 0px",threshold:0});
    sceneTargets.forEach(({target})=>sceneObserver.observe(target));
  }
  document.documentElement.classList.add("portal-ready");
  const reduceMotion = window.matchMedia && window.matchMedia("(prefers-reduced-motion: reduce)").matches;
  const skipIntro = document.getElementById("skip-intro");
  const replayIntro = document.getElementById("replay-intro");
  let introTimer = null;
  function finishIntro() {
    if (introTimer !== null) window.clearTimeout(introTimer);
    introTimer = null;
    document.body.classList.remove("intro-running");
    document.body.classList.add("intro-complete");
  }
  function startIntro() {
    if (reduceMotion) return;
    if (introTimer !== null) window.clearTimeout(introTimer);
    document.body.classList.remove("intro-running", "intro-complete");
    void document.body.offsetWidth;
    document.body.classList.add("intro-running");
    introTimer = window.setTimeout(finishIntro, 7600);
  }
  skipIntro?.addEventListener("click", finishIntro);
  replayIntro?.addEventListener("click", startIntro);
  if (!reduceMotion) startIntro();
})();