import test from "node:test";
import assert from "node:assert/strict";
import { webcrypto } from "node:crypto";
import { validateReviewEvidence, verifyReviewWave } from "../site/review/review-package.mjs";

function fixtureWave() {
  const bytes = new ArrayBuffer(12044);
  const view = new DataView(bytes);
  const ascii = (offset, value) => [...value].forEach((character, index) => view.setUint8(offset + index, character.charCodeAt(0)));
  ascii(0, "RIFF"); view.setUint32(4, bytes.byteLength - 8, true); ascii(8, "WAVE"); ascii(12, "fmt ");
  view.setUint32(16, 16, true); view.setUint16(20, 1, true); view.setUint16(22, 1, true);
  view.setUint32(24, 48000, true); view.setUint32(28, 96000, true); view.setUint16(32, 2, true);
  view.setUint16(34, 16, true); ascii(36, "data"); view.setUint32(40, 12000, true);
  return bytes;
}
async function digest(bytes) {
  const value = await webcrypto.subtle.digest("SHA-256", bytes);
  return "sha-256:" + [...new Uint8Array(value)].map(byte => byte.toString(16).padStart(2, "0")).join("");
}
async function fixtureEvidence(bytes) {
  const hash = await digest(bytes);
  return {
    schema: "singularitysfx.creator-project-proof/1", occurredAt: "2026-12-21T00:00:00Z",
    sourceRevision: "a".repeat(64), creatorNetworkSourceRevision: "b".repeat(40),
    inputDescriptor: "pinned lesson", inputDigest: "sha-256:" + "c".repeat(64),
    sampleRateHz: 48000, frequencyHz: 440, durationSeconds: 0.125, amplitude: 0.35, phaseRadians: 0,
    stageIds: ["adsr-envelope", "linear-gain", "tremolo", "low-pass", "high-pass", "band-pass", "notch"],
    frameCount: 6000, contentType: "audio/wav", byteLength: 12044,
    artifactId: "hermit-tone-440hz-pcm16", artifactDigest: hash, readBackDigest: hash,
    projectId: "hermit-audio-proof", projectRevision: 1, operationId: "sfx-render-and-encode-001", replayStatus: "Replayed"
  };
}

test("accepts the exact first-principles lesson evidence", async () => {
  const bytes = fixtureWave();
  assert.deepEqual(validateReviewEvidence(await fixtureEvidence(bytes)), []);
});
test("verifies WAV structure, byte length, and both recorded digests", async () => {
  const bytes = fixtureWave();
  const proof = await fixtureEvidence(bytes);
  assert.deepEqual(await verifyReviewWave(proof, bytes, webcrypto), {
    byteLength: 12044, digest: proof.artifactDigest, frameCount: 6000, sampleRateHz: 48000
  });
});
test("rejects a byte change even when the WAV header remains valid", async () => {
  const bytes = fixtureWave();
  const proof = await fixtureEvidence(bytes);
  new Uint8Array(bytes)[100] = 1;
  await assert.rejects(() => verifyReviewWave(proof, bytes, webcrypto), /digest/);
});
test("rejects a mismatched WAV sample rate", async () => {
  const bytes = fixtureWave();
  const proof = await fixtureEvidence(bytes);
  new DataView(bytes).setUint32(24, 44100, true);
  await assert.rejects(() => verifyReviewWave(proof, bytes, webcrypto), /format/);
});
test("rejects malformed evidence before inspecting media", async () => {
  const proof = await fixtureEvidence(fixtureWave());
  proof.replayStatus = "NotReplayed";
  assert.match(validateReviewEvidence(proof).join(" "), /replay identity/);
});
