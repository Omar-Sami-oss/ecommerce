export default function AdminOrdersPage() {
  return (
    <main className="mx-auto max-w-7xl px-6 py-12 lg:px-8">
      <h1 className="font-serif text-4xl">Orders</h1>
      <div className="mt-8 overflow-hidden rounded-sm border border-stone-200 bg-white">
        <div className="grid grid-cols-3 border-b border-stone-200 px-5 py-3 text-xs font-semibold uppercase tracking-wider text-stone-500">
          <span>Order</span><span>Status</span><span>Total</span>
        </div>
        <div className="px-5 py-16 text-center text-sm text-stone-500">No orders to review.</div>
      </div>
    </main>
  );
}
