import Link from "next/link";
import { getCategories, getProducts } from "@/lib/api";

export const instant = false;

export default async function Home({
  searchParams
}: {
  searchParams: Promise<{ search?: string }>;
}) {
  const { search } = await searchParams;
  const [products, categories] = await Promise.all([
    getProducts(search),
    getCategories()
  ]);

  return (
    <main>
      <section className="border-b border-stone-200 bg-[#ece8df]">
        <div className="mx-auto grid max-w-7xl gap-8 px-6 py-20 lg:grid-cols-[1fr_0.7fr] lg:px-8 lg:py-28">
          <div>
            <p className="mb-5 text-xs font-semibold uppercase tracking-[0.24em] text-stone-600">New season / 2026</p>
            <h1 className="max-w-3xl font-serif text-5xl leading-[0.95] tracking-tight sm:text-7xl">
              Objects for<br />everyday living.
            </h1>
          </div>
          <div className="flex items-end">
            <p className="max-w-md text-lg leading-8 text-stone-600">
              A considered collection of useful essentials, designed to feel timeless and made to be lived with.
            </p>
          </div>
        </div>
      </section>

      <section className="mx-auto max-w-7xl px-6 py-16 lg:px-8">
        <form className="mb-10 flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
          <div className="flex gap-2 overflow-x-auto">
            <Link href="/" className="rounded-full bg-stone-950 px-4 py-2 text-sm text-white">All</Link>
            {categories.map((category) => (
              <button key={category.id} type="button" className="whitespace-nowrap rounded-full border border-stone-300 px-4 py-2 text-sm text-stone-700">
                {category.name}
              </button>
            ))}
          </div>
          <input
            name="search"
            defaultValue={search ?? ""}
            placeholder="Search the collection"
            className="w-full rounded-full border border-stone-300 bg-white px-5 py-2.5 text-sm outline-none sm:w-72 focus:border-stone-900"
          />
        </form>

        {products.length === 0 ? (
          <div className="rounded-2xl border border-dashed border-stone-300 py-20 text-center text-stone-500">
            No products found. Check that the .NET API is running.
          </div>
        ) : (
          <div className="grid gap-x-5 gap-y-10 sm:grid-cols-2 lg:grid-cols-3">
            {products.map((product) => (
              <Link key={product.id} href={`/products/${product.slug}`} className="group">
                <div className="relative aspect-4/5 overflow-hidden rounded-sm bg-[#e6e2d8]">
                  {product.compareAtPrice && (
                    <span className="absolute left-3 top-3 z-10 rounded-full bg-white px-3 py-1 text-xs font-semibold">
                      Sale
                    </span>
                  )}
                  <div className="flex h-full items-center justify-center text-7xl text-stone-300 transition duration-500 group-hover:scale-105">
                    {product.name.charAt(0)}
                  </div>
                </div>
                <div className="mt-4 flex justify-between gap-4">
                  <div>
                    <h2 className="font-medium text-stone-950">{product.name}</h2>
                    <p className="mt-1 text-sm text-stone-500">{product.category}</p>
                  </div>
                  <p className="font-medium">
                    ${product.price.toFixed(2)}
                  </p>
                </div>
              </Link>
            ))}
          </div>
        )}
      </section>
    </main>
  );
}
