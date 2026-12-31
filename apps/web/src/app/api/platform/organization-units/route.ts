import { NextRequest, NextResponse } from "next/server";

export const dynamic = "force-dynamic";

async function forward(request: NextRequest, method: "GET" | "POST") {
  const base = process.env.PLATFORM_API_BASE_URL;
  if (!base) return NextResponse.json({ code: "PLATFORM_API_NOT_CONFIGURED" }, { status: 503 });

  const authorization = request.headers.get("authorization");
  const cookie = request.headers.get("cookie");
  if (!authorization && !cookie) {
    return NextResponse.json({ code: "AUTHENTICATION_REQUIRED" }, { status: 401 });
  }

  let target: URL;
  try {
    target = new URL("/api/v1/organization-units", base);
  } catch {
    return NextResponse.json({ code: "PLATFORM_API_CONFIGURATION_INVALID" }, { status: 503 });
  }

  if (target.protocol !== "https:" && process.env.NODE_ENV === "production") {
    return NextResponse.json({ code: "PLATFORM_API_HTTPS_REQUIRED" }, { status: 503 });
  }

  const headers = new Headers({ accept: "application/json" });
  if (authorization) headers.set("authorization", authorization);
  if (cookie) headers.set("cookie", cookie);
  if (method === "POST") headers.set("content-type", "application/json");

  try {
    const response = await fetch(target, {
      method,
      headers,
      ...(method === "POST" ? { body: await request.text() } : {}),
      cache: "no-store",
      signal: AbortSignal.timeout(10000),
    });
    return new NextResponse(await response.text(), {
      status: response.status,
      headers: {
        "content-type": response.headers.get("content-type") ?? "application/json",
        "cache-control": "no-store",
      },
    });
  } catch {
    return NextResponse.json({ code: "PLATFORM_API_UNAVAILABLE" }, { status: 503 });
  }
}

export async function GET(request: NextRequest) {
  return forward(request, "GET");
}

export async function POST(request: NextRequest) {
  return forward(request, "POST");
}
