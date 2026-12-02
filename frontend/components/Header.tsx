import Link from "next/link";

export function Header() {
  return (
    <header className="sticky top-0 z-40 border-b border-stone-200/80 bg-white/95 backdrop-blur">
      <div className="mx-auto flex h-16 max-w-7xl items-center justify-between px-6 lg:px-8">
        <Link href="/" className="font-serif text-2xl font-semibold tracking-tight text-stone-950">
          North &amp; Pine
        </Link>
        <nav className="flex items-center gap-6 text-sm font-medium text-stone-700">
          <Link href="/" className="transition hover:text-stone-950">Shop</Link>
          <Link href="/login" className="transition hover:text-stone-950">Account</Link>
          <Link href="/cart" className="rounded-full bg-stone-950 px-4 py-2 text-white transition hover:bg-stone-700">
            Cart
          </Link>
        </nav>
      </div>
    </header>
  );
}
