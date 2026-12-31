import { NextRequest, NextResponse } from "next/server";
import { applySetCookies, isSameOriginMutation } from "@/lib/auth/cookie-utils.mjs";

type PlatformProxyOptions = {
  endpoint: string;
  method: "GET" | "POST";
  queryKeys?: readonly string[];
};

async function callApi(
  target: URL,
  method: "GET" | "POST",
  cookie: string,
  authorization: string | null,
  body?: string,
) {
  const headers = new Headers({ accept: "application/json" });
  if (cookie) headers.set("cookie", cookie);
  if (authorization?.startsWith("Bearer ")) headers.set("authorization", authorization);
  if (method === "POST") headers.set("content-type", "application/json");

  return fetch(target, {
    method,
    headers,
    ...(method === "POST" ? { body } : {}),
    cache: "no-store",
    signal: AbortSignal.timeout(10000),
  });
}

export async function forwardPlatformApi(
  request: NextRequest,
  options: PlatformProxyOptions,
): Promise<NextResponse> {
  const { endpoint, method, queryKeys = [] } = options;

  if (method === "POST" && !isSameOriginMutation(
    request.headers.get("origin"),
    (process.env.APP_ORIGIN ?? request.nextUrl.origin),
    request.headers.get("sec-fetch-site"),
  )) {
    return NextResponse.json({ code: "CROSS_ORIGIN_REQUEST_REJECTED" }, { status: 403 });
  }

  const base = process.env.PLATFORM_API_BASE_URL;
  if (!base) return NextResponse.json({ code: "PLATFORM_API_NOT_CONFIGURED" }, { status: 503 });

  const cookie = request.headers.get("cookie") ?? "";
  const authorization = request.headers.get("authorization");
  const hasSessionCookie = cookie.includes("gosi_access=") || cookie.includes("gosi_refresh=");
  if (!authorization?.startsWith("Bearer ") && !hasSessionCookie) {
    return NextResponse.json({ code: "AUTHENTICATION_REQUIRED" }, { status: 401 });
  }

  let target: URL;
  try {
    target = new URL(`/api/v1/${endpoint}`, base);
  } catch {
    return NextResponse.json({ code: "PLATFORM_API_CONFIGURATION_INVALID" }, { status: 503 });
  }

  if (target.protocol !== "https:" && process.env.NODE_ENV === "production") {
    return NextResponse.json({ code: "PLATFORM_API_HTTPS_REQUIRED" }, { status: 503 });
  }

  for (const key of queryKeys) {
    const value = request.nextUrl.searchParams.get(key);
    if (value) target.searchParams.set(key, value);
  }

  try {
    const body = method === "POST" ? await request.text() : undefined;
    let activeCookie = cookie;
    let refreshedCookies: string[] = [];
    let response = await callApi(target, method, activeCookie, authorization, body);

    if (response.status === 401 && cookie.includes("gosi_refresh=")) {
      const refreshUrl = new URL("/api/v1/auth/refresh", base);
      const refreshResponse = await fetch(refreshUrl, {
        method: "POST",
        headers: { accept: "application/json", cookie },
        cache: "no-store",
        signal: AbortSignal.timeout(10000),
      });

      if (refreshResponse.ok) {
        refreshedCookies = refreshResponse.headers.getSetCookie();
        activeCookie = applySetCookies(cookie, refreshedCookies);
        response = await callApi(target, method, activeCookie, authorization, body);
      }
    }

    const headers = new Headers({
      "content-type": response.headers.get("content-type") ?? "application/json",
      "cache-control": "no-store",
    });
    for (const setCookie of refreshedCookies) headers.append("set-cookie", setCookie);

    return new NextResponse(await response.text(), { status: response.status, headers });
  } catch {
    return NextResponse.json({ code: "PLATFORM_API_UNAVAILABLE" }, { status: 503 });
  }
}
