"use client";
import { useEffect } from "react";
import { useRouter } from "next/navigation";

export default function HomePage() {
  const router = useRouter();
  useEffect(() => {
    const token = localStorage.getItem("token");
    router.push(token ? "/admin" : "/login");
  }, []);
  return (
    <div className="min-h-screen flex items-center justify-center bg-slate-900">
      <div className="text-slate-400 text-sm animate-pulse">Loading...</div>
    </div>
  );
}
