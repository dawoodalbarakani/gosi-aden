import type { Metadata } from "next";
import { EmployerDirectory } from "@/components/employers/employer-directory";
export const metadata:Metadata={title:"سجل أصحاب الأعمال | منصة التأمينات الاجتماعية",description:"إدارة سجل أصحاب الأعمال والمنشآت المسجلة."};
export default function EmployersPage(){return <EmployerDirectory/>;}
