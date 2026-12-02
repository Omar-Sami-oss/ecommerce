import Link from "next/link";
import { notFound } from "next/navigation";
import { getProduct } from "@/lib/api";

export const instant = false;

export default async function ProductPage({
  params
}: {
  params: Promise<{ slug: string }>;
}) {
  const { slug } = await params;
  const product = await getProduct(slug);
  if (!product) notFound();

  return (
    <main className="mx-auto grid max-w-7xl gap-10 px-6 py-12 lg:grid-cols-2 lg:px-8 lg:py-16">
      <div className="flex aspect-4/5 items-center justify-center rounded-sm bg-[#e6e2d8] text-9xl text-stone-300">
        {product.name.charAt(0)}
      </div>
      <div className="lg:py-10">
        <Link href="/" className="text-sm text-stone-500 hover:text-stone-950">← Back to shop</Link>
        <p className="mt-10 text-xs font-semibold uppercase tracking-[0.2em] text-stone-500">{product.category}</p>
        <h1 className="mt-3 font-serif text-5xl tracking-tight">{product.name}</h1>
        <p className="mt-5 text-xl">${product.price.toFixed(2)}</p>
        <p className="mt-8 max-w-lg leading-7 text-stone-600">{product.description}</p>
        <div className="mt-10 flex gap-3">
          <button className="flex-1 rounded-full bg-stone-950 px-6 py-4 font-medium text-white hover:bg-stone-700">
            Add to cart
          </button>
        </div>
        <p className="mt-4 text-sm text-stone-500">{product.stockQuantity} in stock</p>
      </div>
    </main>
  );
}
