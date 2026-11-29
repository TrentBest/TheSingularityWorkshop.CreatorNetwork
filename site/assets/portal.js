(() => {
  const nodes = {
    work: {
      index: "01 / 04",
      title: "The work is an Experience.",
      copy: "Not a post template. An Experience can be a world, a museum, a board game, a die, a tool, an editor, a simulation—or something we have not named yet.",
      foot: "AUTHORED IN THE WORKSHOP · PUBLISHED THROUGH A PORTABLE CONTRACT"
    },
    discovery: {
      index: "02 / 04",
      title: "Discovery is a path, not a gate.",
      copy: "People should be able to find work through direct links, search, collections, and independent indexes. Paid placement must be visible; ranking must not become a hidden permission system.",
      foot: "MULTIPLE INDEXES · EXPLAINABLE ORDERING · DIRECT ACCESS"
    },
    delivery: {
      index: "03 / 04",
      title: "The route can change.",
      copy: "A creator may serve an Experience directly, use a specialist provider, or syndicate to existing platforms. The audience can arrive through different clients without surrendering the origin.",
      foot: "REPLACEABLE PROVIDERS · PORTABLE REFERENCES · EXPLICIT TERMS"
    },
    origin: {
      index: "04 / 04",
      title: "The origin belongs to the creator.",
      copy: "A dedicated server and creator-owned domain are one possible path. A chosen independent host is another. Either way, operational duties and real service limits must be visible.",
      foot: "SELF-HOST OR CHOOSE A PROVIDER · NO PLUG-AND-PLAY CLAIM"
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
})();