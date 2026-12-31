export function isSameOriginMutation(
  origin: string | null,
  expectedOrigin: string,
  fetchSite: string | null,
): boolean {
  if (fetchSite?.toLowerCase() === "cross-site") return false;
  if (!origin) return true;

  try {
    return new URL(origin).origin === new URL(expectedOrigin).origin;
  } catch {
    return false;
  }
}

export function applySetCookies(cookieHeader: string, setCookies: string[]): string {
  const cookies = new Map<string, string>();

  for (const part of cookieHeader.split(";")) {
    const separator = part.indexOf("=");
    if (separator <= 0) continue;
    const name = part.slice(0, separator).trim();
    const value = part.slice(separator + 1).trim();
    if (name && value) cookies.set(name, value);
  }

  for (const setCookie of setCookies) {
    const parts = setCookie.split(";");
    const pair = parts[0]?.trim() ?? "";
    const separator = pair.indexOf("=");
    if (separator <= 0) continue;

    const name = pair.slice(0, separator).trim();
    const value = pair.slice(separator + 1).trim();
    const maxAge = parts.find((part) => /^\\s*max-age=/i.test(part));
    const expires = parts.find((part) => /^\\s*expires=/i.test(part));
    const expiredByAge = maxAge ? Number(maxAge.split("=", 2)[1]) <= 0 : false;
    const expiredByDate = expires
      ? Date.parse(expires.slice(expires.indexOf("=") + 1)) <= Date.now()
      : false;

    if (!value || expiredByAge || expiredByDate) cookies.delete(name);
    else cookies.set(name, value);
  }

  return [...cookies.entries()].map(([name, value]) => `${name}=${value}`).join("; ");
}
