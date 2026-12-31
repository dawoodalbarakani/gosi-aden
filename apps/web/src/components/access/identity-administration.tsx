"use client";

import { useCallback, useEffect, useMemo, useRef, useState, type FormEvent } from "react";
import { Activity, Check, ChevronLeft, CircleAlert, KeyRound, LoaderCircle, Plus, RefreshCw, Search, ShieldCheck, SlidersHorizontal, Users, X } from "lucide-react";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";

type Tab = "users" | "roles" | "permissions" | "scopes";
type UserRecord = { id: string; userName: string; email: string; displayName: string; isEnabled: boolean; roles: string[]; organizationScopes: { organizationUnitId: string; scopeType: string; organizationUnitName?: string }[]; createdAtUtc?: string };
type RoleRecord = { id: string; name: string; description?: string; permissions: string[]; userCount?: number };
type PermissionRecord = { code: string; description: string; category: string };
type ScopeRecord = { id: string; userId: string; userName?: string; organizationUnitId: string; organizationUnitName?: string; scopeType: string };
type LoadState = "loading" | "ready" | "unauthorized" | "unavailable" | "error";
type FormMode = { kind: "user" | "role" | "scope"; id?: string } | null;
const tabs: { id: Tab; label: string; icon: typeof Users }[] = [
  { id: "users", label: "المستخدمون", icon: Users }, { id: "roles", label: "الأدوار", icon: ShieldCheck },
  { id: "permissions", label: "الصلاحيات", icon: KeyRound }, { id: "scopes", label: "النطاقات التنظيمية", icon: SlidersHorizontal },
];
const messages: Record<string, string> = {
  users: "users", roles: "roles", permissions: "permissions", scopes: "organization-scopes",
};
function records<T>(value: unknown): T[] { if (Array.isArray(value)) return value as T[]; if (value && typeof value === "object" && "items" in value && Array.isArray((value as { items: unknown }).items)) return (value as { items: T[] }).items; return []; }

export function IdentityAdministration() {
  const [tab, setTab] = useState<Tab>("users");
  const [state, setState] = useState<LoadState>("loading");
  const [rows, setRows] = useState<unknown[]>([]);
  const [query, setQuery] = useState("");
  const [notice, setNotice] = useState<string | null>(null);
  const [form, setForm] = useState<FormMode>(null);
  const dialogRef = useRef<HTMLDialogElement>(null);
  const [saving, setSaving] = useState(false);
  const [formError, setFormError] = useState<string | null>(null);
  const [userForm, setUserForm] = useState({ userName: "", email: "", displayName: "", temporaryPassword: "", roleNames: "" });
  const [roleForm, setRoleForm] = useState({ name: "", description: "", permissions: "" });
  const [scopeForm, setScopeForm] = useState({ userId: "", organizationUnitId: "", scopeType: "SELF_AND_DESCENDANTS" });

  const load = useCallback(async (selected: Tab = tab) => {
    setState("loading"); setNotice(null);
    try {
      const params = new URLSearchParams();
      if (query.trim()) params.set("q", query.trim());
      const response = await fetch(`/api/platform/identity/${messages[selected]}?${params.toString()}`, { cache: "no-store", headers: { accept: "application/json" } });
      if (response.status === 401 || response.status === 403) { setState("unauthorized"); setRows([]); return; }
      if (response.status === 503) { setState("unavailable"); setRows([]); return; }
      if (!response.ok) { const body = await response.json().catch(() => ({})) as { code?: string }; throw new Error(body.code === "IDENTITY_ROUTE_NOT_FOUND" ? "واجهة إدارة الهوية في API لم تُفعّل بعد." : "تعذر تحميل البيانات من خدمة الهوية."); }
      setRows(records<unknown>(await response.json())); setState("ready");
    } catch (error) { setNotice(error instanceof Error ? error.message : "حدث خطأ غير متوقع."); setState("error"); setRows([]); }
  }, [query, tab]);

  useEffect(() => { const timer = window.setTimeout(() => void load(tab), 0); return () => window.clearTimeout(timer); }, [load, tab]);
  useEffect(() => { const dialog = dialogRef.current; if (!form || !dialog) return; dialog.showModal(); return () => { if (dialog.open) dialog.close(); }; }, [form]);

  const visibleRows = useMemo(() => rows, [rows]);
  function openCreate() {
    setFormError(null);
    if (tab === "users") { setUserForm({ userName: "", email: "", displayName: "", temporaryPassword: "", roleNames: "" }); setForm({ kind: "user" }); }
    if (tab === "roles") { setRoleForm({ name: "", description: "", permissions: "" }); setForm({ kind: "role" }); }
    if (tab === "scopes") { setScopeForm({ userId: "", organizationUnitId: "", scopeType: "SELF_AND_DESCENDANTS" }); setForm({ kind: "scope" }); }
  }
  async function save(event: FormEvent<HTMLFormElement>) {
    event.preventDefault(); if (!form) return; setSaving(true); setFormError(null);
    const endpoint = form.kind === "user" ? "users" : form.kind === "role" ? "roles" : "organization-scopes";
    const payload = form.kind === "user"
      ? { userName: userForm.userName, email: userForm.email, displayName: userForm.displayName, ...(userForm.temporaryPassword ? { temporaryPassword: userForm.temporaryPassword } : {}), roleNames: userForm.roleNames.split(",").map((value) => value.trim()).filter(Boolean) }
      : form.kind === "role" ? { name: roleForm.name, description: roleForm.description, permissions: roleForm.permissions.split(",").map((value) => value.trim()).filter(Boolean) } : scopeForm;
    try {
      const response = await fetch(`/api/platform/identity/${endpoint}${form.id ? `/${encodeURIComponent(form.id)}` : ""}`, { method: form.id ? "PUT" : "POST", headers: { "content-type": "application/json", accept: "application/json" }, body: JSON.stringify(payload) });
      if (response.status === 401 || response.status === 403) { setState("unauthorized"); setFormError("ليست لديك صلاحية تنفيذ هذا الإجراء."); return; }
      if (response.status === 503) { setState("unavailable"); setFormError("خدمة API غير متاحة."); return; }
      if (response.status === 400 || response.status === 409) { const body = await response.json().catch(() => ({})) as { detail?: string; title?: string; errors?: Record<string, string[]> }; setFormError(body.detail ?? Object.values(body.errors ?? {}).flat().join(" ") ?? body.title ?? "راجع البيانات المدخلة."); return; }
      if (!response.ok) throw new Error("تعذر حفظ التغييرات.");
      setForm(null); setNotice("تم حفظ التغييرات بنجاح."); await load(tab);
    } catch (error) { setFormError(error instanceof Error ? error.message : "تعذر الاتصال بالخدمة."); }
    finally { setSaving(false); }
  }
  function editUser(user: UserRecord) { setUserForm({ userName: user.userName, email: user.email, displayName: user.displayName ?? "", temporaryPassword: "", roleNames: (user.roles ?? []).join(", ") }); setFormError(null); setForm({ kind: "user", id: user.id }); }
  function editRole(role: RoleRecord) { setRoleForm({ name: role.name, description: role.description ?? "", permissions: (role.permissions ?? []).join(", ") }); setFormError(null); setForm({ kind: "role", id: role.id }); }
  async function removeScope(scope: ScopeRecord) { if (!window.confirm("هل تريد إلغاء إسناد هذا النطاق؟")) return; try { const response = await fetch(`/api/platform/identity/organization-scopes/${encodeURIComponent(scope.id)}`, { method: "DELETE" }); if (!response.ok) throw new Error("تعذر إلغاء النطاق."); setNotice("تم إلغاء النطاق."); await load("scopes"); } catch (error) { setNotice(error instanceof Error ? error.message : "حدث خطأ."); } }
  async function toggleUser(user: UserRecord) {
    if (!window.confirm(user.isEnabled ? "هل تريد تعطيل هذا الحساب؟" : "هل تريد إعادة تفعيل هذا الحساب؟")) return;
    try {
      const response = await fetch(`/api/platform/identity/users/${encodeURIComponent(user.id)}`, { method: "PATCH", headers: { "content-type": "application/json", accept: "application/json" }, body: JSON.stringify({ isEnabled: !user.isEnabled }) });
      if (!response.ok) throw new Error(response.status === 403 ? "ليست لديك صلاحية إدارة هذا الحساب." : "تعذر تحديث حالة الحساب.");
      setNotice("تم تحديث حالة الحساب."); await load("users");
    } catch (error) { setNotice(error instanceof Error ? error.message : "حدث خطأ."); }
  }
  const currentTab = tabs.find((item) => item.id === tab)!;

  return <div className="space-y-6 pb-8">
    <header className="flex flex-col justify-between gap-4 sm:flex-row sm:items-end">
      <div><div className="flex items-center gap-2 text-xs text-muted-foreground"><span>إدارة المؤسسة</span><ChevronLeft className="size-3" /><span className="text-foreground">إدارة الهوية</span></div><h1 className="mt-2 text-2xl font-bold tracking-tight sm:text-[28px]">المستخدمون والصلاحيات</h1><p className="mt-1.5 max-w-2xl text-sm leading-6 text-muted-foreground">إدارة حسابات موظفي المؤسسة، الأدوار، الصلاحيات الدقيقة ونطاق الوصول إلى الوحدات التنظيمية.</p></div>
      <div className="flex gap-2"><Button size="sm" variant="outline" onClick={() => void load(tab)} disabled={state === "loading"}><RefreshCw className="size-4" />تحديث</Button><Button size="sm" onClick={openCreate} disabled={tab === "permissions"}><Plus className="size-4" />{tab === "users" ? "إضافة مستخدم" : tab === "roles" ? "إنشاء دور" : tab === "scopes" ? "إسناد نطاق" : "إضافة"}</Button></div>
    </header>
    <div className="grid gap-3 sm:grid-cols-3">
      <Summary icon={Users} label="المستخدمون" value={tab === "users" && state === "ready" ? rows.length.toLocaleString("ar") : "—"} description="حسابات محلية للمؤسسة" />
      <Summary icon={ShieldCheck} label="الأدوار" value={tab === "roles" && state === "ready" ? rows.length.toLocaleString("ar") : "—"} description="مجموعات الصلاحيات" />
      <Summary icon={Activity} label="نطاق الوصول" value={tab === "scopes" && state === "ready" ? rows.length.toLocaleString("ar") : "—"} description="إسناد تنظيمي لكل مستخدم" />
    </div>
    <Card>
      <div className="border-b border-border px-4 pt-4 sm:px-5">
        <div role="tablist" aria-label="أقسام إدارة الهوية" className="flex gap-1 overflow-x-auto">
          {tabs.map(({ id, label, icon: Icon }) => <button key={id} type="button" role="tab" aria-selected={tab === id} onClick={() => { setTab(id); setQuery(""); }} className={tab === id ? "flex min-h-11 shrink-0 items-center gap-2 border-b-2 border-primary px-3 text-xs font-semibold text-primary" : "flex min-h-11 shrink-0 items-center gap-2 border-b-2 border-transparent px-3 text-xs text-muted-foreground hover:text-foreground"}><Icon className="size-4" />{label}</button>)}
        </div>
      </div>
      <CardHeader className="flex flex-col gap-3 sm:flex-row sm:items-center sm:justify-between">
        <div><CardTitle>{currentTab.label}</CardTitle><CardDescription className="mt-1">{tab === "users" ? "إنشاء الحسابات المحلية وإدارة حالة المستخدم والأدوار." : tab === "roles" ? "تعريف الأدوار وربطها بمجموعة من الصلاحيات." : tab === "permissions" ? "كتالوج الصلاحيات التي يتيحها النظام." : "تقييد وصول المستخدم إلى الوحدات التنظيمية المصرح بها."}</CardDescription></div>
        <div className="relative w-full sm:max-w-xs"><Search className="absolute right-3 top-1/2 size-4 -translate-y-1/2 text-muted-foreground" /><input value={query} onChange={(event) => setQuery(event.target.value)} onKeyDown={(event) => { if (event.key === "Enter") void load(tab); }} placeholder="بحث..." aria-label="بحث في القائمة" className="h-10 w-full rounded-xl border border-border bg-background pr-9 pl-3 text-sm outline-none focus:border-primary" /></div>
      </CardHeader>
      <CardContent>
        {state === "loading" && <State icon={LoaderCircle} title="جارٍ تحميل البيانات" description="يتم التحقق من صلاحياتك وجلب البيانات من واجهة GOSI." />}
        {state === "unauthorized" && <State icon={ShieldCheck} title="الوصول غير مسموح" description="سجّل الدخول بحساب GOSI مخوّل، وتأكد من امتلاك صلاحية إدارة الهوية المطلوبة." />}
        {state === "unavailable" && <State icon={CircleAlert} title="الخدمة غير متاحة" description="تعذر الاتصال بخدمة API. تحقق من إعداد الاتصال وحالة الخادم." />}
        {state === "error" && <State icon={CircleAlert} title="تعذر تحميل القائمة" description={notice ?? "حدث خطأ غير متوقع."} action={() => void load(tab)} />}
        {state === "ready" && visibleRows.length === 0 && <State icon={currentTab.icon} title="لا توجد سجلات" description={tab === "permissions" ? "لم يُرجع الخادم كتالوج الصلاحيات." : "لا توجد بيانات مطابقة. يمكنك إنشاء سجل جديد عند توفر صلاحية الإدارة."} />}
        {state === "ready" && visibleRows.length > 0 && <div className="overflow-x-auto"><table className="w-full min-w-[680px] text-right text-xs"><thead><tr className="border-b border-border text-[10px] text-muted-foreground">{(tab === "users" ? ["المستخدم", "البريد الإلكتروني", "الأدوار", "الحالة", "الإجراء"] : tab === "roles" ? ["الدور", "الوصف", "الصلاحيات", "المستخدمون"] : tab === "permissions" ? ["رمز الصلاحية", "الوصف", "التصنيف"] : ["المستخدم", "الوحدة التنظيمية", "نوع النطاق"]).map((label) => <th key={label} className="px-3 pb-3 font-medium">{label}</th>)}</tr></thead><tbody>
          {tab === "users" && (visibleRows as UserRecord[]).map((user) => <tr key={user.id} className="border-b border-border/60 last:border-0"><td className="px-3 py-3"><p className="font-semibold">{user.displayName || user.userName}</p><p className="mt-1 text-[10px] text-muted-foreground" dir="ltr">{user.userName}</p></td><td className="px-3 py-3 text-muted-foreground" dir="ltr">{user.email}</td><td className="px-3 py-3">{user.roles?.length ? user.roles.join("، ") : "—"}</td><td className="px-3 py-3"><Badge variant={user.isEnabled ? "success" : "warning"}>{user.isEnabled ? "فعال" : "معطل"}</Badge></td><td className="px-3 py-3"><div className="flex gap-2"><Button size="sm" variant="outline" onClick={() => editUser(user)}>تعديل</Button><Button size="sm" variant="outline" onClick={() => void toggleUser(user)}>{user.isEnabled ? "تعطيل" : "تفعيل"}</Button></div></td></tr>)}
          {tab === "roles" && (visibleRows as RoleRecord[]).map((role) => <tr key={role.id} className="border-b border-border/60 last:border-0"><td className="px-3 py-3 font-semibold">{role.name}</td><td className="px-3 py-3 text-muted-foreground">{role.description || "—"}</td><td className="px-3 py-3">{role.permissions?.length ?? 0}</td><td className="px-3 py-3"><div className="flex items-center gap-2"><span>{role.userCount ?? "—"}</span><Button size="sm" variant="outline" onClick={() => editRole(role)}>تعديل</Button></div></td></tr>)}
          {tab === "permissions" && (visibleRows as PermissionRecord[]).map((permission) => <tr key={permission.code} className="border-b border-border/60 last:border-0"><td className="px-3 py-3 font-mono" dir="ltr">{permission.code}</td><td className="px-3 py-3">{permission.description}</td><td className="px-3 py-3"><Badge>{permission.category}</Badge></td></tr>)}
          {tab === "scopes" && (visibleRows as ScopeRecord[]).map((scope) => <tr key={scope.id} className="border-b border-border/60 last:border-0"><td className="px-3 py-3">{scope.userName ?? scope.userId}</td><td className="px-3 py-3">{scope.organizationUnitName ?? scope.organizationUnitId}</td><td className="px-3 py-3"><div className="flex items-center gap-2"><Badge>{scope.scopeType}</Badge><Button size="sm" variant="outline" onClick={() => void removeScope(scope)}>إلغاء الإسناد</Button></div></td></tr>)}
        </tbody></table></div>}
      </CardContent>
    </Card>
    {notice && state !== "error" && <p role="status" className="text-xs text-amber-300">{notice}</p>}
    {form && <dialog ref={dialogRef} aria-labelledby="identity-form-title" className="m-0 mt-auto max-h-[90dvh] w-full max-w-xl overflow-y-auto rounded-t-2xl border border-border bg-card p-5 text-foreground shadow-2xl backdrop:bg-black/60 sm:m-auto sm:rounded-2xl" onCancel={(event) => { event.preventDefault(); setForm(null); }} onClick={(event) => { if (event.target === event.currentTarget) setForm(null); }}>
        <header className="mb-5 flex items-start justify-between"><div><h2 id="identity-form-title" className="text-lg font-bold">{form.kind === "user" ? (form.id ? "تعديل حساب مستخدم" : "إنشاء حساب مستخدم") : form.kind === "role" ? (form.id ? "تعديل دور" : "إنشاء دور جديد") : "إسناد نطاق تنظيمي"}</h2><p className="mt-1 text-xs text-muted-foreground">تُطبق قواعد التحقق والصلاحيات في خادم GOSI.</p></div><button type="button" onClick={() => setForm(null)} aria-label="إغلاق النافذة" className="grid size-9 place-items-center rounded-lg hover:bg-muted"><X className="size-4" /></button></header>
        <form onSubmit={save} className="space-y-4">
          {form.kind === "user" ? <>
            <InputField label="اسم العرض" value={userForm.displayName} onChange={(value) => setUserForm((current) => ({ ...current, displayName: value }))} required autoFocus />
            <InputField label="اسم المستخدم" value={userForm.userName} onChange={(value) => setUserForm((current) => ({ ...current, userName: value }))} required dir="ltr" />
            <InputField label="البريد الإلكتروني" type="email" value={userForm.email} onChange={(value) => setUserForm((current) => ({ ...current, email: value }))} required dir="ltr" />
            <InputField label={form.id ? "كلمة مرور جديدة (اختياري)" : "كلمة مرور مؤقتة"} type="password" value={userForm.temporaryPassword} onChange={(value) => setUserForm((current) => ({ ...current, temporaryPassword: value }))} required={!form.id} dir="ltr" helper="لا تترك كلمة المرور في سجل المتصفح؛ يخزن الخادم التجزئة فقط." />
            <InputField label="الأدوار (رموز مفصولة بفاصلة)" value={userForm.roleNames} onChange={(value) => setUserForm((current) => ({ ...current, roleNames: value }))} placeholder="CaseOfficer, Reviewer" dir="ltr" />
          </> : form.kind === "role" ? <>
            <InputField label="اسم الدور" value={roleForm.name} onChange={(value) => setRoleForm((current) => ({ ...current, name: value }))} required autoFocus />
            <InputField label="الوصف" value={roleForm.description} onChange={(value) => setRoleForm((current) => ({ ...current, description: value }))} />
            <InputField label="رموز الصلاحيات (مفصولة بفاصلة)" value={roleForm.permissions} onChange={(value) => setRoleForm((current) => ({ ...current, permissions: value }))} dir="ltr" placeholder="insured.read, employer.read" />
          </> : <>
            <InputField label="معرّف المستخدم" value={scopeForm.userId} onChange={(value) => setScopeForm((current) => ({ ...current, userId: value }))} required dir="ltr" />
            <InputField label="معرّف الوحدة التنظيمية" value={scopeForm.organizationUnitId} onChange={(value) => setScopeForm((current) => ({ ...current, organizationUnitId: value }))} required dir="ltr" />
            <InputField label="نوع النطاق" value={scopeForm.scopeType} onChange={(value) => setScopeForm((current) => ({ ...current, scopeType: value }))} required dir="ltr" helper="يجب أن يطابق نوع النطاق المعرّف في سياسة التفويض بالخادم." />
          </>}
          {formError && <p role="alert" className="rounded-xl border border-rose-500/20 bg-rose-500/10 p-3 text-xs text-rose-300">{formError}</p>}
          <footer className="flex flex-col-reverse gap-2 border-t border-border pt-4 sm:flex-row sm:justify-end"><Button type="button" variant="outline" onClick={() => setForm(null)}>إلغاء</Button><Button type="submit" disabled={saving}>{saving ? <LoaderCircle className="size-4 animate-spin" /> : <Check className="size-4" />}{saving ? "جارٍ الحفظ..." : "حفظ"}</Button></footer>
        </form>
    </dialog>}
  </div>;
}

function InputField({ label, value, onChange, required, placeholder, type = "text", dir, helper, autoFocus }: { label: string; value: string; onChange: (value: string) => void; required?: boolean; placeholder?: string; type?: string; dir?: "ltr" | "rtl"; helper?: string; autoFocus?: boolean }) {
  return <label className="block space-y-1.5 text-xs font-medium">{label}<input autoFocus={autoFocus} type={type} value={value} onChange={(event) => onChange(event.target.value)} required={required} placeholder={placeholder} dir={dir} className="h-11 w-full rounded-xl border border-border bg-background px-3 text-sm outline-none transition focus:border-primary" />{helper && <span className="block text-[10px] font-normal leading-5 text-muted-foreground">{helper}</span>}</label>;
}
function Summary({ icon: Icon, label, value, description }: { icon: typeof Users; label: string; value: string; description: string }) {
  return <Card><CardContent className="flex items-center gap-3 p-4"><div className="grid size-10 place-items-center rounded-xl bg-primary/10 text-primary"><Icon className="size-5" /></div><div><p className="text-[11px] text-muted-foreground">{label}</p><p className="mt-1 text-xl font-bold tabular-nums">{value}</p><p className="mt-0.5 text-[10px] text-muted-foreground">{description}</p></div></CardContent></Card>;
}
function State({ icon: Icon, title, description, action }: { icon: typeof Users; title: string; description: string; action?: () => void }) {
  return <div className="flex min-h-56 flex-col items-center justify-center px-5 text-center"><div className="grid size-12 place-items-center rounded-2xl bg-secondary text-muted-foreground"><Icon className="size-5" /></div><h3 className="mt-4 text-sm font-semibold">{title}</h3><p className="mt-2 max-w-md text-xs leading-6 text-muted-foreground">{description}</p>{action && <Button size="sm" variant="outline" className="mt-4" onClick={action}><RefreshCw className="size-3.5" />إعادة المحاولة</Button>}</div>;
}
