import type { Metadata } from "next";
import "./globals.css";
import { Sidebar } from "@/components/layout/sidebar";
import { Topbar } from "@/components/layout/topbar";

export const metadata: Metadata = {
  title: "منصة التأمينات الاجتماعية",
  description: "منصة قابلة للتهيئة لإدارة مؤسسة تأمينات اجتماعية واحدة في كل تثبيت مستقل.",
};

export default function RootLayout({ children }: Readonly<{ children: React.ReactNode }>) {
  return (
    <html lang="ar" dir="rtl" className="dark">
      <body>
        <a href="#main-content" className="skip-link">انتقل إلى المحتوى</a>
        <div className="min-h-screen bg-background text-foreground lg:flex">
          <Sidebar />
          <div className="min-w-0 flex-1">
            <Topbar />
            <main id="main-content" className="mx-auto w-full max-w-[1600px] p-4 sm:p-7">{children}</main>
          </div>
        </div>
      </body>
    </html>
  );
}
