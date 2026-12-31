"use client";

import { useCallback, useEffect, useMemo, useState, type FormEvent } from "react";
import { Building2, ChevronDown, ChevronLeft, CircleAlert, FolderTree, Plus, RefreshCw, ShieldAlert, X } from "lucide-react";
import { Badge } from "@/components/ui/badge";
import { Button } from "@/components/ui/button";
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from "@/components/ui/card";

type Unit = {
  id: string; code: string; name: string; unitTypeCode: string; parentId: string | null;
  status: "active" | "suspended" | "retired"; effectiveFrom: string; effectiveTo: string | null; version: number;
};
type UnitNode = Unit & { children: UnitNode[] };
type LoadState = "loading" | "ready" | "unauthorized" | "unavailable" | "error";
const statusLabel: Record<Unit["status"], string> = { active: "فعالة", suspended: "موقوفة", retired: "متقاعدة" };

export function OrganizationWorkspace() {
  const [units, setUnits] = useState<Unit[]>([]);
  const [state, setState] = useState<LoadState>("loading");
  const [message, setMessage] = useState<string | null>(null);
  const [showCreate, setShowCreate] = useState(false);
  const [saving, setSaving] = useState(false);
  const [form, setForm] = useState({
    code: "", name: "", unitTypeCode: "BRANCH", parentId: "",
    effectiveFrom: new Date().toISOString().slice(0, 10), effectiveTo: "",
  });

  const load = useCallback(async () => {
    setState("loading");
    setMessage(null);
    try {
      const response = await fetch("/api/platform/organization-units", { cache: "no-store", headers: { accept: "application/json" } });
      if (response.status === 401 || response.status === 403) { setState("unauthorized"); return; }
      if (response.status === 503) { setState("unavailable"); return; }
      if (!response.ok) throw new Error("تعذر تحميل الهيكل التنظيمي.");
      setUnits(await response.json() as Unit[]);
      setState("ready");
    } catch (error) {
      setMessage(error instanceof Error ? error.message : "حدث خطأ غير متوقع.");
      setState("error");
    }
  }, []);

  useEffect(() => { const timer = window.setTimeout(() => void load(), 0); return () => window.clearTimeout(timer); }, [load]);
  const tree = useMemo(() => buildTree(units), [units]);
  const roots = units.filter((unit) => unit.parentId === null);
  const activeCount = units.filter((unit) => unit.status === "active").length;

  async function createUnit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setSaving(true);
    setMessage(null);
    try {
      const response = await fetch("/api/platform/organization-units", {
        method: "POST",
        headers: { "content-type": "application/json", accept: "application/json" },
        body: JSON.stringify({
          code: form.code, name: form.name, unitTypeCode: form.unitTypeCode,
          parentId: form.parentId || null, effectiveFrom: form.effectiveFrom, effectiveTo: form.effectiveTo || null,
        }),
      });
      if (response.status === 401 || response.status === 403) {
        setState("unauthorized");
        setMessage("يلزم تسجيل الدخول بصلاحية organization.units.manage.");
        return;
      }
      if (response.status === 503) { setState("unavailable"); setMessage("خدمة API غير متاحة أو لم تُضبط بعد."); return; }
      if (response.status === 400) {
        const body = await response.json() as { errors?: Record<string, string[]> };
        setMessage(Object.values(body.errors ?? {}).flat().join(" ") || "يرجى مراجعة بيانات الوحدة.");
        return;
      }
      if (response.status === 409) { setMessage("رمز الوحدة مستخدم مسبقاً ضمن المستوى التنظيمي نفسه."); return; }
      if (!response.ok) throw new Error("تعذر إنشاء الوحدة التنظيمية.");
      setShowCreate(false);
      setForm({ code: "", name: "", unitTypeCode: "BRANCH", parentId: "", effectiveFrom: new Date().toISOString().slice(0, 10), effectiveTo: "" });
      await load();
    } catch (error) {
      setMessage(error instanceof Error ? error.message : "حدث خطأ غير متوقع.");
    } finally {
      setSaving(false);
    }
  }

  return (
    <div className="space-y-6 pb-8">
      <header className="flex flex-col justify-between gap-4 sm:flex-row sm:items-end">
        <div>
          <div className="flex items-center gap-2 text-xs text-muted-foreground"><span>إدارة المؤسسة</span><span>/</span><span className="text-foreground">الهيكل التنظيمي</span></div>
          <h1 className="mt-2 text-2xl font-bold tracking-tight sm:text-[28px]">الهيكل التنظيمي</h1>
          <p className="mt-1.5 text-sm text-muted-foreground">أنشئ التسلسل الإداري المناسب للمؤسسة دون فرض أنواع فروع أو أقسام ثابتة.</p>
        </div>
        <div className="flex gap-2">
          <Button size="sm" variant="outline" onClick={() => void load()} disabled={state === "loading"}><RefreshCw className="size-4" /> تحديث</Button>
          <Button size="sm" onClick={() => setShowCreate((value) => !value)}>{showCreate ? <X className="size-4" /> : <Plus className="size-4" />}{showCreate ? "إغلاق النموذج" : "إضافة وحدة"}</Button>
        </div>
      </header>

      <div className="flex items-start gap-3 rounded-2xl border border-sky-500/20 bg-sky-500/[0.06] px-4 py-3">
        <ShieldAlert className="mt-0.5 size-4 shrink-0 text-sky-300" />
        <div><p className="text-xs font-semibold">مؤسسة واحدة لكل تثبيت</p><p className="mt-1 text-[11px] leading-5 text-muted-foreground">قد تضم المؤسسة مناطق وفروعاً وأقساماً وصناديق ومراكز خدمة. أنواع الوحدات رموز قابلة للتعريف وليست بنية متعددة المؤسسات.</p></div>
      </div>

      {showCreate && <Card>
        <CardHeader><CardTitle>إضافة وحدة تنظيمية</CardTitle><CardDescription>تُنشأ الوحدة بحالة فعالة. نقل الوحدات وحذفها غير متاحين في هذه المرحلة.</CardDescription></CardHeader>
        <CardContent>
          <form onSubmit={createUnit} className="grid gap-4 sm:grid-cols-2 xl:grid-cols-3">
            <Field label="رمز الوحدة" value={form.code} onChange={(value) => setForm((current) => ({ ...current, code: value }))} required placeholder="BRANCH-01" />
            <Field label="اسم الوحدة" value={form.name} onChange={(value) => setForm((current) => ({ ...current, name: value }))} required placeholder="فرع صنعاء" />
            <Field label="نوع الوحدة (رمز)" value={form.unitTypeCode} onChange={(value) => setForm((current) => ({ ...current, unitTypeCode: value }))} required placeholder="BRANCH" />
            <label className="block space-y-1.5 text-xs font-medium">الوحدة الأم
              <select value={form.parentId} onChange={(event) => setForm((current) => ({ ...current, parentId: event.target.value }))} className="h-10 w-full rounded-xl border border-border bg-background px-3 text-sm outline-none focus:border-primary">
                <option value="">وحدة جذرية</option>
                {units.filter((unit) => unit.status === "active").map((unit) => <option key={unit.id} value={unit.id}>{unit.name} · {unit.code}</option>)}
              </select>
            </label>
            <Field label="ساري من" type="date" value={form.effectiveFrom} onChange={(value) => setForm((current) => ({ ...current, effectiveFrom: value }))} required />
            <Field label="ساري حتى (اختياري)" type="date" value={form.effectiveTo} onChange={(value) => setForm((current) => ({ ...current, effectiveTo: value }))} />
            <div className="flex items-end gap-2 sm:col-span-2 xl:col-span-3"><Button type="submit" disabled={saving}>{saving ? "جارٍ الإنشاء..." : "إنشاء الوحدة"}</Button><Button type="button" variant="outline" onClick={() => setShowCreate(false)}>إلغاء</Button></div>
          </form>
          {message && <p role="alert" className="mt-3 text-xs text-rose-300">{message}</p>}
        </CardContent>
      </Card>}

      <div className="grid gap-3 sm:grid-cols-3">
        <Metric label="إجمالي الوحدات" value={units.length.toLocaleString("ar")} note="الوحدات المسجلة" />
        <Metric label="الوحدات الجذرية" value={roots.length.toLocaleString("ar")} note="بلا وحدة أم" />
        <Metric label="الوحدات الفعالة" value={activeCount.toLocaleString("ar")} note="متاحة للإسناد الجديد" />
      </div>

      <Card>
        <CardHeader className="flex flex-row items-center justify-between">
          <div><CardTitle>شجرة المؤسسة</CardTitle><CardDescription className="mt-1">العلاقة الهرمية من الوحدات الجذرية إلى الوحدات التابعة.</CardDescription></div>
          <Badge variant="neutral">{units.length.toLocaleString("ar")} وحدة</Badge>
        </CardHeader>
        <CardContent>
          {state === "loading" && <State icon={RefreshCw} title="جارٍ تحميل الهيكل" description="يتم جلب الوحدات التنظيمية من API." />}
          {state === "unauthorized" && <State icon={ShieldAlert} title="يلزم تسجيل الدخول" description="تتطلب هذه الوحدة صلاحية organization.units.read. لا تُعرض بيانات محلية أو تجريبية بديلة." />}
          {state === "unavailable" && <State icon={CircleAlert} title="الخدمة غير متاحة" description="تحقق من ضبط PLATFORM_API_BASE_URL وتشغيل خدمة API." />}
          {state === "error" && <State icon={CircleAlert} title="تعذر تحميل الهيكل" description={message ?? "حدث خطأ أثناء الاتصال."} />}
          {state === "ready" && units.length === 0 && <State icon={FolderTree} title="لم يُنشأ الهيكل بعد" description="ابدأ بإضافة الوحدة الجذرية للمؤسسة، ثم أضف المناطق والفروع والوحدات التابعة." />}
          {state === "ready" && units.length > 0 && <div className="space-y-2">{tree.map((node) => <UnitTree key={node.id} node={node} depth={0} />)}</div>}
        </CardContent>
      </Card>
      {message && !showCreate && <p role="status" className="text-xs text-rose-300">{message}</p>}
    </div>
  );
}

function buildTree(units: Unit[]): UnitNode[] {
  const nodes = new Map(units.map((unit) => [unit.id, { ...unit, children: [] as UnitNode[] }]));
  const roots: UnitNode[] = [];
  for (const node of nodes.values()) {
    const parent = node.parentId ? nodes.get(node.parentId) : undefined;
    if (parent) parent.children.push(node);
    else roots.push(node);
  }
  const sort = (items: UnitNode[]) => { items.sort((left, right) => left.name.localeCompare(right.name, "ar")); items.forEach((item) => sort(item.children)); };
  sort(roots);
  return roots;
}

function UnitTree({ node, depth }: { node: UnitNode; depth: number }) {
  const [expanded, setExpanded] = useState(true);
  const hasChildren = node.children.length > 0;
  return <div>
    <div className="flex items-center gap-2 rounded-xl border border-border/70 bg-background/60 px-3 py-3" style={{ marginRight: (depth * 18) + "px" }}>
      <button type="button" aria-label={expanded ? "طي الوحدات التابعة" : "توسيع الوحدات التابعة"} aria-expanded={expanded} onClick={() => setExpanded((value) => !value)} disabled={!hasChildren} className="grid size-7 shrink-0 place-items-center rounded-lg text-muted-foreground hover:bg-muted disabled:opacity-30">
        {hasChildren ? (expanded ? <ChevronDown className="size-4" /> : <ChevronLeft className="size-4" />) : <span className="size-1.5 rounded-full bg-muted-foreground/50" />}
      </button>
      <div className="grid size-9 shrink-0 place-items-center rounded-xl bg-primary/10 text-primary"><Building2 className="size-4" /></div>
      <div className="min-w-0 flex-1"><p className="truncate text-sm font-semibold">{node.name}</p><p className="mt-1 truncate text-[10px] text-muted-foreground"><span dir="ltr">{node.code}</span> · <span dir="ltr">{node.unitTypeCode}</span></p></div>
      <Badge variant={node.status === "active" ? "success" : node.status === "suspended" ? "warning" : "neutral"}>{statusLabel[node.status]}</Badge>
      <span className="hidden text-[10px] tabular-nums text-muted-foreground sm:inline">v{node.version}</span>
    </div>
    {expanded && hasChildren && <div className="mt-2 space-y-2 border-r border-border/80 pr-3">{node.children.map((child) => <UnitTree key={child.id} node={child} depth={depth + 1} />)}</div>}
  </div>;
}

function Field({ label, value, onChange, required, placeholder, type = "text" }: {
  label: string; value: string; onChange: (value: string) => void; required?: boolean; placeholder?: string; type?: "text" | "date";
}) {
  return <label className="block space-y-1.5 text-xs font-medium">{label}<input type={type} value={value} onChange={(event) => onChange(event.target.value)} required={required} placeholder={placeholder} className="h-10 w-full rounded-xl border border-border bg-background px-3 text-sm outline-none transition focus:border-primary" /></label>;
}

function Metric({ label, value, note }: { label: string; value: string; note: string }) {
  return <Card><CardContent className="flex items-center gap-3 p-4"><div className="grid size-10 place-items-center rounded-xl bg-primary/10 text-primary"><FolderTree className="size-5" /></div><div><p className="text-[11px] text-muted-foreground">{label}</p><p className="mt-1 text-xl font-bold tabular-nums">{value}</p><p className="mt-0.5 text-[10px] text-muted-foreground">{note}</p></div></CardContent></Card>;
}

function State({ icon: Icon, title, description }: { icon: typeof Building2; title: string; description: string }) {
  return <div className="flex min-h-56 flex-col items-center justify-center px-5 text-center"><div className="grid size-12 place-items-center rounded-2xl bg-secondary text-muted-foreground"><Icon className="size-5" /></div><h3 className="mt-4 text-sm font-semibold">{title}</h3><p className="mt-2 max-w-md text-xs leading-6 text-muted-foreground">{description}</p></div>;
}
