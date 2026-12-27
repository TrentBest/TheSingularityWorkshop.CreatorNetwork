import test from "node:test";
import assert from "node:assert/strict";
import { readFile } from "node:fs/promises";

const html = await readFile(new URL("../site/creator-hall/index.html", import.meta.url), "utf8");
const runtime = await readFile(new URL("../site/creator-hall/creator-hall.js", import.meta.url), "utf8");
const styles = await readFile(new URL("../site/creator-hall/creator-hall.css", import.meta.url), "utf8");

test("Creator Hall exposes accessible, honest browser observer telemetry", () => {
  assert.match(html, /aria-label="Live browser submission telemetry"/);
  assert.match(html, /id="frame-count"/);
  assert.match(html, /id="submit-ms"/);
  assert.match(html, /id="camera-position"/);
  assert.match(runtime, /successfulFrames\+\+/);
  assert.match(runtime, /await runtime\.submit\(envelope\)/);
  assert.match(runtime, /fixed authored scene selection · Renderer observer refresh not connected/);
  assert.match(styles, /\.runtime-telemetry/);
});

test("desktop and touch look controls turn in the direction of pointer movement", () => {
  assert.match(runtime, /yaw\+=event\.movementX\*\.0022/);
  assert.match(runtime, /yaw\+=dx\*\.008/);
});

test("numbered studio shortcuts enter the hall before teleporting to a destination", () => {
  assert.match(runtime, /if \(\["1","2","3","4","5"\]\.includes\(key\)\) \{ enterHall\(\); setStudio/);
});
