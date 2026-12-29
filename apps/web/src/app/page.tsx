import { ArrowLeft, ArrowUpLeft, Building2, CheckCircle2, CircleDashed, FileCheck2, Layers3, ShieldAlert, Users } from "lucide-react";
import { Badge } from "@/components/ui/badge";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";
import { Separator } from "@/components/ui/separator";

const setupSteps = [
  { title: "تعريف المؤسسة", description: "الاسم الرسمي والاختصاص والهوية المؤسسية", state: "بانتظار التهيئة" },
  { title: "اللغة والتقويم والعملات", description: "إعدادات العرض والتواريخ والسياسات النقدية", state: "بانتظار التهيئة" },
  { title: "الهيكل التنظيمي", description: "الفروع والإدارات ومراكز الخدمة", state: "بانتظار التهيئة" },
  { title: "حزم القواعد واللوائح", description: "مصادر قانونية وإصدارات مؤرخة وموافقات", state: "يتطلب اعتماداً" },
];

const modules = [
  { name: "سجل المؤمن عليهم", description: "بيانات التسجيل والاشتراكات التأمينية", icon: Users },
  { name: "سجل أصحاب الأعمال", description: "تسجيل المنشآت وإدارة ملفات أصحاب العمل", icon: Building2 },
  { name: "إدارة الاشتراكات", description: "دورات الاشتراك والتسويات والتحصيل", icon: Layers3 },
  { name: "المنافع والمعاشات", description: "طلبات الاستحقاق والتسويات والمراجعة", icon: FileCheck2 },
];

const indicators = [
  { label: "حالة المؤسسة", value: "غير مهيأة", detail: "بانتظار ملف المؤسسة", icon: Building2 },
  { label: "الإعدادات المعتمدة", value: "—", detail: "لا توجد بيانات تشغيلية", icon: FileCheck2 },
  { label: "الوحدات التنظيمية", value: "—", detail: "تُعرض بعد التهيئة", icon: Layers3 },
  { label: "الوحدات المفعّلة", value: "—", detail: "تتطلب خطة تفعيل", icon: ShieldAlert },
];

export default function HomePage() {
  return (
    <div className="space-y-7">
      <section className="relative overflow-hidden rounded-[28px] border border-primary/20 bg-[linear-gradient(115deg,rgba(12,34,49,0.98),rgba(13,66,74,0.94))] p-6 sm:p-8">
        <div aria-hidden="true" className="absolute -left-16 -top-24 size-64 rounded-full border border-white/10" />
        <div aria-hidden="true" className="absolute -left-4 -top-12 size-40 rounded-full border border-white/10" />
        <div className="relative max-w-3xl">
          <Badge variant="info" className="border-white/15 bg-white/10 text-teal-100">مرحلة التأسيس</Badge>
          <h2 className="mt-5 text-2xl font-bold leading-tight tracking-tight text-white sm:text-3xl">تهيئة مؤسسة التأمينات،<br className="hidden sm:block" /> من مكان واحد.</h2>
          <p className="mt-3 max-w-2xl text-sm leading-7 text-slate-300">ابدأ بتعريف المؤسسة وضبط الاختصاص والقواعد والهيكل التنظيمي. تُفعّل الوحدات بعد اكتمال التحقق والموافقات المطلوبة.</p>
          <div className="mt-6 flex flex-wrap gap-3">
            <a href="#setup-steps" className="inline-flex h-11 items-center justify-center gap-2 rounded-xl bg-teal-400 px-4 text-sm font-semibold text-slate-950 transition-colors hover:bg-teal-300 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-teal-200 focus-visible:ring-offset-2 focus-visible:ring-offset-slate-950">عرض خطوات التأسيس <ArrowLeft className="size-4" /></a>
            <a href="#modules" className="inline-flex h-11 items-center justify-center rounded-xl border border-white/20 px-4 text-sm font-semibold text-white transition-colors hover:bg-white/10 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-white focus-visible:ring-offset-2 focus-visible:ring-offset-slate-950">استعراض الوحدات</a>
          </div>
        </div>
        <div className="relative mt-8 flex flex-wrap gap-2 text-xs text-slate-300 sm:absolute sm:bottom-7 sm:left-8 sm:mt-0">
          <span className="rounded-full border border-white/15 px-3 py-1.5">تثبيت مستقل</span>
          <span className="rounded-full border border-white/15 px-3 py-1.5">قواعد قابلة للتهيئة</span>
          <span className="rounded-full border border-white/15 px-3 py-1.5">عربي / English</span>
        </div>
      </section>

      <section aria-labelledby="indicators-heading">
        <div className="mb-4 flex items-end justify-between gap-3">
          <div><h2 id="indicators-heading" className="text-base font-bold">مؤشرات التهيئة</h2><p className="mt-1 text-xs text-muted-foreground">تظهر القيم الفعلية بعد ربط الواجهة بخدمات المنصة.</p></div>
          <Badge variant="warning">بيانات غير متصلة</Badge>
        </div>
        <div className="grid gap-3 sm:grid-cols-2 xl:grid-cols-4">
          {indicators.map(({ label, value, detail, icon: Icon }) => (
            <Card key={label}><CardContent className="flex items-start justify-between gap-3 p-5">
              <div><p className="text-xs font-medium text-muted-foreground">{label}</p><p className="mt-3 text-xl font-bold tracking-tight">{value}</p><p className="mt-1 text-xs text-muted-foreground">{detail}</p></div>
              <div className="grid size-10 place-items-center rounded-xl bg-primary/10 text-primary"><Icon className="size-[18px]" aria-hidden="true" /></div>
            </CardContent></Card>
          ))}
        </div>
      </section>

      <div className="grid gap-5 xl:grid-cols-[1.2fr_0.8fr]">
        <Card id="setup-steps">
          <CardHeader className="flex-row items-center justify-between">
            <div><CardTitle>خطوات التأسيس</CardTitle><CardDescription>المسار المقترح قبل بدء التشغيل المؤسسي</CardDescription></div>
            <Badge variant="neutral">4 خطوات أساسية</Badge>
          </CardHeader>
          <CardContent><div className="space-y-1">
            {setupSteps.map((step, index) => (
              <div key={step.title}>
                <div className="flex items-start gap-3 rounded-xl px-2 py-3">
                  <div className="mt-0.5 grid size-8 shrink-0 place-items-center rounded-full border border-border bg-muted text-xs font-semibold text-muted-foreground">{String(index + 1).padStart(2, "0")}</div>
                  <div className="min-w-0 flex-1"><p className="text-sm font-semibold">{step.title}</p><p className="mt-1 text-xs leading-5 text-muted-foreground">{step.description}</p></div>
                  <Badge variant={step.state === "يتطلب اعتماداً" ? "warning" : "neutral"}>{step.state}</Badge>
                </div>
                {index < setupSteps.length - 1 && <Separator className="mr-11 w-[calc(100%-2.75rem)] opacity-60" />}
              </div>
            ))}
          </div></CardContent>
        </Card>

        <Card>
          <CardHeader><CardTitle>ضوابط التهيئة</CardTitle><CardDescription>حواجز السلامة قبل تفعيل الوظائف الحساسة</CardDescription></CardHeader>
          <CardContent className="space-y-4">
            <div className="flex gap-3"><div className="grid size-9 shrink-0 place-items-center rounded-xl bg-emerald-500/10 text-emerald-300"><CheckCircle2 className="size-4" /></div><div><p className="text-sm font-semibold">فصل بيانات كل مؤسسة</p><p className="mt-1 text-xs leading-5 text-muted-foreground">كل تثبيت مستقل بقاعدة بيانات وهوية وإعدادات منفصلة.</p></div></div>
            <div className="flex gap-3"><div className="grid size-9 shrink-0 place-items-center rounded-xl bg-amber-500/10 text-amber-300"><ShieldAlert className="size-4" /></div><div><p className="text-sm font-semibold">اعتماد القواعد القانونية</p><p className="mt-1 text-xs leading-5 text-muted-foreground">لا تُفعّل الحسابات قبل توثيق المصدر والتحقق والموافقة.</p></div></div>
            <div className="flex gap-3"><div className="grid size-9 shrink-0 place-items-center rounded-xl bg-sky-500/10 text-sky-300"><CircleDashed className="size-4" /></div><div><p className="text-sm font-semibold">تفعيل الوحدات تدريجياً</p><p className="mt-1 text-xs leading-5 text-muted-foreground">يُتحقق من الاعتماديات وخطة الترحيل قبل التفعيل.</p></div></div>
          </CardContent>
        </Card>
      </div>

      <section id="modules" aria-labelledby="modules-heading">
        <div className="mb-4 flex items-end justify-between">
          <div><h2 id="modules-heading" className="text-base font-bold">كتالوج الوحدات</h2><p className="mt-1 text-xs text-muted-foreground">كتالوج أولي قابل للتخصيص وفق نطاق المؤسسة.</p></div>
          <span className="flex items-center gap-1 text-xs font-semibold text-primary">إدارة الوحدات <ArrowUpLeft className="size-3.5" /></span>
        </div>
        <div className="grid gap-3 sm:grid-cols-2 xl:grid-cols-4">
          {modules.map(({ name, description, icon: Icon }) => (
            <Card key={name} className="transition-colors hover:border-primary/35"><CardContent className="p-5">
              <div className="flex items-center justify-between"><div className="grid size-10 place-items-center rounded-xl bg-secondary text-secondary-foreground"><Icon className="size-[18px]" /></div><Badge variant="neutral">غير مفعّل</Badge></div>
              <h3 className="mt-4 text-sm font-semibold">{name}</h3><p className="mt-1 min-h-10 text-xs leading-5 text-muted-foreground">{description}</p>
            </CardContent></Card>
          ))}
        </div>
      </section>
      <p className="text-center text-[11px] text-muted-foreground">هذه شاشة معاينة تصميمية ببيانات توضيحية؛ لا تمثل حالة مؤسسة فعلية أو بيانات تشغيلية.</p>
    </div>
  );
}
