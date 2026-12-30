import type {Metadata} from "next";
import {EmploymentDirectory} from "@/components/employments/employment-directory";
export const metadata:Metadata={title:"علاقات العمل والتغطية | منصة التأمينات الاجتماعية",description:"إدارة فترات العمل والتغطية التأمينية للمؤمن عليهم."};
export default function EmploymentsPage(){return <EmploymentDirectory/>;}
