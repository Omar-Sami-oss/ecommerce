import Link from "next/link";

export default function AdminPage() {
  return (
    <main className="mx-auto max-w-7xl px-6 py-12 lg:px-8">
      <p className="text-xs font-semibold uppercase tracking-[0.2em] text-stone-500">Administration</p>
      <h1 className="mt-3 font-serif text-5xl">Store management</h1>
      <div className="mt-10 grid gap-5 sm:grid-cols-2 lg:grid-cols-3">
        {[
          ["Products", "Create and update the catalog", "/admin/products"],
          ["Categories", "Organize storefront collections", "/admin/categories"],
          ["Orders", "Review and update fulfillment", "/admin/orders"]
        ].map(([title, description, href]) => (
          <Link key={title} href={href} className="rounded-sm border border-stone-200 bg-white p-6 transition hover:-translate-y-1 hover:border-stone-400">
            <h2 className="text-lg font-semibold">{title}</h2>
            <p className="mt-2 text-sm text-stone-500">{description}</p>
          </Link>
        ))}
      </div>
    </main>
  );
}
