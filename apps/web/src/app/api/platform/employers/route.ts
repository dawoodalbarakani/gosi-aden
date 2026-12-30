import { NextRequest, NextResponse } from "next/server";
export const dynamic="force-dynamic";
async function forward(request:NextRequest,method:"GET"|"POST") {
 const apiBase=process.env.PLATFORM_API_BASE_URL;
 if(!apiBase)return NextResponse.json({code:"PLATFORM_API_NOT_CONFIGURED",message:"The platform API is not configured."},{status:503});
 const authorization=request.headers.get("authorization");
 if(!authorization?.startsWith("Bearer "))return NextResponse.json({code:"AUTHENTICATION_REQUIRED",message:"A valid bearer token is required."},{status:401});
 let target:URL;
 try{target=new URL("/api/v1/employers",apiBase);}catch{return NextResponse.json({code:"PLATFORM_API_CONFIGURATION_INVALID",message:"The platform API URL is invalid."},{status:503});}
 if(target.protocol!=="https:"&&process.env.NODE_ENV==="production")return NextResponse.json({code:"PLATFORM_API_HTTPS_REQUIRED",message:"The platform API must use HTTPS in production."},{status:503});
 if(method==="GET"){for(const key of ["search","page","pageSize"]){const value=request.nextUrl.searchParams.get(key);if(value)target.searchParams.set(key,value);}}
 try{
  const response=await fetch(target,{method,headers:{authorization,accept:"application/json",...(method==="POST"?{"content-type":"application/json"}:{})},...(method==="POST"?{body:await request.text()}:{}),cache:"no-store",signal:AbortSignal.timeout(10000)});
  return new NextResponse(await response.text(),{status:response.status,headers:{"content-type":response.headers.get("content-type")??"application/json","cache-control":"no-store"}});
 }catch{return NextResponse.json({code:"PLATFORM_API_UNAVAILABLE",message:"The platform API could not be reached."},{status:503});}
}
export async function GET(request:NextRequest){return forward(request,"GET");}
export async function POST(request:NextRequest){return forward(request,"POST");}
