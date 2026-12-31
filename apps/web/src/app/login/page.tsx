"use client";

import { useState } from "react";
import type { FormEvent } from "react";
import { useRouter } from "next/navigation";

export default function LoginPage() {
  const router = useRouter();
  const [identifier, setIdentifier] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);

  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setError("");
    setBusy(true);
    try {
      const response = await fetch("/api/auth/login", {
        method: "POST",
        headers: { "content-type": "application/json" },
        credentials: "same-origin",
        cache: "no-store",
        body: JSON.stringify({ identifier, password }),
      });
      if (!response.ok) {
        setError(response.status === 429
          ? "محاولات كثيرة. يرجى الانتظار ثم المحاولة مجدداً."
          : "بيانات الدخول غير صحيحة أو الحساب غير مفعل.");
        return;
      }
      router.replace("/");
      router.refresh();
    } catch {
      setError("تعذر الاتصال بخدمة الدخول. تحقق من اتصال الشبكة وحاول مجدداً.");
    } finally {
      setBusy(false);
    }
  }

  return (
    <main dir="rtl" className="flex min-h-[calc(100vh-8rem)] items-center justify-center px-4 py-10">
      <section className="w-full max-w-md rounded-2xl border border-border bg-card p-7 shadow-sm">
        <div className="mb-8">
          <div className="mb-4 flex size-12 items-center justify-center rounded-xl bg-primary text-lg font-bold text-primary-foreground">G</div>
          <p className="text-sm font-medium text-muted-foreground">نظام التأمينات الاجتماعية</p>
          <h1 className="mt-2 text-2xl font-bold tracking-tight">تسجيل الدخول</h1>
          <p className="mt-2 text-sm leading-6 text-muted-foreground">الدخول باستخدام حساب GOSI المحلي المعتمد.</p>
        </div>

        <form onSubmit={submit} className="space-y-5">
          <div className="space-y-2">
            <label htmlFor="identifier" className="text-sm font-medium">اسم المستخدم أو البريد الإلكتروني</label>
            <input
              id="identifier"
              name="identifier"
              autoComplete="username"
              required
              value={identifier}
              onChange={(event) => setIdentifier(event.target.value)}
              className="h-11 w-full rounded-lg border border-input bg-background px-3 text-sm outline-none transition focus:border-ring focus:ring-2 focus:ring-ring/20"
              placeholder="أدخل اسم المستخدم"
            />
          </div>
          <div className="space-y-2">
            <label htmlFor="password" className="text-sm font-medium">كلمة المرور</label>
            <input
              id="password"
              name="password"
              type="password"
              autoComplete="current-password"
              required
              value={password}
              onChange={(event) => setPassword(event.target.value)}
              className="h-11 w-full rounded-lg border border-input bg-background px-3 text-sm outline-none transition focus:border-ring focus:ring-2 focus:ring-ring/20"
              placeholder="أدخل كلمة المرور"
            />
          </div>

          {error && <p role="alert" className="rounded-lg border border-destructive/30 bg-destructive/10 px-3 py-2 text-sm text-destructive">{error}</p>}

          <button
            type="submit"
            disabled={busy || !identifier.trim() || !password}
            className="h-11 w-full rounded-lg bg-primary px-4 text-sm font-semibold text-primary-foreground transition hover:opacity-90 disabled:cursor-not-allowed disabled:opacity-50"
          >
            {busy ? "جارٍ التحقق..." : "تسجيل الدخول"}
          </button>
        </form>

        <p className="mt-6 border-t border-border pt-5 text-xs leading-5 text-muted-foreground">
          تتم إدارة الحسابات والجلسات داخل منصة GOSI، ولا يعتمد تسجيل الدخول على Momken Auth أو مزود هوية خارجي.
        </p>
      </section>
    </main>
  );
}
