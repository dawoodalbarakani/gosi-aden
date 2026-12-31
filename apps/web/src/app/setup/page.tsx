"use client";

import { useState } from "react";
import type { FormEvent } from "react";
import { useRouter } from "next/navigation";

export default function SetupPage() {
  const router = useRouter();
  const [bootstrapToken, setBootstrapToken] = useState("");
  const [userName, setUserName] = useState("");
  const [email, setEmail] = useState("");
  const [displayName, setDisplayName] = useState("");
  const [password, setPassword] = useState("");
  const [confirmPassword, setConfirmPassword] = useState("");
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);

  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setError("");

    if (password.length < 12) {
      setError("يجب ألا تقل كلمة المرور عن 12 حرفاً.");
      return;
    }
    if (password !== confirmPassword) {
      setError("تأكيد كلمة المرور غير مطابق.");
      return;
    }

    setBusy(true);
    try {
      const response = await fetch("/api/auth/bootstrap", {
        method: "POST",
        headers: {
          "content-type": "application/json",
          "x-gosi-bootstrap-token": bootstrapToken,
        },
        credentials: "same-origin",
        cache: "no-store",
        body: JSON.stringify({ userName, email, displayName, password }),
      });

      if (response.ok) {
        setBootstrapToken("");
        setPassword("");
        setConfirmPassword("");
        router.replace("/");
        router.refresh();
        return;
      }

      if (response.status === 409) {
        setError("تم إنشاء حساب المسؤول الأول مسبقاً. انتقل إلى تسجيل الدخول.");
      } else if (response.status === 429) {
        setError("محاولات كثيرة. يرجى الانتظار ثم المحاولة مجدداً.");
      } else {
        setError("تعذر إكمال التهيئة. تحقق من رمز التهيئة والبيانات المدخلة.");
      }
    } catch {
      setError("تعذر الاتصال بخدمة التهيئة. حاول مجدداً.");
    } finally {
      setBusy(false);
    }
  }

  return (
    <main dir="rtl" className="flex min-h-screen items-center justify-center bg-background px-4 py-10">
      <section className="w-full max-w-xl rounded-2xl border border-border bg-card p-7 shadow-sm">
        <div className="mb-8">
          <div className="mb-4 flex size-12 items-center justify-center rounded-xl bg-primary text-lg font-bold text-primary-foreground">G</div>
          <p className="text-sm font-medium text-muted-foreground">نظام التأمينات الاجتماعية</p>
          <h1 className="mt-2 text-2xl font-bold tracking-tight">تهيئة المسؤول الأول</h1>
          <p className="mt-2 text-sm leading-6 text-muted-foreground">
            أنشئ حساب المسؤول المحلي الأول. رمز التهيئة يُستخدم مرة واحدة ولا يُحفظ في المتصفح.
          </p>
        </div>

        <form onSubmit={submit} className="space-y-4">
          <div className="space-y-2">
            <label htmlFor="bootstrapToken" className="text-sm font-medium">رمز التهيئة المؤقت</label>
            <input id="bootstrapToken" type="password" autoComplete="off" required value={bootstrapToken}
              onChange={(event) => setBootstrapToken(event.target.value)}
              className="h-11 w-full rounded-lg border border-input bg-background px-3 text-sm outline-none focus:border-ring focus:ring-2 focus:ring-ring/20" />
          </div>
          <div className="grid gap-4 sm:grid-cols-2">
            <div className="space-y-2">
              <label htmlFor="userName" className="text-sm font-medium">اسم المستخدم</label>
              <input id="userName" autoComplete="username" required value={userName}
                onChange={(event) => setUserName(event.target.value)}
                className="h-11 w-full rounded-lg border border-input bg-background px-3 text-sm outline-none focus:border-ring focus:ring-2 focus:ring-ring/20" />
            </div>
            <div className="space-y-2">
              <label htmlFor="email" className="text-sm font-medium">البريد الإلكتروني</label>
              <input id="email" type="email" autoComplete="email" required value={email}
                onChange={(event) => setEmail(event.target.value)}
                className="h-11 w-full rounded-lg border border-input bg-background px-3 text-sm outline-none focus:border-ring focus:ring-2 focus:ring-ring/20" />
            </div>
          </div>
          <div className="space-y-2">
            <label htmlFor="displayName" className="text-sm font-medium">الاسم المعروض</label>
            <input id="displayName" autoComplete="name" required value={displayName}
              onChange={(event) => setDisplayName(event.target.value)}
              className="h-11 w-full rounded-lg border border-input bg-background px-3 text-sm outline-none focus:border-ring focus:ring-2 focus:ring-ring/20" />
          </div>
          <div className="grid gap-4 sm:grid-cols-2">
            <div className="space-y-2">
              <label htmlFor="password" className="text-sm font-medium">كلمة المرور (12 حرفاً على الأقل)</label>
              <input id="password" type="password" autoComplete="new-password" required minLength={12} value={password}
                onChange={(event) => setPassword(event.target.value)}
                className="h-11 w-full rounded-lg border border-input bg-background px-3 text-sm outline-none focus:border-ring focus:ring-2 focus:ring-ring/20" />
            </div>
            <div className="space-y-2">
              <label htmlFor="confirmPassword" className="text-sm font-medium">تأكيد كلمة المرور</label>
              <input id="confirmPassword" type="password" autoComplete="new-password" required minLength={12} value={confirmPassword}
                onChange={(event) => setConfirmPassword(event.target.value)}
                className="h-11 w-full rounded-lg border border-input bg-background px-3 text-sm outline-none focus:border-ring focus:ring-2 focus:ring-ring/20" />
            </div>
          </div>

          {error && <p role="alert" className="rounded-lg border border-destructive/30 bg-destructive/10 px-3 py-2 text-sm text-destructive">{error}</p>}

          <button type="submit" disabled={busy || !bootstrapToken || !userName.trim() || !email.trim() || !displayName.trim() || !password || !confirmPassword}
            className="h-11 w-full rounded-lg bg-primary px-4 text-sm font-semibold text-primary-foreground transition hover:opacity-90 disabled:cursor-not-allowed disabled:opacity-50">
            {busy ? "جارٍ إنشاء المسؤول..." : "إنشاء حساب المسؤول الأول"}
          </button>
        </form>

        <p className="mt-6 border-t border-border pt-5 text-xs leading-5 text-muted-foreground">
          هذه العملية متاحة مرة واحدة فقط. تُدار الحسابات والأدوار والصلاحيات داخل GOSI، ولا يستخدم النظام Momken Auth.
        </p>
      </section>
    </main>
  );
}
