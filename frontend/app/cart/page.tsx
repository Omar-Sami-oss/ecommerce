"use client";

export default function CartPage() {
  return (
    <main className="mx-auto max-w-7xl px-6 py-16 lg:px-8">
      <h1 className="font-serif text-5xl">Your cart</h1>
      <div className="mt-10 grid gap-10 lg:grid-cols-[1fr_360px]">
        <div className="rounded-sm border border-dashed border-stone-300 py-24 text-center text-stone-500">
          Your cart is empty.
        </div>
        <aside className="h-fit rounded-sm bg-stone-950 p-6 text-white">
          <h2 className="text-lg font-semibold">Order summary</h2>
          <div className="mt-6 flex justify-between border-t border-white/20 pt-5">
            <span>Subtotal</span>
            <span>$0.00</span>
          </div>
          <button className="mt-6 w-full rounded-full bg-white px-5 py-3 font-medium text-stone-950" disabled>
            Continue to checkout
          </button>
        </aside>
      </div>
    </main>
  );
}
