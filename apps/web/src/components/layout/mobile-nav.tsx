"use client";

import Link from "next/link";
import { usePathname } from "next/navigation";
import { Building2, FileSliders, FolderTree, Gauge, Layers3 } from "lucide-react";

const items = [
  { href: "/", label: "الرئيسية", icon: Gauge },
  { href: "/institution", label: "المؤسسة", icon: Building2 },
  { href: "/organization", label: "الهيكل", icon: FolderTree },
  { href: "/modules", label: "الوحدات", icon: Layers3 },
  { href: "/configuration", label: "الإعدادات", icon: FileSliders },
];

export function MobileNav() {
  const pathname = usePathname();
  return (
    <nav aria-label="التنقل السريع" className="fixed inset-x-0 bottom-0 z-30 grid grid-cols-5 border-t border-border bg-sidebar/95 px-2 pb-[max(env(safe-area-inset-bottom),0.5rem)] pt-2 backdrop-blur-xl lg:hidden">
      {items.map(({ href, label, icon: Icon }) => (
        <Link key={href} href={href} aria-current={pathname === href || (href !== "/" && pathname.startsWith(href)) ? "page" : undefined} className={pathname === href || (href !== "/" && pathname.startsWith(href)) ? "flex min-h-12 flex-col items-center justify-center gap-1 rounded-lg text-[10px] font-semibold text-primary" : "flex min-h-12 flex-col items-center justify-center gap-1 rounded-lg text-[10px] font-medium text-muted-foreground transition-colors hover:text-primary"}>
          <Icon className="size-[18px]" aria-hidden="true" />
          {label}
        </Link>
      ))}
    </nav>
  );
}
