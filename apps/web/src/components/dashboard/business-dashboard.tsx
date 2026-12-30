"use client";

import Link from "next/link";
import { useEffect, useMemo, useState } from "react";
import {
  Activity, ArrowDownLeft, ArrowLeft, ArrowUpLeft, ArrowUpRight, BadgeCheck,
  Banknote, Bell, BriefcaseBusiness, CalendarDays,
  CircleAlert, Clock3, Download, FileText, Filter, Landmark, MoreHorizontal,
  Plus, Search, ShieldCheck, Users, Wallet, X,
} from "lucide-react";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";

type Period = "7d" | "30d" | "90d";

const periods: { value: Period; label: string }[] = [
  { value: "7d", label: "آخر 7 أيام" },
  { value: "30d", label: "آخر 30 يوماً" },
  { value: "90d", label: "آخر 90 يوماً" },
];

const series: Record<Period, { labels: string[]; contributions: number[]; claims: number[] }> = {
  "7d": { labels: ["الأحد", "الإثنين", "الثلاثاء", "الأربعاء", "الخميس", "الجمعة", "السبت"], contributions: [42, 56, 48, 71, 63, 82, 76], claims: [24, 31, 28, 36, 32, 42, 38] },
  "30d": { labels: ["1–5", "6–10", "11–15", "16–20", "21–25", "26–30"], contributions: [36, 48, 43, 68, 57, 82], claims: [22, 29, 25, 38, 33, 43] },
  "90d": { labels: ["أكتوبر", "نوفمبر", "ديسمبر"], contributions: [49, 64, 82], claims: [31, 36, 43] },
};

const tasks = [
  { id: "T-2048", title: "مراجعة طلب معاش تقاعدي", category: "المنافع والمعاشات", owner: "فريق الاستحقاقات", due: "اليوم، 11:30 ص", priority: "عالية", status: "بانتظار المراجعة" },
  { id: "T-2047", title: "مطابقة كشف اشتراكات منشأة", category: "الاشتراكات والتحصيل", owner: "إدارة الحسابات", due: "اليوم، 01:00 م", priority: "متوسطة", status: "قيد المعالجة" },
  { id: "T-2046", title: "استكمال وثائق تسجيل مؤمن عليه", category: "التسجيل", owner: "مركز الخدمة", due: "غداً، 09:00 ص", priority: "متوسطة", status: "مستندات ناقصة" },
  { id: "T-2045", title: "اعتماد تحديث بيانات صاحب عمل", category: "أصحاب الأعمال", owner: "إدارة التسجيل", due: "غداً، 12:00 م", priority: "منخفضة", status: "بانتظار الاعتماد" },
];

const activities = [
  { icon: Users, title: "تسجيل مؤمن عليه جديد", detail: "مركز الخدمة الرئيسي · رقم الطلب SI-10482", time: "منذ 12 دقيقة", tone: "teal" },
  { icon: Banknote, title: "استلام دفعة اشتراكات", detail: "إدارة التحصيل · مرجع PAY-2081", time: "منذ 38 دقيقة", tone: "blue" },
  { icon: BadgeCheck, title: "اعتماد طلب تحديث منشأة", detail: "إدارة أصحاب الأعمال · EMP-00941", time: "منذ ساعة", tone: "violet" },
  { icon: FileText, title: "إحالة ملف استحقاق للمراجعة", detail: "إدارة المنافع · BEN-00127", time: "منذ ساعتين", tone: "amber" },
];

const quickActions = [
  { label: "تسجيل مؤمن عليه", description: "فتح ملف تأميني جديد", icon: Users, href: "/insured" },
  { label: "تسجيل صاحب عمل", description: "إضافة منشأة إلى السجل", icon: BriefcaseBusiness, href: "/employers" },
  { label: "تسجيل دفعة", description: "إثبات دفعة اشتراكات", icon: Wallet, href: "/contributions" },
  { label: "طلب منفعة", description: "بدء معاملة استحقاق", icon: FileText, href: "/benefits" },
];

function Trend({ value, positive = true }: { value: string; positive?: boolean }) {
  return <span className={positive ? "inline-flex items-center gap-1 text-xs font-semibold text-emerald-400" : "inline-flex items-center gap-1 text-xs font-semibold text-amber-400"}>{positive ? <ArrowUpRight className="size-3.5" /> : <ArrowDownLeft className="size-3.5" />}{value}</span>;
}

function MetricCard({ title, value, unit, note, trend, icon: Icon, accent, positive }: {
  title: string; value: string; unit: string; note: string; trend: string; icon: typeof Users; accent: string; positive?: boolean;
}) {
  return (
    <Card className="group relative overflow-hidden transition-all duration-200 hover:-translate-y-0.5 hover:border-primary/30">
      <CardContent className="p-4 sm:p-5">
        <div className="flex items-start justify-between gap-3">
          <div className={`grid size-10 place-items-center rounded-xl ${accent}`}><Icon className="size-[19px]" /></div>
          <span aria-hidden="true" className="rounded-lg p-1.5 text-muted-foreground opacity-70"><MoreHorizontal className="size-4" /></span>
        </div>
        <p className="mt-4 text-xs font-medium text-muted-foreground">{title}</p>
        <div className="mt-1 flex flex-wrap items-baseline gap-1.5">
          <span className="text-[clamp(1.55rem,3vw,2rem)] font-bold tracking-tight tabular-nums">{value}</span>
          <span className="text-[11px] text-muted-foreground">{unit}</span>
        </div>
        <div className="mt-3 flex items-center justify-between gap-2 border-t border-border/70 pt-3">
          <Trend value={trend} positive={positive} />
          <span className="text-[10px] text-muted-foreground">{note}</span>
        </div>
      </CardContent>
    </Card>
  );
}

function ContributionsChart({ period }: { period: Period }) {
  const data = series[period];
  const width = 640;
  const height = 210;
  const max = 100;
  const x = (index: number) => 20 + (index * (width - 40)) / Math.max(data.labels.length - 1, 1);
  const y = (value: number) => height - 18 - (value / max) * (height - 40);
  const line = (values: number[]) => values.map((value, index) => `${index === 0 ? "M" : "L"} ${x(index)} ${y(value)}`).join(" ");
  const area = `${line(data.contributions)} L ${x(data.labels.length - 1)} ${height - 18} L ${x(0)} ${height - 18} Z`;
  return (
    <div className="mt-4">
      <div className="flex flex-wrap items-center gap-4 text-[11px]">
        <span className="flex items-center gap-2 text-muted-foreground"><i className="size-2 rounded-full bg-primary" />الاشتراكات المحصلة</span>
        <span className="flex items-center gap-2 text-muted-foreground"><i className="size-2 rounded-full bg-sky-400" />المنافع المصروفة</span>
        <span className="mr-auto text-[10px] text-muted-foreground">مؤشر نسبي توضيحي</span>
      </div>
      <svg role="img" aria-label="مخطط اتجاهات الاشتراكات والمنافع" viewBox={`0 0 ${width} ${height}`} className="mt-3 h-[190px] w-full overflow-visible">
        {[0, 25, 50, 75, 100].map((tick) => <g key={tick}><line x1="20" x2={width - 20} y1={y(tick)} y2={y(tick)} stroke="currentColor" opacity=".09" strokeDasharray="3 5" /><text x="2" y={y(tick) + 3} fill="currentColor" opacity=".42" fontSize="9">{tick}</text></g>)}
        <path d={area} fill="url(#contribution-fill)" />
        <defs><linearGradient id="contribution-fill" x1="0" x2="0" y1="0" y2="1"><stop offset="0%" stopColor="#45c6b0" stopOpacity=".24" /><stop offset="100%" stopColor="#45c6b0" stopOpacity="0" /></linearGradient></defs>
        <path d={line(data.contributions)} fill="none" stroke="#45c6b0" strokeWidth="3" strokeLinecap="round" strokeLinejoin="round" />
        <path d={line(data.claims)} fill="none" stroke="#38a5d8" strokeWidth="2.5" strokeLinecap="round" strokeLinejoin="round" strokeDasharray="5 5" />
        {data.labels.map((label, index) => <g key={label}><circle cx={x(index)} cy={y(data.contributions[index])} r="3.5" fill="#45c6b0" stroke="#111d25" strokeWidth="2" /><text x={x(index)} y={height - 1} textAnchor="middle" fill="currentColor" opacity=".55" fontSize="10">{label}</text></g>)}
      </svg>
    </div>
  );
}

function exportTasksCsv() {
  const rows = [["رقم المهمة", "المهمة", "الوحدة", "المسؤول", "موعد الاستحقاق", "الأولوية", "الحالة"], ...tasks.map((task) => [task.id, task.title, task.category, task.owner, task.due, task.priority, task.status])];
  const csv = "\uFEFF" + rows.map((row) => row.map((cell) => `"${cell.replaceAll('"', '""')}"`).join(",")).join("\r\n");
  const url = URL.createObjectURL(new Blob([csv], { type: "text/csv;charset=utf-8" }));
  const anchor = document.createElement("a");
  anchor.href = url;
  anchor.download = "social-insurance-tasks-demo.csv";
  anchor.click();
  URL.revokeObjectURL(url);
}

export function BusinessDashboard() {
  const [period, setPeriod] = useState<Period>("30d");
  const [todayLabel, setTodayLabel] = useState("تاريخ اليوم");
  useEffect(() => {
    setTodayLabel(new Intl.DateTimeFormat("ar", { calendar: "gregory", dateStyle: "full" }).format(new Date()));
  }, []);
  const [query, setQuery] = useState("");
  const [showAllActivity, setShowAllActivity] = useState(false);
  const [notice, setNotice] = useState<string | null>(null);
  const filteredTasks = useMemo(() => tasks.filter((task) => [task.id, task.title, task.category, task.owner, task.status].join(" ").toLowerCase().includes(query.toLowerCase().trim())), [query]);
  const shownActivities = showAllActivity ? activities : activities.slice(0, 3);

  return (
    <div className="space-y-6 pb-8">
      <div className="flex flex-col justify-between gap-4 sm:flex-row sm:items-end">
        <div>
          <div className="flex items-center gap-2 text-xs text-muted-foreground"><span>الرئيسية</span><span>/</span><span className="text-foreground">نظرة عامة</span></div>
          <h1 className="mt-2 text-2xl font-bold tracking-tight sm:text-[28px]">مرحباً بك في لوحة الأعمال</h1>
          <p className="mt-1.5 text-sm text-muted-foreground">نظرة تشغيلية موحدة على أداء مؤسسة التأمينات الاجتماعية.</p>
        </div>
        <div className="flex flex-wrap items-center gap-2">
          <div className="flex h-10 items-center gap-2 rounded-xl border border-border bg-card px-3 text-xs text-muted-foreground"><CalendarDays className="size-4" />{todayLabel}</div>
          <Button size="sm" onClick={() => setNotice("لا توجد خدمة API تشغيلية متصلة بعد. البيانات الحالية توضيحية.")}><Plus className="size-4" />إجراء جديد</Button>
        </div>
      </div>

      <div className="flex flex-wrap items-center justify-between gap-3 rounded-2xl border border-amber-500/20 bg-amber-500/[0.06] px-4 py-3">
        <div className="flex items-center gap-3"><div className="grid size-8 shrink-0 place-items-center rounded-lg bg-amber-500/10 text-amber-300"><CircleAlert className="size-4" /></div><div><p className="text-xs font-semibold text-amber-200">وضع العرض التجريبي</p><p className="mt-0.5 text-[11px] text-muted-foreground">الأرقام والسجلات أدناه بيانات اصطناعية لتصميم الواجهة وليست بيانات مؤسسة فعلية.</p></div></div>
        <Badge variant="warning">غير متصل بـ API</Badge>
      </div>

      <section aria-label="المؤشرات الرئيسية" className="grid gap-3 sm:grid-cols-2 xl:grid-cols-4">
        <MetricCard title="المؤمن عليهم النشطون" value="128,450" unit="ملفاً" note="مقارنة بالفترة السابقة" trend="+4.8%" icon={Users} accent="bg-teal-500/10 text-teal-300" />
        <MetricCard title="أصحاب الأعمال المسجلون" value="8,642" unit="منشأة" note="مقارنة بالفترة السابقة" trend="+2.1%" icon={BriefcaseBusiness} accent="bg-sky-500/10 text-sky-300" />
        <MetricCard title="الاشتراكات المحصلة" value="2.84" unit="مليار · عملة المؤسسة" note="مقارنة بالفترة السابقة" trend="+8.6%" icon={Banknote} accent="bg-violet-500/10 text-violet-300" />
        <MetricCard title="المعاشات قيد الصرف" value="24,180" unit="مستفيداً" note="مقارنة بالفترة السابقة" trend="-0.6%" positive={false} icon={Landmark} accent="bg-amber-500/10 text-amber-300" />
      </section>

      <div className="grid gap-5 xl:grid-cols-[minmax(0,1.65fr)_minmax(290px,0.85fr)]">
        <Card>
          <CardHeader className="flex-row flex-wrap items-start justify-between gap-3">
            <div><CardTitle>الأداء المالي والتشغيلي</CardTitle><CardDescription className="mt-1">اتجاهات التحصيل والمنافع عبر الزمن</CardDescription></div>
            <div className="flex rounded-xl border border-border bg-background p-1" aria-label="الفترة الزمنية">
              {periods.map((item) => <button key={item.value} onClick={() => setPeriod(item.value)} aria-pressed={period === item.value} className={period === item.value ? "rounded-lg bg-primary px-3 py-1.5 text-[11px] font-semibold text-primary-foreground" : "rounded-lg px-3 py-1.5 text-[11px] text-muted-foreground transition hover:text-foreground"}>{item.label}</button>)}
            </div>
          </CardHeader>
          <CardContent><ContributionsChart period={period} /><div className="mt-2 flex flex-wrap gap-6 border-t border-border pt-4"><div><p className="text-[10px] text-muted-foreground">إجمالي التحصيل للفترة</p><p className="mt-1 text-lg font-bold tabular-nums">842.6 <span className="text-xs font-normal text-muted-foreground">مليون · عملة المؤسسة</span></p></div><div><p className="text-[10px] text-muted-foreground">إجمالي المنافع للفترة</p><p className="mt-1 text-lg font-bold tabular-nums">316.2 <span className="text-xs font-normal text-muted-foreground">مليون · عملة المؤسسة</span></p></div><div className="mr-auto self-end"><Trend value="+8.6%" /><span className="mr-1 text-[10px] text-muted-foreground">عن الفترة السابقة</span></div></div></CardContent>
        </Card>

        <Card>
          <CardHeader className="flex-row items-center justify-between"><div><CardTitle>ملخص المعاملات</CardTitle><CardDescription className="mt-1">حالة الطلبات في مسارات العمل</CardDescription></div><Activity className="size-4 text-muted-foreground" /></CardHeader>
          <CardContent className="space-y-5">
            <div><div className="mb-2 flex items-center justify-between text-xs"><span className="text-muted-foreground">طلبات قيد المعالجة</span><strong className="tabular-nums">1,284</strong></div><div className="h-2 overflow-hidden rounded-full bg-muted"><div className="h-full w-[68%] rounded-full bg-primary" /></div></div>
            <div><div className="mb-2 flex items-center justify-between text-xs"><span className="text-muted-foreground">بانتظار الاعتماد</span><strong className="tabular-nums">342</strong></div><div className="h-2 overflow-hidden rounded-full bg-muted"><div className="h-full w-[28%] rounded-full bg-amber-400" /></div></div>
            <div><div className="mb-2 flex items-center justify-between text-xs"><span className="text-muted-foreground">تجاوزت SLA</span><strong className="tabular-nums text-rose-300">28</strong></div><div className="h-2 overflow-hidden rounded-full bg-muted"><div className="h-full w-[9%] rounded-full bg-rose-400" /></div></div>
            <div className="rounded-xl border border-border bg-background/70 p-3"><div className="flex items-center gap-2 text-xs font-semibold"><Clock3 className="size-4 text-amber-300" />متوسط زمن الإنجاز</div><p className="mt-2 text-2xl font-bold tabular-nums">2.4 <span className="text-xs font-normal text-muted-foreground">يوم عمل</span></p><p className="mt-1 text-[10px] text-muted-foreground">مؤشر توضيحي لأغراض تصميم لوحة المتابعة</p></div>
          </CardContent>
        </Card>
      </div>

      <div className="grid gap-5 xl:grid-cols-[minmax(0,1.35fr)_minmax(300px,0.65fr)]">
        <Card>
          <CardHeader className="flex-row flex-wrap items-center justify-between gap-3">
            <div><CardTitle>المهام والإجراءات المطلوبة</CardTitle><CardDescription className="mt-1">قائمة عمل الفرق ومواعيد الاستحقاق</CardDescription></div>
            <Button variant="outline" size="sm" onClick={exportTasksCsv}><Download className="size-3.5" />تصدير CSV</Button>
          </CardHeader>
          <CardContent>
            <div className="mb-3 flex flex-wrap gap-2">
              <div className="relative min-w-[180px] flex-1"><Search className="absolute right-3 top-1/2 size-4 -translate-y-1/2 text-muted-foreground" /><input value={query} onChange={(event) => setQuery(event.target.value)} placeholder="ابحث في المهام..." aria-label="البحث في المهام" className="h-9 w-full rounded-xl border border-border bg-background pr-9 pl-3 text-xs outline-none transition placeholder:text-muted-foreground focus:border-primary" /></div>
              <Button variant="outline" size="sm" onClick={() => setQuery("")}><Filter className="size-3.5" />مسح التصفية</Button>
            </div>
            <div className="overflow-x-auto">
              <table className="w-full min-w-[620px] text-right text-xs">
                <thead><tr className="border-b border-border text-[10px] text-muted-foreground"><th className="pb-3 font-medium">المهمة</th><th className="pb-3 font-medium">المسؤول</th><th className="pb-3 font-medium">موعد الاستحقاق</th><th className="pb-3 font-medium">الأولوية</th><th className="pb-3 font-medium">الحالة</th></tr></thead>
                <tbody>{filteredTasks.map((task) => <tr key={task.id} className="border-b border-border/60 last:border-0"><td className="py-3 pl-3"><p className="font-semibold">{task.title}</p><p className="mt-1 text-[10px] text-muted-foreground">{task.id} · {task.category}</p></td><td className="py-3 text-muted-foreground">{task.owner}</td><td className="py-3 text-muted-foreground">{task.due}</td><td className="py-3"><Badge variant={task.priority === "عالية" ? "warning" : task.priority === "متوسطة" ? "info" : "neutral"}>{task.priority}</Badge></td><td className="py-3"><span className="inline-flex items-center gap-1.5 text-[10px] text-muted-foreground"><i className={task.status === "قيد المعالجة" ? "size-1.5 rounded-full bg-sky-400" : "size-1.5 rounded-full bg-amber-400"} />{task.status}</span></td></tr>)}</tbody>
              </table>
              {filteredTasks.length === 0 && <p className="py-8 text-center text-xs text-muted-foreground">لا توجد مهام تطابق عبارة البحث.</p>}
            </div>
            <div className="mt-3 flex items-center justify-between border-t border-border pt-3 text-[10px] text-muted-foreground"><span>عرض {filteredTasks.length} من {tasks.length} مهام توضيحية</span><Link href="/workflows" className="inline-flex items-center gap-1 font-semibold text-primary">فتح مركز الإجراءات <ArrowLeft className="size-3" /></Link></div>
          </CardContent>
        </Card>

        <Card>
          <CardHeader className="flex-row items-center justify-between"><div><CardTitle>آخر النشاطات</CardTitle><CardDescription className="mt-1">سجل الأحداث على المنصة</CardDescription></div><Bell className="size-4 text-muted-foreground" /></CardHeader>
          <CardContent>
            <div className="space-y-4">
              {shownActivities.map(({ icon: Icon, title, detail, time, tone }) => <div key={title} className="relative flex gap-3"><div className={`relative z-10 grid size-9 shrink-0 place-items-center rounded-xl ${tone === "teal" ? "bg-teal-500/10 text-teal-300" : tone === "blue" ? "bg-sky-500/10 text-sky-300" : tone === "violet" ? "bg-violet-500/10 text-violet-300" : "bg-amber-500/10 text-amber-300"}`}><Icon className="size-4" /></div><div className="min-w-0 flex-1 border-b border-border/60 pb-4 last:border-0"><p className="text-xs font-semibold">{title}</p><p className="mt-1 truncate text-[10px] text-muted-foreground">{detail}</p><p className="mt-2 text-[10px] text-muted-foreground">{time}</p></div></div>)}
            </div>
            <button onClick={() => setShowAllActivity((value) => !value)} className="mt-2 inline-flex items-center gap-1 text-xs font-semibold text-primary">{showAllActivity ? "عرض أقل" : "عرض جميع النشاطات"}<ArrowLeft className="size-3.5" /></button>
          </CardContent>
        </Card>
      </div>

      <section>
        <div className="mb-3 flex items-center justify-between"><div><h2 className="text-sm font-bold">الوصول السريع</h2><p className="mt-1 text-xs text-muted-foreground">المهام الأكثر استخداماً في العمل اليومي</p></div><Badge variant="neutral">مسارات واجهة أولية</Badge></div>
        <div className="grid gap-3 sm:grid-cols-2 xl:grid-cols-4">
          {quickActions.map(({ label, description, icon: Icon, href }) => <Link key={href} href={href} className="group flex items-center gap-3 rounded-2xl border border-border bg-card p-4 transition-all hover:-translate-y-0.5 hover:border-primary/40 hover:bg-accent/40"><div className="grid size-10 shrink-0 place-items-center rounded-xl bg-secondary text-primary transition-colors group-hover:bg-primary group-hover:text-primary-foreground"><Icon className="size-[18px]" /></div><div className="min-w-0 flex-1"><p className="text-xs font-semibold">{label}</p><p className="mt-1 text-[10px] text-muted-foreground">{description}</p></div><ArrowUpLeft className="size-4 text-muted-foreground transition group-hover:-translate-x-0.5 group-hover:-translate-y-0.5 group-hover:text-primary" /></Link>)}
        </div>
      </section>

      {notice && <div role="status" className="fixed bottom-24 left-4 z-50 flex max-w-sm items-start gap-3 rounded-xl border border-border bg-card p-4 text-xs shadow-2xl lg:bottom-6"><ShieldCheck className="size-4 shrink-0 text-primary" /><p className="flex-1 leading-5">{notice}</p><button onClick={() => setNotice(null)} aria-label="إغلاق التنبيه"><X className="size-4 text-muted-foreground" /></button></div>}
      <p className="text-center text-[10px] text-muted-foreground">واجهة لوحة الأعمال · بيانات اصطناعية للمعاينة فقط · لا تُستخدم لاتخاذ قرارات مالية أو استحقاقية.</p>
    </div>
  );
}
