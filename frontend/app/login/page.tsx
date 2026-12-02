"use client";

import { FormEvent, useState } from "react";
import { API_URL } from "@/lib/api";

export default function LoginPage() {
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [message, setMessage] = useState("");

  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    setMessage("");
    const response = await fetch(`${API_URL}/api/auth/login`, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ email, password })
    });

    if (!response.ok) {
      setMessage("Invalid email or password.");
      return;
    }

    const data = await response.json() as { accessToken: string };
    localStorage.setItem("ecommerce_token", data.accessToken);
    setMessage("Signed in successfully.");
  }

  return (
    <main className="mx-auto max-w-md px-6 py-20">
      <p className="text-xs font-semibold uppercase tracking-[0.2em] text-stone-500">Welcome back</p>
      <h1 className="mt-3 font-serif text-4xl">Sign in</h1>
      <form onSubmit={submit} className="mt-8 space-y-4">
        <label className="block text-sm font-medium">
          Email
          <input type="email" required value={email} onChange={(event) => setEmail(event.target.value)} className="mt-2 w-full rounded-lg border border-stone-300 bg-white px-4 py-3 outline-none focus:border-stone-900" />
        </label>
        <label className="block text-sm font-medium">
          Password
          <input type="password" required value={password} onChange={(event) => setPassword(event.target.value)} className="mt-2 w-full rounded-lg border border-stone-300 bg-white px-4 py-3 outline-none focus:border-stone-900" />
        </label>
        <button type="submit" className="w-full rounded-full bg-stone-950 px-6 py-3.5 font-medium text-white hover:bg-stone-700">Sign in</button>
      </form>
      {message && <p className="mt-5 text-sm text-stone-600">{message}</p>}
    </main>
  );
}
