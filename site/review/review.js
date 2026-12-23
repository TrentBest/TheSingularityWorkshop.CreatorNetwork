import { validateReviewEvidence, verifyReviewWave } from "./review-package.mjs";

const el = id => document.getElementById(id);
const set = (id, value) => { el(id).textContent = value ?? "—"; };
let audioUrl = null;

function status(message, good = false) {
  el("verification").textContent = good ? "LOCAL WAV + REVISION EVIDENCE VERIFIED" : "EVIDENCE REVIEW";
  el("verification").classList.toggle("ok", good);
  el("message").textContent = message;
}
function showEvidence(proof) {
  const errors = validateReviewEvidence(proof);
  if (errors.length) throw new TypeError(errors.join(" "));
  set("project", proof.projectId);
  set("revision", proof.projectRevision);
  set("creator-source", proof.creatorNetworkSourceRevision);
  set("sfx-source", proof.sourceRevision);
  set("media", proof.contentType + " · " + proof.sampleRateHz + " Hz · " + proof.frequencyHz + " Hz tone");
  set("length", Number(proof.byteLength).toLocaleString() + " bytes · " + proof.durationSeconds + " seconds");
  set("digest", proof.readBackDigest);
  set("replay", proof.replayStatus);
  return proof;
}
function clearAudio() {
  el("audio-preview").pause();
  el("audio-preview").removeAttribute("src");
  el("audio-preview").hidden = true;
  if (audioUrl) URL.revokeObjectURL(audioUrl);
  audioUrl = null;
}

async function loadPackage(files) {
  const list = [...files];
  const evidenceFile = list.find(file => file.name.toLowerCase().endsWith(".json"));
  const wavFile = list.find(file => file.name.toLowerCase().endsWith(".wav"));
  const draftFile = list.find(file => file.name.toLowerCase().endsWith(".md"));
  if (!evidenceFile && !window.reviewEvidence) throw new Error("Choose the sfx-creator-proof.json evidence file from the extracted CI review package.");
  const proof = showEvidence(evidenceFile ? JSON.parse(await evidenceFile.text()) : window.reviewEvidence);
  if (draftFile) {
    const draft = await draftFile.text();
    el("lesson-title").textContent = draft.match(/^#\s+(.+)$/m)?.[1] ?? "Hermit's production draft";
    el("lesson-body").textContent = draft;
    el("lesson-panel").hidden = false;
  }
  clearAudio();
  if (!wavFile) {
    status("Evidence metadata is valid. Add hermit-tone-440hz.wav from the same CI package to verify and play the actual bytes.");
    return;
  }
  const bytes = await wavFile.arrayBuffer();
  const verified = await verifyReviewWave(proof, bytes);
  audioUrl = URL.createObjectURL(new Blob([bytes], { type: "audio/wav" }));
  el("audio-preview").src = audioUrl;
  el("audio-preview").hidden = false;
  status("The selected WAV matches the exact revision-bound artifact digest and independent read-back digest. Playback is local to this browser; nothing was uploaded or published.", true);
  set("verified-length", verified.byteLength.toLocaleString() + " bytes");
}
el("package-files").addEventListener("change", async event => {
  try {
    await loadPackage(event.target.files);
  } catch (error) {
    clearAudio();
    status(error.message || "The review package could not be verified.");
  }
});
(async () => {
  try {
    const response = await fetch("evidence.json", { cache: "no-store" });
    if (!response.ok) throw new Error("No CI evidence metadata is attached to this Pages build yet.");
    window.reviewEvidence = showEvidence(await response.json());
    status("CI evidence metadata is loaded. To listen, import the WAV from the same authorized CI review artifact using the package selector above.");
  } catch (error) {
    status(error.message);
  }
})();
