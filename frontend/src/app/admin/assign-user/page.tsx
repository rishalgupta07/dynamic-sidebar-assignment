"use client";
import { useEffect, useState } from "react";
import { getTree, getUsers, assignUser } from "@/services/api";
import Link from "next/link";
import { useRouter } from "next/navigation";

type MenuNode = { id: number; label: string; children?: MenuNode[] };
type UserDto = { id: number; username: string; role: string };

function flattenTree(nodes: MenuNode[], depth = 0): { id: number; label: string; depth: number }[] {
  const result: { id: number; label: string; depth: number }[] = [];
  for (const node of nodes) {
    result.push({ id: node.id, label: node.label, depth });
    if (node.children?.length) result.push(...flattenTree(node.children, depth + 1));
  }
  return result;
}

export default function AssignUserPage() {
  const router = useRouter();
  const [menus, setMenus] = useState<{ id: number; label: string; depth: number }[]>([]);
  const [users, setUsers] = useState<UserDto[]>([]);
  const [selectedMenu, setSelectedMenu] = useState("");
  const [selectedUser, setSelectedUser] = useState("");
  const [loading, setLoading] = useState(false);
  const [message, setMessage] = useState<{ type: "success" | "error"; text: string } | null>(null);

  useEffect(() => {
    if (typeof window !== "undefined" && !localStorage.getItem("token")) {
      router.push("/login"); return;
    }
    Promise.all([getTree(), getUsers()])
      .then(([tree, usersData]) => {
        setMenus(flattenTree(tree));
        setUsers(usersData);
      })
      .catch(() => router.push("/login"));
  }, []);

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!selectedMenu || !selectedUser) return;
    setLoading(true);
    setMessage(null);
    try {
      await assignUser(Number(selectedMenu), Number(selectedUser));
      setMessage({ type: "success", text: "Menu assigned to user successfully!" });
      setSelectedMenu("");
      setSelectedUser("");
    } catch (err: any) {
      setMessage({ type: "error", text: err?.response?.data?.message || "Failed to assign user." });
    } finally {
      setLoading(false);
    }
  };

  // Group users by role for better UX
  const roleGroups = users.reduce((acc, user) => {
    if (!acc[user.role]) acc[user.role] = [];
    acc[user.role].push(user);
    return acc;
  }, {} as Record<string, UserDto[]>);

  return (
    <div className="min-h-screen bg-gray-50">
      {/* Top Nav */}
      <header className="bg-white border-b border-gray-200 px-6 py-4 flex items-center gap-4 sticky top-0 z-10">
        <div className="w-8 h-8 rounded-lg bg-indigo-600 flex items-center justify-center">
          <svg className="w-4 h-4 text-white" fill="none" viewBox="0 0 24 24" stroke="currentColor">
            <path strokeLinecap="round" strokeLinejoin="round" strokeWidth={2} d="M4 6h16M4 12h8m-8 6h16" />
          </svg>
        </div>
        <h1 className="text-lg font-bold text-gray-800">Sidebar Management</h1>
        <nav className="flex gap-1 ml-4">
          <Link href="/admin" className="text-sm px-3 py-1.5 rounded-md text-gray-600 hover:bg-gray-100 font-medium transition">Menus</Link>
          <Link href="/admin/assign-role" className="text-sm px-3 py-1.5 rounded-md text-gray-600 hover:bg-gray-100 font-medium transition">Assign Role</Link>
          <Link href="/admin/assign-user" className="text-sm px-3 py-1.5 rounded-md bg-indigo-50 text-indigo-600 font-medium">Assign User</Link>
        </nav>
      </header>

      <div className="max-w-xl mx-auto px-6 py-12">
        <div className="mb-6">
          <h2 className="text-2xl font-bold text-gray-800">Assign Menu to User</h2>
          <p className="text-sm text-gray-500 mt-1">Directly assign a menu item to a specific user, regardless of their role.</p>
        </div>

        <div className="bg-white rounded-2xl border border-gray-100 shadow-sm p-8">
          <form onSubmit={handleSubmit} className="space-y-5">
            {/* Menu Select */}
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1.5">Select Menu *</label>
              <select
                value={selectedMenu}
                onChange={e => setSelectedMenu(e.target.value)}
                required
                className="w-full border border-gray-300 rounded-lg px-3 py-2.5 text-sm text-gray-800 focus:ring-2 focus:ring-indigo-400 outline-none bg-white"
              >
                <option value="">— Choose a menu —</option>
                {menus.map(m => (
                  <option key={m.id} value={m.id}>
                    {"  ".repeat(m.depth)}{m.depth > 0 ? "└ " : ""}{m.label}
                  </option>
                ))}
              </select>
            </div>

            {/* User Select (grouped by role) */}
            <div>
              <label className="block text-sm font-medium text-gray-700 mb-1.5">Select User *</label>
              <select
                value={selectedUser}
                onChange={e => setSelectedUser(e.target.value)}
                required
                className="w-full border border-gray-300 rounded-lg px-3 py-2.5 text-sm text-gray-800 focus:ring-2 focus:ring-indigo-400 outline-none bg-white"
              >
                <option value="">— Choose a user —</option>
                {Object.entries(roleGroups).map(([role, roleUsers]) => (
                  <optgroup key={role} label={`── ${role} ──`}>
                    {roleUsers.map(u => (
                      <option key={u.id} value={u.id}>{u.username}</option>
                    ))}
                  </optgroup>
                ))}
              </select>
            </div>

            {/* Message */}
            {message && (
              <div className={`px-4 py-3 rounded-lg text-sm ${
                message.type === "success"
                  ? "bg-green-50 border border-green-200 text-green-700"
                  : "bg-red-50 border border-red-200 text-red-700"
              }`}>
                {message.text}
              </div>
            )}

            <button
              type="submit"
              disabled={loading || !selectedMenu || !selectedUser}
              className="w-full bg-indigo-600 hover:bg-indigo-500 disabled:bg-indigo-300 text-white font-semibold py-2.5 rounded-lg transition-colors duration-200 text-sm"
            >
              {loading ? "Assigning..." : "Assign to User"}
            </button>
          </form>
        </div>

        {/* Info box */}
        <div className="mt-6 bg-amber-50 border border-amber-100 rounded-xl p-4">
          <p className="text-xs text-amber-700 font-medium mb-1">⚡ Direct user assignment</p>
          <p className="text-xs text-amber-600">
            Direct assignments override role-based access. This lets you give specific users access
            to menus outside their role's default visibility.
          </p>
        </div>
      </div>
    </div>
  );
}
