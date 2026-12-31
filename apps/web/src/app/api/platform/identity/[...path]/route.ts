import { NextRequest } from "next/server";
import { forwardPlatformApi } from "@/lib/api/platform-proxy";

export const dynamic = "force-dynamic";
type Context = { params: Promise<{ path: string[] }> };
const allowed = new Set(["users", "roles", "permissions", "organization-scopes"]);

async function forward(request: NextRequest, context: Context) {
  const { path } = await context.params;
  if (!path.length || !allowed.has(path[0]) || path.some((part) => !/^[a-zA-Z0-9-]+$/.test(part))) {
    return Response.json({ code: "IDENTITY_ROUTE_NOT_FOUND" }, { status: 404 });
  }
  const method = request.method;
  if (!["GET", "POST", "PUT", "PATCH", "DELETE"].includes(method)) return Response.json({ code: "METHOD_NOT_ALLOWED" }, { status: 405 });
  return forwardPlatformApi(request, { endpoint: `identity/${path.join("/")}`, method: method as "GET" | "POST" | "PUT" | "PATCH" | "DELETE", queryKeys: ["q", "page", "pageSize", "status"] });
}
export const GET = forward;
export const POST = forward;
export const PUT = forward;
export const PATCH = forward;
export const DELETE = forward;
