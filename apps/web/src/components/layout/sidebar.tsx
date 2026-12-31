"use client";

import Link from "next/link";
import { usePathname } from "next/navigation";
import { useState } from "react";
import { Activity, Banknote, Building2, BriefcaseBusiness, ChevronLeft, ChevronRight, ClipboardList, FileBarChart, FileSliders, FolderKanban, Gauge, Landmark, Settings2, ShieldCheck, Users, Wallet, UserRoundCheck } from "lucide-react";

const sections = [
  { label: "الرئيسية", items: [{ label: "لوحة الأعمال", href: "/", icon: Gauge }] },
  { label: "إدارة المؤسسة", items: [
    { label: "ملف المؤسسة", href: "/institution", icon: Building2 },
    { label: "الهيكل التنظيمي", href: "/organization", icon: FolderKanban },
    { label: "المستخدمون والصلاحيات", href: "/access", icon: ShieldCheck },
  ] },
  { label: "إدارة السجلات", items: [
    { label: "المؤمن عليهم", href: "/insured", icon: Users },
    { label: "أصحاب الأعمال", href: "/employers", icon: BriefcaseBusiness },
    { label: "علاقات العمل والتغطية", href: "/employments", icon: UserRoundCheck },
  ] },
  { label: "العمليات المالية", items: [
    { label: "الاشتراكات والتحصيل", href: "/contributions", icon: Banknote },
    { label: "المنافع والمعاشات", href: "/benefits", icon: Wallet },
  ] },
  { label: "التشغيل والحوكمة", items: [
    { label: "التقارير والمؤشرات", href: "/reports", icon: FileBarChart },
    { label: "سجل التدقيق", href: "/audit", icon: ClipboardList },
    { label: "كتالوج الوحدات", href: "/modules", icon: FileSliders },
    { label: "القواعد واللوائح", href: "/legal-rules", icon: Landmark },
    { label: "سير الإجراءات", href: "/workflows", icon: Activity },
  ] },
];

export function Sidebar() {
  const pathname = usePathname();
  const [collapsed, setCollapsed] = useState(false);
  return (
    <aside className={`hidden min-h-screen shrink-0 border-l border-border bg-sidebar transition-[width] duration-200 lg:flex lg:flex-col ${collapsed ? "w-[76px]" : "w-72"}`}>
      <div className={`flex h-20 items-center gap-3 ${collapsed ? "justify-center px-2" : "px-6"}`}>
        <div className="grid size-10 shrink-0 place-items-center rounded-xl bg-primary text-primary-foreground"><ShieldCheck className="size-5" aria-hidden="true" /></div>
        {!collapsed && <div className="min-w-0"><p className="truncate font-bold tracking-tight text-foreground">التأمينات الاجتماعية</p><p className="mt-0.5 text-xs text-muted-foreground">منصة إدارة المؤسسة</p></div>}
      </div>
      {!collapsed && <div className="px-4 pb-3"><div className="rounded-xl border border-border bg-background/60 px-3 py-2.5"><p className="text-[11px] text-muted-foreground">نمط التثبيت</p><p className="mt-1 flex items-center gap-2 text-sm font-semibold"><span className="size-2 rounded-full bg-emerald-400" />مؤسسة واحدة</p></div></div>}
      <nav aria-label="التنقل الرئيسي" className={`flex-1 space-y-5 py-4 ${collapsed ? "px-2" : "px-4"}`}>
        {sections.map((section) => <section key={section.label} aria-label={section.label}>
          {!collapsed && <h2 className="mb-2 px-3 text-[11px] font-semibold tracking-wide text-muted-foreground">{section.label}</h2>}
          <ul className="space-y-1">{section.items.map(({ label, href, icon: Icon }) => {
            const active = href === "/" ? pathname === "/" : pathname.startsWith(href);
            return <li key={href}><Link href={href} title={collapsed ? label : undefined} aria-label={label} aria-current={active ? "page" : undefined} className={active ? `flex items-center gap-3 rounded-xl bg-primary/12 py-2.5 text-sm font-semibold text-primary ${collapsed ? "justify-center px-2" : "px-3"}` : `flex items-center gap-3 rounded-xl py-2.5 text-sm text-muted-foreground transition-colors hover:bg-muted hover:text-foreground ${collapsed ? "justify-center px-2" : "px-3"}`}><Icon className="size-[18px] shrink-0" aria-hidden="true" />{!collapsed && <span className="truncate">{label}</span>}</Link></li>;
          })}</ul>
        </section>)}
      </nav>
      <div className={`space-y-2 p-3 ${collapsed ? "px-2" : "p-4"}`}>
        <Link href="/settings" title={collapsed ? "إعدادات المنصة" : undefined} className={`flex items-center gap-3 rounded-xl py-3 text-sm text-muted-foreground hover:bg-muted hover:text-foreground ${collapsed ? "justify-center" : "px-3"}`}><Settings2 className="size-[18px] shrink-0" />{!collapsed && "إعدادات المنصة"}</Link>
        <button type="button" onClick={() => setCollapsed((value) => !value)} aria-label={collapsed ? "توسيع القائمة الجانبية" : "طي القائمة الجانبية"} aria-expanded={!collapsed} className="flex min-h-10 w-full items-center justify-center gap-2 rounded-xl border border-border text-xs text-muted-foreground hover:bg-muted hover:text-foreground">{collapsed ? <ChevronLeft className="size-4" /> : <><ChevronRight className="size-4" />طي القائمة</>}</button>
      </div>
    </aside>
  );
}
