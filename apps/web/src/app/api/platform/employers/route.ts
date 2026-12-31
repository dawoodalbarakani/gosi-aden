import { NextRequest } from "next/server";
import { forwardPlatformApi } from "@/lib/api/platform-proxy";

export const dynamic = "force-dynamic";

export async function GET(request: NextRequest) {
  return forwardPlatformApi(request, { endpoint: "employers", method: "GET", queryKeys: ["search","page","pageSize"] });
}

export async function POST(request: NextRequest) {
  return forwardPlatformApi(request, { endpoint: "employers", method: "POST" });
}
