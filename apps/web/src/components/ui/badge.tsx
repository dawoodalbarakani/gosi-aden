import * as React from "react";
import { cva, type VariantProps } from "class-variance-authority";
import { cn } from "@/lib/utils";
const badgeVariants = cva("inline-flex items-center rounded-full border px-2.5 py-1 text-xs font-medium", {
  variants: {
    variant: {
      neutral: "border-border bg-muted text-muted-foreground",
      info: "border-sky-500/20 bg-sky-500/10 text-sky-300",
      success: "border-emerald-500/20 bg-emerald-500/10 text-emerald-300",
      warning: "border-amber-500/20 bg-amber-500/10 text-amber-300",
    },
  },
  defaultVariants: { variant: "neutral" },
});
export interface BadgeProps extends React.HTMLAttributes<HTMLSpanElement>, VariantProps<typeof badgeVariants> {}
export function Badge({ className, variant, ...props }: BadgeProps) {
  return <span className={cn(badgeVariants({ variant }), className)} {...props} />;
}
