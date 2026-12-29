import Link from "next/link";
import { ArrowRight, SearchX } from "lucide-react";
import { Card, CardContent } from "@/components/ui/card";

export default function NotFound() {
  return (
    <div className="mx-auto flex min-h-[55vh] max-w-xl items-center justify-center py-12">
      <Card className="w-full">
        <CardContent className="flex flex-col items-center px-6 py-12 text-center">
          <div className="grid size-14 place-items-center rounded-2xl bg-muted text-muted-foreground">
            <SearchX className="size-6" aria-hidden="true" />
          </div>
          <p className="mt-5 text-xs font-semibold text-primary">404 · الصفحة غير متاحة</p>
          <h1 className="mt-2 text-xl font-bold">لم نعثر على هذه الصفحة</h1>
          <p className="mt-2 max-w-sm text-sm leading-7 text-muted-foreground">
            قد يكون الرابط غير صحيح أو أن القسم غير موجود ضمن وحدات هذه المنصة.
          </p>
          <Link href="/" className="mt-6 inline-flex h-10 items-center justify-center gap-2 rounded-xl bg-primary px-4 text-sm font-semibold text-primary-foreground transition-colors hover:bg-primary/90 focus-visible:outline-none focus-visible:ring-2 focus-visible:ring-ring focus-visible:ring-offset-2 focus-visible:ring-offset-background"><ArrowRight className="size-4" />العودة إلى لوحة التأسيس</Link>
        </CardContent>
      </Card>
    </div>
  );
}
