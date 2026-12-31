"use client";

import Link from "next/link";
import { usePathname } from "next/navigation";
import { useEffect, useState } from "react";
import { Activity, Banknote, Building2, BriefcaseBusiness, FileBarChart, FileSliders, FolderTree, Gauge, Menu, ShieldCheck, Users, Wallet, X } from "lucide-react";

const items = [
  { href: "/", label: "الرئيسية", icon: Gauge },
  { href: "/organization", label: "الهيكل", icon: FolderTree },
  { href: "/access", label: "الصلاحيات", icon: ShieldCheck },
  { href: "/insured", label: "المؤمن عليهم", icon: Users },
  { href: "/employers", label: "أصحاب الأعمال", icon: BriefcaseBusiness },
];
const allItems = [
  ...items,
  { href: "/institution", label: "ملف المؤسسة", icon: Building2 },
  { href: "/employments", label: "علاقات العمل", icon: Activity },
  { href: "/contributions", label: "الاشتراكات والتحصيل", icon: Banknote },
  { href: "/benefits", label: "المنافع والمعاشات", icon: Wallet },
  { href: "/reports", label: "التقارير والمؤشرات", icon: FileBarChart },
  { href: "/configuration", label: "الإعدادات", icon: FileSliders },
];

export function MobileNav() {
  const pathname = usePathname();
  const [open, setOpen] = useState(false);
  useEffect(() => { setOpen(false); }, [pathname]);
  useEffect(() => {
    if (!open) return;
    const closeOnEscape = (event: KeyboardEvent) => { if (event.key === "Escape") setOpen(false); };
    window.addEventListener("keydown", closeOnEscape);
    return () => window.removeEventListener("keydown", closeOnEscape);
  }, [open]);
  return <>
    <nav aria-label="التنقل السريع" className="fixed inset-x-0 bottom-0 z-30 grid grid-cols-5 border-t border-border bg-sidebar/95 px-2 pb-[max(env(safe-area-inset-bottom),0.5rem)] pt-2 backdrop-blur-xl lg:hidden">
      {items.map(({ href, label, icon: Icon }) => {
        const active = href === "/" ? pathname === "/" : pathname.startsWith(href);
        return <Link key={href} href={href} aria-current={active ? "page" : undefined} className={active ? "flex min-h-12 flex-col items-center justify-center gap-1 rounded-lg text-[10px] font-semibold text-primary" : "flex min-h-12 flex-col items-center justify-center gap-1 rounded-lg text-[10px] font-medium text-muted-foreground hover:text-primary"}><Icon className="size-[18px]" aria-hidden="true" />{label}</Link>;
      })}
    </nav>
    <button type="button" onClick={() => setOpen(true)} aria-label="فتح قائمة التنقل" className="fixed left-4 top-4 z-30 grid size-10 place-items-center rounded-xl border border-border bg-card/95 text-foreground shadow-lg backdrop-blur lg:hidden"><Menu className="size-5" /></button>
    {open && <div className="fixed inset-0 z-50 lg:hidden">
      <button type="button" aria-label="إغلاق القائمة" onClick={() => setOpen(false)} className="absolute inset-0 bg-black/60" />
      <section role="dialog" aria-modal="true" aria-labelledby="mobile-menu-title" className="absolute inset-y-0 right-0 flex w-[min(86vw,340px)] flex-col border-l border-border bg-sidebar p-4 shadow-2xl">
        <header className="flex items-center justify-between border-b border-border pb-4"><div><h2 id="mobile-menu-title" className="font-bold">التنقل</h2><p className="mt-1 text-xs text-muted-foreground">منصة التأمينات الاجتماعية</p></div><button type="button" onClick={() => setOpen(false)} aria-label="إغلاق" className="grid size-9 place-items-center rounded-lg hover:bg-muted"><X className="size-4" /></button></header>
        <nav className="mt-4 flex-1 space-y-1 overflow-y-auto" aria-label="جميع الصفحات">{allItems.map(({ href, label, icon: Icon }) => <Link key={href} href={href} aria-current={pathname === href ? "page" : undefined} className="flex min-h-11 items-center gap-3 rounded-xl px-3 text-sm text-muted-foreground hover:bg-muted hover:text-foreground"><Icon className="size-[18px]" />{label}</Link>)}</nav>
      </section>
    </div>}
  </>;
}
