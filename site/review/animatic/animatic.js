const el = id => document.getElementById(id);
const hex = bytes => Array.from(new Uint8Array(bytes), b => b.toString(16).padStart(2, "0")).join("");
const digest = async bytes => hex(await crypto.subtle.digest("SHA-256", bytes));
const text = (id, value) => { el(id).textContent = value ?? "—"; };
let frames = [];
let index = 0;
let timer = null;
let imageUrl = null;

function status(message, good = false) {
  el("verification").textContent = good ? "ALL FRAMES + SEQUENCE VERIFIED" : "PACKAGE REVIEW";
  el("verification").classList.toggle("ok", good);
  text("message", message);
}
function stop() {
  if (timer !== null) clearTimeout(timer);
  timer = null;
  el("play").textContent = "Play sequence";
}
function showFrame(next) {
  if (!frames.length) return;
  index = (next + frames.length) % frames.length;
  if (imageUrl) URL.revokeObjectURL(imageUrl);
  imageUrl = URL.createObjectURL(new Blob([frames[index].bytes], { type: "image/svg+xml" }));
  el("frame").src = imageUrl;
  el("frame").hidden = false;
  el("empty").hidden = true;
  el("scrub").value = String(index);
  text("counter", `${index + 1} / ${frames.length}`);
  text("frame-note", `Frame ${index + 1} · ${frames[index].record.presentationTimestampTicks.toLocaleString()} ticks · ${frames[index].record.durationTicks.toLocaleString()} ticks duration`);
}
function advance() {
  if (index + 1 >= frames.length) { stop(); return; }
  showFrame(index + 1);
  const ticks = frames[index].record.durationTicks;
  timer = setTimeout(advance, Math.max(100, Math.min(3000, ticks / 10000)));
}
function play() {
  if (!frames.length) return;
  if (timer !== null) { stop(); return; }
  el("play").textContent = "Pause";
  const ticks = frames[index].record.durationTicks;
  timer = setTimeout(advance, Math.max(100, Math.min(3000, ticks / 10000)));
}
async function load() {
  try {
    const [reviewResponse, manifestResponse, unsignedResponse] = await Promise.all([
      fetch("./review.json", { cache: "no-store" }),
      fetch("./manifest.json", { cache: "no-store" }),
      fetch("./unsigned-manifest.bin", { cache: "no-store" })
    ]);
    if (![reviewResponse, manifestResponse, unsignedResponse].every(r => r.ok))
      throw new Error("No verified animatic package is attached to this Pages build yet. Wait for the exact CI run to finish.");
    const [review, manifestBytes, unsignedBytes] = await Promise.all([
      reviewResponse.json(), manifestResponse.arrayBuffer(), unsignedResponse.arrayBuffer()
    ]);
    if (review.schema !== "creatornetwork.visualize-animatic-review.v1") throw new Error("Unsupported review package schema.");
    if (review.authoredTestScene !== true || review.liveExperienceCapture !== false || review.encodedVideo !== false)
      throw new Error("The package's scene/capture maturity declarations are invalid.");
    if (await digest(manifestBytes) !== review.manifestSha256) throw new Error("Final manifest byte digest mismatch.");
    if (await digest(unsignedBytes) !== review.unsignedManifestSha256) throw new Error("Unsigned manifest byte digest mismatch.");
    const manifest = JSON.parse(new TextDecoder().decode(manifestBytes));
    const unsignedManifest = JSON.parse(new TextDecoder().decode(unsignedBytes));
    if (manifest.sequenceSha256 !== review.sequenceSha256 || "sequenceSha256" in unsignedManifest)
      throw new Error("Final/unsigned manifest relationship is invalid.");
    if (manifest.sequenceId !== review.sequenceId || manifest.frames.length !== review.frames.length)
      throw new Error("Manifest identity or frame count mismatch.");
    const sequenceParts = [new Uint8Array(unsignedBytes)];
    const verifiedFrames = [];
    for (let i = 0; i < review.frames.length; i++) {
      const record = review.frames[i];
      const declared = manifest.frames[i];
      if (record.frameIndex !== i || declared.frameIndex !== i) throw new Error("Frame indices are not contiguous.");
      for (const key of ["presentationTimestampTicks", "durationTicks", "mediaType", "byteLength", "sha256"])
        if (record[key] !== declared[key]) throw new Error(`Frame ${i} manifest metadata mismatch: ${key}.`);
      if (!/^frame-\d{6}\.svg$/.test(record.file)) throw new Error("Unexpected frame file name.");
      const response = await fetch(`./${record.file}`, { cache: "no-store" });
      if (!response.ok) throw new Error(`Frame ${i} is missing.`);
      const bytes = await response.arrayBuffer();
      if (bytes.byteLength !== record.byteLength || await digest(bytes) !== record.sha256)
        throw new Error(`Frame ${i} byte length or SHA-256 mismatch.`);
      const length = new Uint8Array(4);
      new DataView(length.buffer).setInt32(0, bytes.byteLength, true);
      sequenceParts.push(length, new Uint8Array(bytes));
      verifiedFrames.push({ record, bytes });
    }
    const joinedLength = sequenceParts.reduce((n, part) => n + part.byteLength, 0);
    const joined = new Uint8Array(joinedLength);
    let offset = 0;
    for (const part of sequenceParts) { joined.set(part, offset); offset += part.byteLength; }
    if (await digest(joined.buffer) !== review.sequenceSha256) throw new Error("Complete ordered sequence digest mismatch.");
    frames = verifiedFrames;
    text("project", review.projectId);
    text("revision", review.projectRevision);
    text("creator-source", review.creatorNetworkSourceRevision);
    text("visualize-source", review.visualizeSourceRevision);
    text("digest", review.sequenceSha256);
    text("dimensions", `${review.frames.length} frames · ${review.width} × ${review.height}`);
    el("sequence-title").textContent = review.projectId.replaceAll("-", " ");
    el("previous").disabled = el("next").disabled = el("play").disabled = el("scrub").disabled = false;
    el("scrub").max = String(frames.length - 1);
    el("previous").addEventListener("click", () => { stop(); showFrame(index - 1); });
    el("next").addEventListener("click", () => { stop(); showFrame(index + 1); });
    el("play").addEventListener("click", play);
    el("scrub").addEventListener("input", event => { stop(); showFrame(Number(event.target.value)); });
    showFrame(0);
    status(`Verified ${frames.length} exact SVG frames, both manifests, and the full Visualize sequence digest. Frames are now available for local review.`, true);
  } catch (error) {
    stop();
    status(error.message || "Animatic package verification failed.");
  }
}
load();
