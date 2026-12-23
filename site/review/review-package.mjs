const expectedStages = ["adsr-envelope", "linear-gain", "tremolo", "low-pass", "high-pass", "band-pass", "notch"];
const sha256 = /^sha-256:[0-9a-f]{64}$/;
const sha1 = /^[0-9a-f]{40}$/;

export function validateReviewEvidence(proof) {
  const errors = [];
  if (!proof || typeof proof !== "object" || Array.isArray(proof)) return ["Evidence must be a JSON object."];
  if (proof.schema !== "singularitysfx.creator-project-proof/1") errors.push("Unsupported evidence schema.");
  if (!Number.isFinite(Date.parse(proof.occurredAt ?? ""))) errors.push("Evidence timestamp is invalid.");
  if (!/^[0-9a-f]{64}$/.test(proof.sourceRevision ?? "")) errors.push("SingularitySFX source revision must be a full SHA-256 commit id.");
  if (!sha1.test(proof.creatorNetworkSourceRevision ?? "")) errors.push("CreatorNetwork source revision must be a full Git commit id.");
  if (proof.sampleRateHz !== 48000 || proof.frequencyHz !== 440 || proof.durationSeconds !== 0.125 ||
      proof.amplitude !== 0.35 || proof.phaseRadians !== 0) errors.push("Source parameters do not match the pinned 440 Hz lesson.");
  if (!Array.isArray(proof.stageIds) || proof.stageIds.length !== expectedStages.length ||
      proof.stageIds.some((stage, index) => stage !== expectedStages[index])) errors.push("DSP stage sequence does not match the pinned lesson.");
  if (proof.frameCount !== 6000 || proof.contentType !== "audio/wav" || proof.byteLength !== 12044) {
    errors.push("WAV metadata does not match the mono PCM16 lesson.");
  }
  if (proof.artifactId !== "hermit-tone-440hz-pcm16" || proof.projectId !== "hermit-audio-proof" ||
      proof.projectRevision !== 1 || proof.operationId !== "sfx-render-and-encode-001" ||
      proof.replayStatus !== "Replayed") errors.push("Artifact, project, operation, or replay identity is unexpected.");
  if (![proof.inputDigest, proof.artifactDigest, proof.readBackDigest].every(value => sha256.test(value ?? "")) ||
      proof.artifactDigest !== proof.readBackDigest) errors.push("Artifact and independent read-back digest evidence is invalid.");
  return errors;
}

export async function verifyReviewWave(proof, input, cryptoProvider = globalThis.crypto) {
  const evidenceErrors = validateReviewEvidence(proof);
  if (evidenceErrors.length) throw new TypeError(evidenceErrors.join(" "));
  if (!(input instanceof ArrayBuffer) && !ArrayBuffer.isView(input)) throw new TypeError("WAV input must be binary data.");
  const bytes = input instanceof ArrayBuffer
    ? new Uint8Array(input)
    : new Uint8Array(input.buffer, input.byteOffset, input.byteLength);
  if (bytes.byteLength !== proof.byteLength) throw new RangeError("WAV byte length does not match the evidence.");
  if (bytes.length < 44) throw new RangeError("WAV file is shorter than its RIFF header.");
  const view = new DataView(bytes.buffer, bytes.byteOffset, bytes.byteLength);
  const ascii = (offset, length) => String.fromCharCode(...bytes.subarray(offset, offset + length));
  if (ascii(0, 4) !== "RIFF" || ascii(8, 4) !== "WAVE" || ascii(12, 4) !== "fmt " || ascii(36, 4) !== "data") {
    throw new TypeError("WAV does not contain the expected RIFF/WAVE chunks.");
  }
  if (view.getUint32(4, true) !== bytes.byteLength - 8 || view.getUint32(16, true) !== 16 ||
      view.getUint16(20, true) !== 1 || view.getUint16(22, true) !== 1 ||
      view.getUint32(24, true) !== proof.sampleRateHz || view.getUint32(28, true) !== proof.sampleRateHz * 2 ||
      view.getUint16(32, true) !== 2 || view.getUint16(34, true) !== 16 ||
      view.getUint32(40, true) !== proof.frameCount * 2) {
    throw new TypeError("WAV format, channel layout, sample rate, or frame count does not match the evidence.");
  }
  if (!cryptoProvider?.subtle?.digest) throw new Error("Web Crypto SHA-256 is unavailable in this browser context.");
  const digestBytes = await cryptoProvider.subtle.digest("SHA-256", bytes);
  const digest = "sha-256:" + Array.from(new Uint8Array(digestBytes), value => value.toString(16).padStart(2, "0")).join("");
  if (digest !== proof.artifactDigest || digest !== proof.readBackDigest) {
    throw new Error("WAV bytes do not match the recorded artifact and independent read-back digests.");
  }
  return Object.freeze({ byteLength: bytes.byteLength, digest, frameCount: proof.frameCount, sampleRateHz: proof.sampleRateHz });
}
