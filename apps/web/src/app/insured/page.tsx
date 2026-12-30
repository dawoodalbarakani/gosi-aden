import type {Metadata} from "next";
import {InsuredDirectory} from "@/components/insured/insured-directory";
export const metadata:Metadata={title:"سجل المؤمن عليهم | منصة التأمينات الاجتماعية",description:"إدارة ملفات المؤمن عليهم ومعرّفاتهم."};
export default function InsuredPage(){return <InsuredDirectory/>;}
