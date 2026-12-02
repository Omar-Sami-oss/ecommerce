export type Product = {
  id: number;
  name: string;
  slug: string;
  description: string;
  price: number;
  compareAtPrice?: number | null;
  stockQuantity: number;
  imageUrl?: string | null;
  category: string;
};

export type Category = {
  id: number;
  name: string;
  slug: string;
};

export const API_URL = process.env.NEXT_PUBLIC_API_URL ?? "http://localhost:5065";

export async function getProducts(search?: string): Promise<Product[]> {
  const params = new URLSearchParams();
  if (search) params.set("search", search);

  const response = await fetch(`${API_URL}/api/catalog/products${params.size ? `?${params}` : ""}`, {
    cache: "no-store"
  });

  if (!response.ok) return [];
  return response.json();
}

export async function getProduct(slug: string): Promise<Product | null> {
  const response = await fetch(`${API_URL}/api/catalog/products/${encodeURIComponent(slug)}`, {
    cache: "no-store"
  });
  if (!response.ok) return null;
  return response.json();
}

export async function getCategories(): Promise<Category[]> {
  const response = await fetch(`${API_URL}/api/catalog/categories`, { cache: "no-store" });
  if (!response.ok) return [];
  return response.json();
}
