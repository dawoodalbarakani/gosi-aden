import type { Metadata } from "next";
import { OrganizationWorkspace } from "@/components/organization/organization-workspace";

export const metadata: Metadata = {
  title: "الهيكل التنظيمي | منصة التأمينات الاجتماعية",
  description: "إدارة الهيكل التنظيمي المرن للمؤسسة ووحداتها التنظيمية.",
};

export default function OrganizationPage() {
  return <OrganizationWorkspace />;
}
