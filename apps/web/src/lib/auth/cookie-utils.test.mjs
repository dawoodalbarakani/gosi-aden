import test from "node:test";
import assert from "node:assert/strict";
import { applySetCookies, isSameOriginMutation } from "./cookie-utils.mjs";

test("refresh rotation replaces access and refresh cookies without dropping unrelated cookies", () => {
  const result = applySetCookies(
    "theme=dark; gosi_access=old-access; gosi_refresh=old-refresh",
    [
      "gosi_access=new-access; Path=/; HttpOnly; SameSite=Strict",
      "gosi_refresh=new-refresh; Path=/; HttpOnly; SameSite=Strict",
    ],
  );
  assert.equal(result, "theme=dark; gosi_access=new-access; gosi_refresh=new-refresh");
});

test("expired cookies are removed from the forwarded cookie header", () => {
  const result = applySetCookies(
    "gosi_access=old; gosi_refresh=old; theme=dark",
    ["gosi_refresh=; Path=/; Max-Age=0; HttpOnly"],
  );
  assert.equal(result, "gosi_access=old; theme=dark");
});

test("malformed Set-Cookie values are ignored", () => {
  assert.equal(applySetCookies("theme=dark", ["not-a-cookie"]), "theme=dark");
});

test("same-origin browser mutations are allowed", () => {
  assert.equal(isSameOriginMutation("https://gcss.momken.com", "https://gcss.momken.com", "same-origin"), true);
});

test("cross-origin and cross-site browser mutations are rejected", () => {
  assert.equal(isSameOriginMutation("https://evil.example", "https://gcss.momken.com", "same-site"), false);
  assert.equal(isSameOriginMutation(null, "https://gcss.momken.com", "cross-site"), false);
  assert.equal(isSameOriginMutation(null, "https://gcss.momken.com", "same-site"), false);
});

test("malformed Origin values are rejected", () => {
  assert.equal(isSameOriginMutation("not a URL", "https://gcss.momken.com", null), false);
});
