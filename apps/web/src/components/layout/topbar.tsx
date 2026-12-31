 "use client";

import { Bell, CircleHelp } from "lucide-react";
import { usePathname } from "next/navigation";
import { Badge } from "@/components/ui/badge";

const labels: Record<string, string> = {
  "/": "لوحة الأعمال", "/access": "إدارة المستخدمين والصلاحيات", "/organization": "الهيكل التنظيمي",
  "/insured": "المؤمن عليهم", "/employers": "أصحاب الأعمال", "/employments": "علاقات العمل والتغطية",
};
export function Topbar() {
  const pathname = usePathname();
  const title = labels[pathname] ?? "إدارة المؤسسة";
  return <header className="sticky top-0 z-20 flex h-[72px] items-center justify-between border-b border-border bg-background/90 px-4 pr-16 backdrop-blur-xl sm:px-7 sm:pr-20 lg:pr-7">
    <div><p className="text-xs text-muted-foreground">منصة التأمينات الاجتماعية / مساحة العمل</p><h1 className="mt-0.5 text-sm font-semibold">{title}</h1></div>
    <div className="flex items-center gap-2 sm:gap-3"><Badge variant="success">النظام المحلي</Badge><button type="button" aria-label="المساعدة" className="hidden size-9 place-items-center rounded-lg text-muted-foreground hover:bg-muted sm:grid"><CircleHelp className="size-[18px]" /></button><button type="button" aria-label="الإشعارات" className="grid size-9 place-items-center rounded-lg text-muted-foreground hover:bg-muted"><Bell className="size-[18px]" /></button><div aria-label="حساب المستخدم" className="grid size-9 place-items-center rounded-full bg-secondary text-xs font-bold text-secondary-foreground">م</div></div>
  </header>;
}
