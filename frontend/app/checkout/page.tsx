export default function CheckoutPage() {
  return (
    <main className="mx-auto max-w-3xl px-6 py-16">
      <p className="text-xs font-semibold uppercase tracking-[0.2em] text-stone-500">Secure checkout</p>
      <h1 className="mt-3 font-serif text-5xl">Delivery details</h1>
      <form className="mt-10 grid gap-5 sm:grid-cols-2">
        {[
          ["Customer email", "email"],
          ["Full name", "text"],
          ["Address", "text"],
          ["City", "text"],
          ["Postal code", "text"],
          ["Country", "text"]
        ].map(([label, type], index) => (
          <label key={label} className={`${index === 2 ? "sm:col-span-2" : ""} text-sm font-medium`}>
            {label}
            <input type={type} className="mt-2 w-full rounded-lg border border-stone-300 bg-white px-4 py-3 outline-none focus:border-stone-900" />
          </label>
        ))}
        <button type="submit" className="mt-4 rounded-full bg-stone-950 px-6 py-4 font-medium text-white sm:col-span-2">Place order</button>
      </form>
    </main>
  );
}
