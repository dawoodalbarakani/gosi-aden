import { NextRequest } from "next/server";

export const dynamic = "force-dynamic";
export const runtime = "nodejs";

type RouteContext = { params: Promise<{ path: string[] }> };

async function forward(request: NextRequest, context: RouteContext) {
  const base = process.env.PLATFORM_API_BASE_URL;
  if (!base) {
    return Response.json({ code: "PLATFORM_API_NOT_CONFIGURED" }, { status: 503 });
  }

  const { path } = await context.params;
  const suffix = path.map((segment) => encodeURIComponent(segment)).join("/");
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
  if (cookie) headers.set("cookie", cookie);
  if (contentType) headers.set("content-type", contentType);

  try {
    const response = await fetch(target, {
      method: request.method,
      headers,
      body: request.method === "GET" || request.method === "HEAD" ? undefined : await request.arrayBuffer(),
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
