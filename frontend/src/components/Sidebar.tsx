"use client";
import { useEffect, useState } from "react";
import { getUserTree } from "@/services/api";
import Link from "next/link";
import { useRouter } from "next/navigation";

type MenuNode = {
  id: number;
  label: string;
  path?: string;
  icon?: string;
  isActive: boolean;
  children?: MenuNode[];
};

export default function Sidebar() {
  const router = useRouter();
  const [tree, setTree] = useState<MenuNode[]>([]);
  const [openMenus, setOpenMenus] = useState<Record<number, boolean>>({});
  const [userInfo, setUserInfo] = useState<{ username: string; role: string } | null>(null);

  useEffect(() => {
    if (typeof window !== "undefined") {
      const user = localStorage.getItem("user");
      if (user) setUserInfo(JSON.parse(user));
    }
    getUserTree().then(setTree).catch(err => console.error("Sidebar fetch failed", err));
  }, []);

  const toggleMenu = (id: number) => {
    setOpenMenus(prev => ({ ...prev, [id]: !prev[id] }));
  };

  const handleLogout = () => {
    localStorage.removeItem("token");
    localStorage.removeItem("user");
    router.push("/login");
  };

  const renderTree = (nodes: MenuNode[], depth = 0) => {
    if (!nodes || nodes.length === 0) return null;
    return (
      <ul className={depth > 0 ? "ml-3 border-l border-slate-700 pl-3 mt-1" : "px-3"}>
        {nodes.map(node => (
          <li key={node.id} className="my-0.5">
            <div
              className="flex items-center gap-2 py-2 px-2.5 rounded-md cursor-pointer text-slate-300 hover:text-white hover:bg-slate-700/60 transition-all duration-150 group"
              onClick={() => node.children?.length ? toggleMenu(node.id) : undefined}
            >
              {/* Icon */}
              {node.icon ? (
                <span className="text-sm w-4 text-center">{node.icon}</span>
              ) : (
                <span className="w-1.5 h-1.5 rounded-full bg-slate-500 group-hover:bg-indigo-400 transition-colors ml-1 shrink-0"></span>
              )}

              {/* Label */}
              {node.path && !node.children?.length ? (
                <Link
                  href={node.path}
                  className="flex-1 text-sm truncate"
                  onClick={e => e.stopPropagation()}
                >
                  {node.label}
                </Link>
              ) : (
                <span className="flex-1 text-sm font-medium truncate">{node.label}</span>
              )}

              {/* Chevron for parents */}
              {node.children && node.children.length > 0 && (
                <svg
                  className={`w-3 h-3 text-slate-500 transition-transform duration-200 shrink-0 ${openMenus[node.id] ? "rotate-180" : ""}`}
                  fill="none" viewBox="0 0 24 24" stroke="currentColor"
                >
                  <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2.5} d="M19 9l-7 7-7-7" />
                </svg>
              )}
            </div>

            {/* Children */}
            {node.children && node.children.length > 0 && openMenus[node.id] && (
              renderTree(node.children, depth + 1)
            )}
          </li>
        ))}
      </ul>
    );
  };

  return (
    <div className="w-60 bg-slate-900 text-white h-screen flex flex-col shrink-0 border-r border-slate-800">
      {/* Logo */}
      <div className="px-4 py-5 border-b border-slate-800">
        <div className="flex items-center gap-2.5">
          <div className="w-7 h-7 rounded-md bg-indigo-600 flex items-center justify-center shrink-0">
            <svg className="w-3.5 h-3.5 text-white" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M4 6h16M4 12h8m-8 6h16" />
            </svg>
          </div>
          <span className="font-bold text-sm text-white">Dynamic UI</span>
        </div>
      </div>

      {/* Navigation */}
      <div className="flex-1 py-3 overflow-y-auto">
        {tree.length === 0 ? (
          <p className="text-xs text-slate-500 px-4 py-2">No menus assigned yet.</p>
        ) : (
          renderTree(tree)
        )}
      </div>

      {/* User Footer */}
      {userInfo && (
        <div className="px-4 py-3 border-t border-slate-800">
          <div className="flex items-center gap-2 mb-2">
            <div className="w-7 h-7 rounded-full bg-indigo-600 flex items-center justify-center text-xs font-bold uppercase">
              {userInfo.username[0]}
            </div>
            <div className="flex-1 min-w-0">
              <p className="text-xs font-medium text-white truncate">{userInfo.username}</p>
              <p className="text-xs text-slate-400 truncate">{userInfo.role}</p>
            </div>
          </div>
          <button
            onClick={handleLogout}
            className="w-full text-xs text-slate-400 hover:text-red-400 transition py-1 text-left"
          >
            → Sign out
          </button>
        </div>
      )}
    </div>
  );
}
