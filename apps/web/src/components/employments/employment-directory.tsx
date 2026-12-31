"use client";
import {useEffect,useState} from "react";
import {BriefcaseBusiness,RefreshCw,ShieldAlert,AlertTriangle} from "lucide-react";
import {Badge} from "@/components/ui/badge";
import {Card,CardContent,CardDescription,CardHeader,CardTitle} from "@/components/ui/card";
import {Button} from "@/components/ui/button";
type Employment={id:string;personNumber:string;insuredPersonName:string;employerNumber:string;employerName:string;startDate:string;endDate:string|null;jobClassificationCode:string|null;workLocationCode:string|null;coverageStatus:string;hasOverlappingEmployment:boolean};
type Page={items:Employment[];page:number;pageSize:number;totalCount:number};
export function EmploymentDirectory(){
 const[data,setData]=useState<Page|null>(null);const[state,setState]=useState<"loading"|"ready"|"unauthorized"|"unavailable"|"error">("loading");
 async function load(){setState("loading");try{const r=await fetch("/api/platform/employments?page=1&pageSize=50",{cache:"no-store"});if(r.status===401||r.status===403){setState("unauthorized");return;}if(r.status===503){setState("unavailable");return;}if(!r.ok)throw new Error();setData(await r.json() as Page);setState("ready");}catch{setState("error");}}
 useEffect(()=>{let cancelled=false;fetch("/api/platform/employments?page=1&pageSize=50",{cache:"no-store"}).then(async r=>{if(cancelled)return;if(r.status===401||r.status===403){setState("unauthorized");return;}if(r.status===503){setState("unavailable");return;}if(!r.ok)throw new Error();const page=await r.json() as Page;if(!cancelled){setData(page);setState("ready");}}).catch(()=>{if(!cancelled)setState("error");});return()=>{cancelled=true;};},[]);
 return <div className="space-y-6 pb-8" dir="rtl">
  <div className="flex flex-wrap items-end justify-between gap-3"><div><p className="text-xs text-muted-foreground">إدارة السجلات / علاقات العمل</p><h1 className="mt-2 text-2xl font-bold">علاقات العمل والتغطية التأمينية</h1><p className="mt-2 text-sm text-muted-foreground">سجل زمني لارتباط المؤمن عليه بصاحب العمل وفترات التغطية.</p></div><Button size="sm" variant="outline" onClick={()=>void load()}><RefreshCw className="size-4"/>تحديث</Button></div>
  <div className="flex gap-3 rounded-2xl border border-sky-500/20 bg-sky-500/[0.06] px-4 py-3"><ShieldAlert className="mt-0.5 size-4 shrink-0 text-sky-300"/><p className="text-xs leading-6 text-muted-foreground">هذه الوحدة تسجل العلاقة الوظيفية ولا تحتسب الاشتراكات أو المنافع. تداخل الفترات يظهر للمراجعة ولا يُرفض تلقائياً؛ سياسة التزامن القانونية تُدار ضمن إعدادات المؤسسة قبل التفعيل.</p></div>
  <Card><CardHeader><CardTitle>سجل علاقات العمل</CardTitle><CardDescription>فترات الخدمة المسجلة، مع الاحتفاظ بتاريخ الانتقال بين أصحاب الأعمال.</CardDescription></CardHeader><CardContent>
   {state==="loading"&&<p className="py-16 text-center text-sm text-muted-foreground">جارٍ تحميل العلاقات...</p>}
   {state==="unauthorized"&&<p className="py-16 text-center text-sm text-muted-foreground">يلزم تسجيل الدخول وصلاحية employment.read.</p>}
   {state==="unavailable"&&<p className="py-16 text-center text-sm text-muted-foreground">خدمة API غير متاحة أو غير مضبوطة.</p>}
   {state==="error"&&<p className="py-16 text-center text-sm text-muted-foreground">تعذر تحميل سجل علاقات العمل.</p>}
   {state==="ready"&&data?.items.length===0&&<p className="py-16 text-center text-sm text-muted-foreground">لا توجد علاقات عمل مسجلة بعد.</p>}
   {state==="ready"&&data&&data.items.length>0&&<div className="overflow-x-auto"><table className="w-full min-w-[760px] text-right text-xs"><thead><tr className="border-b border-border text-muted-foreground"><th className="pb-3">المؤمن عليه</th><th className="pb-3">صاحب العمل</th><th className="pb-3">بداية الخدمة</th><th className="pb-3">نهاية الخدمة</th><th className="pb-3">التغطية</th><th className="pb-3">مؤشرات</th></tr></thead><tbody>{data.items.map(x=><tr key={x.id} className="border-b border-border/60"><td className="py-3"><b>{x.insuredPersonName}</b><p className="mt-1 text-muted-foreground">{x.personNumber}</p></td><td className="py-3"><b>{x.employerName}</b><p className="mt-1 text-muted-foreground">{x.employerNumber}</p></td><td className="py-3" dir="ltr">{x.startDate}</td><td className="py-3" dir="ltr">{x.endDate??"مستمرة"}</td><td className="py-3"><Badge variant={x.coverageStatus==="active"?"success":x.coverageStatus==="pending_review"||x.coverageStatus==="suspended"?"warning":"neutral"}>{x.coverageStatus==="active"?"نشطة":x.coverageStatus==="pending_review"?"بانتظار المراجعة":x.coverageStatus==="suspended"?"موقوفة":x.coverageStatus==="rejected"?"مرفوضة":"منتهية"}</Badge></td><td className="py-3">{x.hasOverlappingEmployment&&<span className="inline-flex items-center gap-1 text-amber-400"><AlertTriangle className="size-3"/>تداخل زمني</span>}</td></tr>)}</tbody></table></div>}
  </CardContent></Card>
  <div className="flex items-center gap-2 text-xs text-muted-foreground"><BriefcaseBusiness className="size-4"/>لا يتم تغيير حالة التغطية إلا عبر مسار مراجعة واعتماد مستقل.</div>
 </div>;
}
