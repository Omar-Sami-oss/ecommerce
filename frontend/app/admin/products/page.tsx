export default function AdminProductsPage() {
  return (
    <main className="mx-auto max-w-7xl px-6 py-12 lg:px-8">
      <div className="flex items-center justify-between">
        <div>
          <p className="text-xs font-semibold uppercase tracking-[0.2em] text-stone-500">Catalog</p>
          <h1 className="mt-3 font-serif text-4xl">Products</h1>
        </div>
        <button className="rounded-full bg-stone-950 px-5 py-2.5 text-sm text-white">Add product</button>
      </div>
      <div className="mt-8 overflow-hidden rounded-sm border border-stone-200 bg-white">
        <div className="grid grid-cols-[1fr_120px_100px] border-b border-stone-200 px-5 py-3 text-xs font-semibold uppercase tracking-wider text-stone-500">
          <span>Product</span><span>Status</span><span>Price</span>
        </div>
        <div className="px-5 py-16 text-center text-sm text-stone-500">Connect this view to the admin catalog API.</div>
      </div>
    </main>
  );
}
