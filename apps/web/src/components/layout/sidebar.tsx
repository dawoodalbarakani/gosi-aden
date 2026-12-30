"use client";

import Link from "next/link";
import { usePathname } from "next/navigation";
import { Activity, Banknote, Building2, BriefcaseBusiness, ClipboardList, FileBarChart, FileSliders, FolderKanban, Gauge, Landmark, Settings2, ShieldCheck, Users, Wallet, UserRoundCheck } from "lucide-react";

const sections = [
  { label: "الرئيسية", items: [{ label: "لوحة الأعمال", href: "/", icon: Gauge }] },
  { label: "إدارة المؤسسة", items: [
    { label: "ملف المؤسسة", href: "/institution", icon: Building2 },
    { label: "الهيكل التنظيمي", href: "/organization", icon: FolderKanban },
    { label: "المستخدمون والصلاحيات", href: "/access", icon: Users },
  ] },
  { label: "إدارة السجلات", items: [
    { label: "المؤمن عليهم", href: "/insured", icon: Users },
    { label: "أصحاب الأعمال", href: "/employers", icon: BriefcaseBusiness },
    { label: "علاقات العمل والتغطية", href: "/employments", icon: UserRoundCheck },
    { label: "الفروع ومراكز الخدمة", href: "/branches", icon: Building2 },
  ] },
  { label: "العمليات المالية", items: [
    { label: "الاشتراكات والتحصيل", href: "/contributions", icon: Banknote },
    { label: "المنافع والمعاشات", href: "/benefits", icon: Wallet },
    { label: "طلبات الخدمة", href: "/service-requests", icon: UserRoundCheck },
  ] },
  { label: "التشغيل والحوكمة", items: [
    { label: "التقارير والمؤشرات", href: "/reports", icon: FileBarChart },
    { label: "سجل التدقيق", href: "/audit", icon: ShieldCheck },
    { label: "كتالوج الوحدات", href: "/modules", icon: ClipboardList },
    { label: "حزم الإعدادات", href: "/configuration", icon: FileSliders },
    { label: "القواعد واللوائح", href: "/legal-rules", icon: Landmark },
    { label: "سير الإجراءات", href: "/workflows", icon: Activity },
  ] },
];

export function Sidebar() {
  const pathname = usePathname();
  return (
    <aside className="hidden min-h-screen w-72 shrink-0 border-l border-border bg-sidebar lg:flex lg:flex-col">
      <div className="flex h-20 items-center gap-3 px-6">
        <div className="grid size-10 place-items-center rounded-xl bg-primary text-primary-foreground"><ShieldCheck className="size-5" aria-hidden="true" /></div>
        <div><p className="font-bold tracking-tight text-foreground">التأمينات الاجتماعية</p><p className="mt-0.5 text-xs text-muted-foreground">منصة إدارة المؤسسة</p></div>
      </div>
      <div className="px-4 pb-3">
        <div className="rounded-xl border border-border bg-background/60 px-3 py-2.5">
          <p className="text-[11px] text-muted-foreground">نمط التثبيت</p>
          <p className="mt-1 flex items-center gap-2 text-sm font-semibold"><span className="size-2 rounded-full bg-amber-400" />مؤسسة واحدة</p>
        </div>
      </div>
      <nav aria-label="التنقل الرئيسي" className="flex-1 space-y-6 px-4 py-4">
        {sections.map((section) => (
          <section key={section.label} aria-label={section.label}>
            <h2 className="mb-2 px-3 text-[11px] font-semibold tracking-wide text-muted-foreground">{section.label}</h2>
            <ul className="space-y-1">
              {section.items.map(({ label, href, icon: Icon }) => {
                const active = href === "/" ? pathname === "/" : pathname.startsWith(href);
                return <li key={href}><Link href={href} aria-current={active ? "page" : undefined} className={active ? "flex items-center gap-3 rounded-xl bg-primary/12 px-3 py-2.5 text-sm font-semibold text-primary" : "flex items-center gap-3 rounded-xl px-3 py-2.5 text-sm text-muted-foreground transition-colors hover:bg-muted hover:text-foreground"}><Icon className="size-[18px]" aria-hidden="true" />{label}</Link></li>;
              })}
            </ul>
          </section>
        ))}
      </nav>
      <div className="p-4"><Link href="/settings" className="flex items-center gap-3 rounded-xl px-3 py-3 text-sm text-muted-foreground hover:bg-muted hover:text-foreground"><Settings2 className="size-[18px]" aria-hidden="true" />إعدادات المنصة</Link></div>
    </aside>
  );
}
