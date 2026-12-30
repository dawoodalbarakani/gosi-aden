"use client";
import {useCallback,useEffect,useState,type FormEvent} from "react";
import {BriefcaseBusiness,Building2,ChevronLeft,ChevronRight,CircleAlert,Plus,RefreshCw,Search,ShieldAlert} from "lucide-react";
import {Badge} from "@/components/ui/badge";
import {Button} from "@/components/ui/button";
import {Card,CardContent,CardDescription,CardHeader,CardTitle} from "@/components/ui/card";
type Identifier={id:string;issuingCountryCode:string;identifierTypeCode:string;identifierValue:string;isPrimary:boolean};
type Employer={id:string;employerNumber:string;legalName:string;tradingName:string|null;entityTypeCode:string;countryCode:string;jurisdictionCode:string;status:"pending_review"|"active"|"suspended"|"closed";registeredOn:string|null;createdAt:string;identifiers:Identifier[]};
type PageData={items:Employer[];page:number;pageSize:number;totalCount:number};
type OrganizationUnit={id:string;code:string;name:string;status:"active"|"suspended"|"retired"};
type ApiError={code?:string;message?:string};
const labels:Record<Employer["status"],string>={pending_review:"بانتظار المراجعة",active:"نشطة",suspended:"موقوفة",closed:"مغلقة"};
const variants:Record<Employer["status"],"warning"|"success"|"neutral">={pending_review:"warning",active:"success",suspended:"warning",closed:"neutral"};
export function EmployerDirectory(){
 const [search,setSearch]=useState("");const [page,setPage]=useState(1);const [data,setData]=useState<PageData|null>(null);
 const [state,setState]=useState<"loading"|"ready"|"unauthorized"|"unavailable"|"error">("loading");const [message,setMessage]=useState<string|null>(null);
 const [showCreate,setShowCreate]=useState(false);const [saving,setSaving]=useState(false);const [organizationUnits,setOrganizationUnits]=useState<OrganizationUnit[]>([]);
 const [form,setForm]=useState({employerNumber:"",legalName:"",tradingName:"",entityTypeCode:"COMPANY",countryCode:"",jurisdictionCode:"",organizationUnitId:"",identifierTypeCode:"",identifierValue:""});
 const load=useCallback(async()=>{setState("loading");setMessage(null);const params=new URLSearchParams({page:String(page),pageSize:"25"});if(search.trim())params.set("search",search.trim());
  try{const response=await fetch(`/api/platform/employers?${params.toString()}`,{cache:"no-store",headers:{accept:"application/json"}});
   if(response.status===401||response.status===403){setState("unauthorized");return;}if(response.status===503){setState("unavailable");return;}if(!response.ok)throw new Error("تعذر تحميل سجل أصحاب الأعمال.");
   setData(await response.json() as PageData);setState("ready");
  }catch(error){setMessage(error instanceof Error?error.message:"حدث خطأ غير متوقع.");setState("error");}
 },[page,search]);
 useEffect(()=>{const timer=window.setTimeout(()=>void load(),250);return()=>window.clearTimeout(timer);},[load]);
 useEffect(()=>{void fetch("/api/platform/organization-units",{cache:"no-store"}).then(async response=>{if(response.ok)setOrganizationUnits(await response.json() as OrganizationUnit[]);}).catch(()=>undefined);},[]);
 useEffect(()=>{if(!form.organizationUnitId){const first=organizationUnits.find(unit=>unit.status==="active");if(first)setForm(current=>({...current,organizationUnitId:first.id}));}},[organizationUnits,form.organizationUnitId]);
 async function submit(event:FormEvent<HTMLFormElement>){event.preventDefault();setSaving(true);setMessage(null);
  const identifiers=form.identifierTypeCode.trim()&&form.identifierValue.trim()?[{issuingCountryCode:form.countryCode,identifierTypeCode:form.identifierTypeCode,identifierValue:form.identifierValue,isPrimary:true}]:[];
  try{const response=await fetch("/api/platform/employers",{method:"POST",headers:{"content-type":"application/json",accept:"application/json"},body:JSON.stringify({...form,tradingName:form.tradingName||null,registeredOn:null,identifiers})});
   if(response.status===401||response.status===403){setState("unauthorized");setMessage("يلزم تسجيل الدخول بصلاحية employers.create لإتمام التسجيل.");return;}
   if(response.status===503){setState("unavailable");setMessage("خدمة API غير متاحة أو لم تُضبط بعد.");return;}
   if(response.status===400){const body=await response.json() as {errors?:Record<string,string[]>};setMessage(Object.values(body.errors??{}).flat().join(" ")||"يرجى مراجعة الحقول.");return;}
   if(response.status===409){const body=await response.json() as ApiError;setMessage(body.message??"رقم المنشأة أو المعرّف مسجل مسبقاً.");return;}
   if(!response.ok)throw new Error("تعذر تسجيل المنشأة.");
   setShowCreate(false);setForm({employerNumber:"",legalName:"",tradingName:"",entityTypeCode:"COMPANY",countryCode:"",jurisdictionCode:"",organizationUnitId:"",identifierTypeCode:"",identifierValue:""});await load();
  }catch(error){setMessage(error instanceof Error?error.message:"حدث خطأ غير متوقع.");}finally{setSaving(false);}
 }
 const pages=data?Math.max(1,Math.ceil(data.totalCount/data.pageSize)):1;
 return <div className="space-y-6 pb-8">
  <div className="flex flex-col justify-between gap-4 sm:flex-row sm:items-end"><div><div className="flex items-center gap-2 text-xs text-muted-foreground"><span>إدارة المؤسسة</span><span>/</span><span className="text-foreground">أصحاب الأعمال</span></div><h1 className="mt-2 text-2xl font-bold tracking-tight sm:text-[28px]">سجل أصحاب الأعمال</h1><p className="mt-1.5 text-sm text-muted-foreground">السجل المؤسسي للمنشآت والجهات الخاضعة لنظام التأمينات.</p></div><Button size="sm" onClick={()=>setShowCreate(v=>!v)}><Plus className="size-4"/>تسجيل صاحب عمل</Button></div>
  <div className="flex items-start gap-3 rounded-2xl border border-sky-500/20 bg-sky-500/[0.06] px-4 py-3"><ShieldAlert className="mt-0.5 size-4 shrink-0 text-sky-300"/><div><p className="text-xs font-semibold">سجل تشغيلي محمي</p><p className="mt-1 text-[11px] leading-5 text-muted-foreground">تُحمّل البيانات من API بعد المصادقة والتحقق من الصلاحيات. لا تُعرض سجلات تجريبية على أنها بيانات حقيقية.</p></div></div>
  {showCreate&&<Card><CardHeader><CardTitle>تسجيل منشأة جديدة</CardTitle><CardDescription>تُنشأ المنشأة بحالة «بانتظار المراجعة». لا يمكن تغيير الحالة من نموذج التسجيل.</CardDescription></CardHeader><CardContent><form onSubmit={submit} className="grid gap-4 sm:grid-cols-2 xl:grid-cols-3">
   <Field label="رقم صاحب العمل" value={form.employerNumber} onChange={v=>setForm(c=>({...c,employerNumber:v}))} required/>
   <Field label="الاسم القانوني" value={form.legalName} onChange={v=>setForm(c=>({...c,legalName:v}))} required/>
   <Field label="الاسم التجاري" value={form.tradingName} onChange={v=>setForm(c=>({...c,tradingName:v}))}/>
   <Field label="نوع الكيان" value={form.entityTypeCode} onChange={v=>setForm(c=>({...c,entityTypeCode:v}))} required/>
   <Field label="رمز الدولة (ISO)" value={form.countryCode} onChange={v=>setForm(c=>({...c,countryCode:v.toUpperCase()}))} required maxLength={2}/>
   <Field label="رمز الاختصاص" value={form.jurisdictionCode} onChange={v=>setForm(c=>({...c,jurisdictionCode:v}))} required/>
   <label className="block space-y-1.5 text-xs font-medium">الوحدة التنظيمية المالكة<select required value={form.organizationUnitId} onChange={e=>setForm(c=>({...c,organizationUnitId:e.target.value}))} className="h-10 w-full rounded-xl border border-border bg-background px-3 text-sm outline-none focus:border-primary"><option value="">اختر الوحدة</option>{organizationUnits.filter(unit=>unit.status==="active").map(unit=><option key={unit.id} value={unit.id}>{unit.name} · {unit.code}</option>)}</select></label>
   <Field label="نوع المعرّف (اختياري)" value={form.identifierTypeCode} onChange={v=>setForm(c=>({...c,identifierTypeCode:v}))}/>
   <Field label="قيمة المعرّف (اختياري)" value={form.identifierValue} onChange={v=>setForm(c=>({...c,identifierValue:v}))}/>
   <div className="flex items-end gap-2 sm:col-span-2 xl:col-span-3"><Button type="submit" disabled={saving}>{saving?"جارٍ التسجيل...":"إرسال للمراجعة"}</Button><Button type="button" variant="outline" onClick={()=>setShowCreate(false)}>إلغاء</Button></div>
  </form></CardContent></Card>}
  <div className="grid gap-3 sm:grid-cols-3"><Summary icon={Building2} label="نتائج السجل" value={data?data.totalCount.toLocaleString("ar"):"—"} description="حسب البحث الحالي"/><Summary icon={BriefcaseBusiness} label="حجم الصفحة" value={data?data.items.length.toLocaleString("ar"):"—"} description="سجلات محمّلة من API"/><Summary icon={RefreshCw} label="حالة الاتصال" value={state==="ready"?"متصل":state==="loading"?"جارٍ التحميل":"غير متاح"} description="حالة الطلب الحالي"/></div>
  <Card><CardHeader className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between"><div><CardTitle>المنشآت المسجلة</CardTitle><CardDescription className="mt-1">بحث بالرقم أو الاسم القانوني أو التجاري</CardDescription></div><div className="relative w-full sm:max-w-xs"><Search className="absolute right-3 top-1/2 size-4 -translate-y-1/2 text-muted-foreground"/><input value={search} onChange={e=>{setSearch(e.target.value);setPage(1);}} placeholder="ابحث عن منشأة..." aria-label="البحث عن منشأة" className="h-10 w-full rounded-xl border border-border bg-background pr-9 pl-3 text-xs outline-none focus:border-primary"/></div></CardHeader>
   <CardContent>
    {state==="loading"&&<State icon={RefreshCw} title="جارٍ تحميل السجل" description="يتم جلب البيانات المصرح بها من المنصة."/>}
    {state==="unauthorized"&&<State icon={ShieldAlert} title="يلزم تسجيل الدخول" description="تتطلب هذه الوحدة هوية محلية مفعّلة وصلاحية employers.read. لم يتم تجاوز حماية API."/>}
    {state==="unavailable"&&<State icon={CircleAlert} title="الخدمة غير متاحة" description="تحقق من ضبط PLATFORM_API_BASE_URL وتشغيل خدمة API."/>}
    {state==="error"&&<State icon={CircleAlert} title="تعذر تحميل البيانات" description={message??"حدث خطأ أثناء الاتصال."}/>}
    {state==="ready"&&data?.items.length===0&&<State icon={Building2} title="لا توجد منشآت" description="لا توجد سجلات تطابق معايير البحث الحالية."/>}
    {state==="ready"&&data&&data.items.length>0&&<><div className="overflow-x-auto"><table className="w-full min-w-[720px] text-right text-xs"><thead><tr className="border-b border-border text-[10px] text-muted-foreground"><th className="pb-3 font-medium">المنشأة</th><th className="pb-3 font-medium">رقم صاحب العمل</th><th className="pb-3 font-medium">الاختصاص</th><th className="pb-3 font-medium">المعرّف الرئيسي</th><th className="pb-3 font-medium">الحالة</th><th className="pb-3 font-medium">تاريخ التسجيل</th></tr></thead><tbody>{data.items.map(e=>{const id=e.identifiers.find(x=>x.isPrimary);return <tr key={e.id} className="border-b border-border/60 last:border-0"><td className="py-3"><p className="font-semibold">{e.legalName}</p><p className="mt-1 text-[10px] text-muted-foreground">{e.tradingName||e.entityTypeCode}</p></td><td className="py-3 font-mono text-[11px] tabular-nums">{e.employerNumber}</td><td className="py-3 text-muted-foreground">{e.countryCode} · {e.jurisdictionCode}</td><td className="py-3 text-muted-foreground">{id?<span dir="ltr">{id.identifierTypeCode}: {id.identifierValue}</span>:"—"}</td><td className="py-3"><Badge variant={variants[e.status]}>{labels[e.status]}</Badge></td><td className="py-3 text-muted-foreground">{e.registeredOn??"—"}</td></tr>;})}</tbody></table></div><div className="mt-4 flex items-center justify-between border-t border-border pt-4 text-xs text-muted-foreground"><span>صفحة {data.page.toLocaleString("ar")} من {pages.toLocaleString("ar")} · {data.totalCount.toLocaleString("ar")} نتيجة</span><div className="flex gap-2"><Button size="sm" variant="outline" disabled={page<=1} onClick={()=>setPage(v=>Math.max(1,v-1))}><ChevronRight className="size-4"/>السابق</Button><Button size="sm" variant="outline" disabled={page>=pages} onClick={()=>setPage(v=>Math.min(pages,v+1))}>التالي<ChevronLeft className="size-4"/></Button></div></div></>}
   </CardContent></Card>{message&&<p role="status" className="text-xs text-rose-300">{message}</p>}
 </div>;
}
function Field({label,value,onChange,required,maxLength}:{label:string;value:string;onChange:(value:string)=>void;required?:boolean;maxLength?:number}){return <label className="block space-y-1.5 text-xs font-medium">{label}<input value={value} onChange={e=>onChange(e.target.value)} required={required} maxLength={maxLength} className="h-10 w-full rounded-xl border border-border bg-background px-3 text-sm outline-none transition focus:border-primary"/></label>;}
function Summary({icon:Icon,label,value,description}:{icon:typeof Building2;label:string;value:string;description:string}){return <Card><CardContent className="flex items-center gap-3 p-4"><div className="grid size-10 place-items-center rounded-xl bg-primary/10 text-primary"><Icon className="size-5"/></div><div><p className="text-[11px] text-muted-foreground">{label}</p><p className="mt-1 text-xl font-bold tabular-nums">{value}</p><p className="mt-0.5 text-[10px] text-muted-foreground">{description}</p></div></CardContent></Card>;}
function State({icon:Icon,title,description}:{icon:typeof Building2;title:string;description:string}){return <div className="flex min-h-56 flex-col items-center justify-center px-5 text-center"><div className="grid size-12 place-items-center rounded-2xl bg-secondary text-muted-foreground"><Icon className="size-5"/></div><h3 className="mt-4 text-sm font-semibold">{title}</h3><p className="mt-2 max-w-md text-xs leading-6 text-muted-foreground">{description}</p></div>;}
