import { NextRequest } from "next/server";
import { isSameOriginMutation } from "@/lib/auth/cookie-utils.mjs";

export const dynamic = "force-dynamic";
export const runtime = "nodejs";

type RouteContext = { params: Promise<{ path: string[] }> };

const allowedRoutes: Record<string, readonly string[]> = {
  bootstrap: ["POST"],
  login: ["POST"],
  refresh: ["POST"],
  logout: ["POST"],
  me: ["GET"],
};

async function forward(request: NextRequest, context: RouteContext) {
  const { path } = await context.params;
  if (path.length !== 1 || !allowedRoutes[path[0]]?.includes(request.method)) {
    return Response.json({ code: "AUTH_ROUTE_NOT_FOUND" }, { status: 404 });
  }

  if (request.method !== "GET" && !isSameOriginMutation(
    request.headers.get("origin"),
    (process.env.APP_ORIGIN ?? request.nextUrl.origin),
    request.headers.get("sec-fetch-site"),
  )) {
    return Response.json({ code: "CROSS_ORIGIN_REQUEST_REJECTED" }, { status: 403 });
  }

  const base = process.env.PLATFORM_API_BASE_URL;
  if (!base) return Response.json({ code: "PLATFORM_API_NOT_CONFIGURED" }, { status: 503 });

  const suffix = encodeURIComponent(path[0]);
  let target: URL;
  try {
    target = new URL(`/api/v1/auth/${suffix}`, base);
  } catch {
    return Response.json({ code: "PLATFORM_API_CONFIGURATION_INVALID" }, { status: 503 });
  }

  if (process.env.NODE_ENV === "production" && target.protocol !== "https:") {
    return Response.json({ code: "PLATFORM_API_HTTPS_REQUIRED" }, { status: 503 });
  }

  const headers = new Headers({ accept: "application/json" });
  const cookie = request.headers.get("cookie");
  const contentType = request.headers.get("content-type");
  const bootstrapToken = request.headers.get("x-gosi-bootstrap-token");
  if (cookie) headers.set("cookie", cookie);
  if (contentType) headers.set("content-type", contentType);
  if (bootstrapToken && path[0] === "bootstrap") {
    headers.set("x-gosi-bootstrap-token", bootstrapToken);
  }

  try {
    const response = await fetch(target, {
      method: request.method,
      headers,
      body: request.method === "GET" ? undefined : await request.arrayBuffer(),
      cache: "no-store",
      redirect: "manual",
      signal: AbortSignal.timeout(15000),
    });

    const responseHeaders = new Headers({ "cache-control": "no-store" });
    const responseType = response.headers.get("content-type");
    if (responseType) responseHeaders.set("content-type", responseType);
    for (const setCookie of response.headers.getSetCookie()) {
      responseHeaders.append("set-cookie", setCookie);
    }

    return new Response(await response.arrayBuffer(), {
      status: response.status,
      headers: responseHeaders,
    });
  } catch {
    return Response.json({ code: "PLATFORM_API_UNAVAILABLE" }, { status: 503 });
  }
}

export async function GET(request: NextRequest, context: RouteContext) {
  return forward(request, context);
}

export async function POST(request: NextRequest, context: RouteContext) {
  return forward(request, context);
}
