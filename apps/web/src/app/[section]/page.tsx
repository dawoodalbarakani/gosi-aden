import Link from "next/link";
import { notFound } from "next/navigation";
import type { Metadata } from "next";
import { ArrowRight, Construction } from "lucide-react";
import { Badge } from "@/components/ui/badge";
import { Card, CardContent } from "@/components/ui/card";

const titles: Record<string, string> = {
  institution: "ملف المؤسسة",
  organization: "الهيكل التنظيمي",
  access: "المستخدمون والصلاحيات",
  insured: "سجل المؤمن عليهم",
  employers: "سجل أصحاب الأعمال",
  branches: "الفروع ومراكز الخدمة",
  contributions: "الاشتراكات والتحصيل",
  benefits: "المنافع والمعاشات",
  "service-requests": "طلبات الخدمة",
  reports: "التقارير والمؤشرات",
  audit: "سجل التدقيق",
  modules: "كتالوج الوحدات",
  configuration: "حزم الإعدادات",
  "legal-rules": "القواعد واللوائح",
  workflows: "سير الإجراءات",
  settings: "إعدادات المنصة",
};

export const dynamicParams = false;

export function generateStaticParams() {
  return Object.keys(titles).map((section) => ({ section }));
}

export async function generateMetadata({ params }: { params: Promise<{ section: string }> }): Promise<Metadata> {
  const { section } = await params;
  const title = titles[section];
  return { title: title ? `${title} | منصة التأمينات الاجتماعية` : "غير موجودة" };
}

export default async function SectionPage({ params }: { params: Promise<{ section: string }> }) {
  const { section } = await params;
  const title = titles[section];
  if (!title) notFound();
  return (
    <div className="mx-auto max-w-3xl space-y-6 py-8">
      <Link href="/" className="inline-flex items-center gap-2 text-sm text-muted-foreground hover:text-primary"><ArrowRight className="size-4" />العودة إلى لوحة التأسيس</Link>
      <Card>
        <CardContent className="flex flex-col items-center px-6 py-14 text-center">
          <div className="grid size-14 place-items-center rounded-2xl bg-primary/10 text-primary"><Construction className="size-6" /></div>
          <Badge variant="warning" className="mt-5">ضمن خارطة التنفيذ</Badge>
          <h1 className="mt-4 text-xl font-bold">{title}</h1>
          <p className="mt-2 max-w-md text-sm leading-7 text-muted-foreground">تم حجز مسار هذه الوحدة ضمن هيكل المنصة. لم تُفعّل وظائفها التشغيلية بعد، ولن تظهر بيانات فعلية قبل اكتمال خدمات API والصلاحيات والتهيئة.</p>
        </CardContent>
      </Card>
    </div>
  );
}
