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
  document.documentElement.classList.add("portal-ready");
  const reduceMotion = window.matchMedia && window.matchMedia("(prefers-reduced-motion: reduce)").matches;
  if (!reduceMotion) {
    document.body.classList.add("intro-running");
    window.setTimeout(() => {
      document.body.classList.remove("intro-running");
      document.body.classList.add("intro-complete");
    }, 9000);
  }
})();