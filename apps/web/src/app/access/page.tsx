import type { Metadata } from "next";
import { IdentityAdministration } from "@/components/access/identity-administration";

export const metadata: Metadata = { title: "إدارة الهوية والصلاحيات | منصة التأمينات الاجتماعية" };
export default function AccessPage() { return <IdentityAdministration />; }
