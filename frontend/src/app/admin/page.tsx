"use client";
import { useEffect, useState } from "react";
import { getTree, deleteMenu } from "@/services/api";
import MenuForm from "@/components/MenuForm";
import Link from "next/link";
import { useRouter } from "next/navigation";

type MenuNode = {
  id: number;
  label: string;
  path?: string;
  icon?: string;
  parentId?: number | null;
  orderNo: number;
  isActive: boolean;
  children?: MenuNode[];
};

export default function AdminDashboard() {
  const router = useRouter();
  const [tree, setTree] = useState<MenuNode[]>([]);
  const [editMenu, setEditMenu] = useState<MenuNode | null>(null);
  const [userInfo, setUserInfo] = useState<{ username: string; role: string } | null>(null);

  useEffect(() => {
    if (typeof window !== "undefined") {
      const user = localStorage.getItem("user");
      if (!user) { router.push("/login"); return; }
      setUserInfo(JSON.parse(user));
    }
    loadTree();
  }, []);

  const loadTree = () => {
    getTree().then(setTree).catch(() => router.push("/login"));
  };

  const handleDelete = async (id: number) => {
    if (!confirm("Soft delete this menu? (Will fail if it has active children)")) return;
    try {
      await deleteMenu(id);
      loadTree();
    } catch (err: any) {
      alert(err.response?.data?.message || err.message);
    }
  };

  const handleLogout = () => {
    localStorage.removeItem("token");
    localStorage.removeItem("user");
    router.push("/login");
  };

  const renderTree = (nodes: MenuNode[], depth = 0) => {
    if (!nodes || nodes.length === 0) return null;
    return (
      <ul className={depth > 0 ? "pl-6 border-l-2 border-gray-100 mt-1" : ""}>
        {nodes.map(node => (
          <li key={node.id} className="my-2">
            <div className={`flex items-center gap-3 p-3 rounded-lg border ${
              node.isActive ? "bg-white border-gray-100 shadow-sm" : "bg-gray-50 border-dashed border-gray-200 opacity-60"
            }`}>
              {node.icon && <span className="text-lg">{node.icon}</span>}
              <div className="flex-1 min-w-0">
                <span className="font-semibold text-gray-800 text-sm">{node.label}</span>
                <div className="flex gap-3 mt-0.5">
                  {node.path && <span className="text-xs text-indigo-500">{node.path}</span>}
                  <span className="text-xs text-gray-400">Order: {node.orderNo}</span>
                  <span className={`text-xs font-medium ${node.isActive ? "text-green-500" : "text-red-400"}`}>
                    {node.isActive ? "● Active" : "○ Inactive"}
                  </span>
                </div>
              </div>
              <div className="flex items-center gap-2 shrink-0">
                <button
                  onClick={() => setEditMenu(node)}
                  className="text-xs bg-amber-50 text-amber-600 border border-amber-200 px-2.5 py-1 rounded-md hover:bg-amber-100 transition font-medium"
                >
                  Edit
                </button>
                <button
                  onClick={() => handleDelete(node.id)}
                  className="text-xs bg-red-50 text-red-500 border border-red-200 px-2.5 py-1 rounded-md hover:bg-red-100 transition font-medium"
                >
                  Delete
                </button>
              </div>
            </div>
            {node.children && node.children.length > 0 && renderTree(node.children, depth + 1)}
          </li>
        ))}
      </ul>
    );
  };

  return (
    <div className="min-h-screen bg-gray-50">
      {/* Top Nav */}
      <header className="bg-white border-b border-gray-200 px-6 py-4 flex items-center justify-between sticky top-0 z-10">
        <div className="flex items-center gap-3">
          <div className="w-8 h-8 rounded-lg bg-indigo-600 flex items-center justify-center">
            <svg className="w-4 h-4 text-white" fill="none" viewBox="0 0 24 24" stroke="currentColor">
              <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M4 6h16M4 12h8m-8 6h16" />
            </svg>
          </div>
          <h1 className="text-lg font-bold text-gray-800">Sidebar Management</h1>
        </div>
        <div className="flex items-center gap-4">
          <nav className="flex gap-1">
            <Link href="/admin" className="text-sm px-3 py-1.5 rounded-md bg-indigo-50 text-indigo-600 font-medium">Menus</Link>
            <Link href="/admin/assign-role" className="text-sm px-3 py-1.5 rounded-md text-gray-600 hover:bg-gray-100 font-medium transition">Assign Role</Link>
            <Link href="/admin/assign-user" className="text-sm px-3 py-1.5 rounded-md text-gray-600 hover:bg-gray-100 font-medium transition">Assign User</Link>
          </nav>
          <div className="flex items-center gap-2 pl-4 border-l border-gray-200">
            {userInfo && (
              <span className="text-sm text-gray-500">
                <span className="font-medium text-gray-700">{userInfo.username}</span>
                <span className="ml-1 text-xs bg-indigo-100 text-indigo-600 px-1.5 py-0.5 rounded">{userInfo.role}</span>
              </span>
            )}
            <button onClick={handleLogout} className="text-sm text-red-400 hover:text-red-600 transition">Logout</button>
          </div>
        </div>
      </header>

      <div className="max-w-7xl mx-auto px-6 py-8 flex gap-8">
        {/* Tree View */}
        <div className="flex-1">
          <div className="flex items-center justify-between mb-4">
            <h2 className="font-semibold text-gray-700">All Menus (Admin View)</h2>
            <button onClick={loadTree} className="text-xs text-indigo-500 hover:underline">↻ Refresh</button>
          </div>

          {tree.length === 0 ? (
            <div className="p-8 text-center bg-white rounded-xl border border-dashed border-gray-300 text-gray-400">
              No menus yet. Create one from the form →
            </div>
          ) : (
            <div className="bg-white rounded-xl border border-gray-100 p-4 shadow-sm">
              {renderTree(tree)}
            </div>
          )}
        </div>

        {/* Sidebar Form */}
        <div className="w-80 shrink-0">
          <MenuForm
            onSuccess={() => { loadTree(); setEditMenu(null); }}
            editMenu={editMenu}
            onCancelEdit={() => setEditMenu(null)}
          />
        </div>
      </div>
    </div>
  );
}
