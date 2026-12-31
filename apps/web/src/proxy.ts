import { NextRequest, NextResponse } from "next/server";

const publicPaths = new Set(["/login", "/setup"]);

export function proxy(request: NextRequest) {
  const { pathname } = request.nextUrl;
  const hasAccess = Boolean(request.cookies.get("gosi_access")?.value);
  const hasRefresh = Boolean(request.cookies.get("gosi_refresh")?.value);
  const authenticatedSession = hasAccess || hasRefresh;

  if (publicPaths.has(pathname)) {
    if (authenticatedSession) {
      return NextResponse.redirect(new URL("/", request.url));
    }
    return NextResponse.next();
  }

  if (!authenticatedSession) {
    const loginUrl = new URL("/login", request.url);
    return NextResponse.redirect(loginUrl);
  }

  return NextResponse.next();
}

export const config = {
  matcher: ["/((?!api|_next/static|_next/image|favicon.ico|robots.txt|sitemap.xml).*)"],
};
