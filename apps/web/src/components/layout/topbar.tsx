import { Bell, CircleHelp, Menu } from "lucide-react";
import { Badge } from "@/components/ui/badge";

export function Topbar() {
  return (
    <header className="sticky top-0 z-20 flex h-[72px] items-center justify-between border-b border-border bg-background/90 px-4 backdrop-blur-xl sm:px-7">
      <div className="flex items-center gap-3">
        <div className="grid size-9 place-items-center rounded-lg border border-border text-muted-foreground lg:hidden"><Menu className="size-4" aria-hidden="true" /></div>
        <div><p className="text-xs text-muted-foreground">مساحة العمل / التأسيس</p><h1 className="mt-0.5 text-sm font-semibold">لوحة التحكم</h1></div>
      </div>
      <div className="flex items-center gap-2 sm:gap-3">
        <Badge variant="warning">معاينة الواجهة</Badge>
        <span aria-label="المساعدة غير متاحة في المعاينة" className="grid size-9 place-items-center rounded-lg text-muted-foreground"><CircleHelp className="size-[18px]" /></span>
        <span aria-label="الإشعارات غير متاحة في المعاينة" className="grid size-9 place-items-center rounded-lg text-muted-foreground"><Bell className="size-[18px]" /></span>
        <div aria-label="حساب المعاينة" className="grid size-9 place-items-center rounded-full bg-secondary text-xs font-bold text-secondary-foreground">م</div>
      </div>
    </header>
  );
}
