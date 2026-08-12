"use client";
import { useEffect, useState } from "react";
import { useForm } from "react-hook-form";
import { createMenu, updateMenu, getTree } from "@/services/api";

type FormData = {
  label: string;
  path?: string;
  icon?: string;
  parentId?: number | string;
  orderNo: number;
  isActive?: boolean;
};

type MenuNode = {
  id: number;
  label: string;
  parentId?: number | null;
  children?: MenuNode[];
};

type Props = {
  onSuccess: () => void;
  editMenu?: {
    id: number;
    label: string;
    path?: string;
    icon?: string;
    parentId?: number | null;
    orderNo: number;
    isActive: boolean;
  } | null;
  onCancelEdit?: () => void;
};

// Flatten tree to list for parent dropdown
function flattenTree(nodes: MenuNode[], depth = 0): { id: number; label: string; depth: number }[] {
  const result: { id: number; label: string; depth: number }[] = [];
  for (const node of nodes) {
    result.push({ id: node.id, label: node.label, depth });
    if (node.children?.length) result.push(...flattenTree(node.children, depth + 1));
  }
  return result;
}

export default function MenuForm({ onSuccess, editMenu, onCancelEdit }: Props) {
  const isEdit = !!editMenu;
  const [allMenus, setAllMenus] = useState<{ id: number; label: string; depth: number }[]>([]);

  const { register, handleSubmit, formState: { errors }, reset, setValue } = useForm<FormData>({
    defaultValues: { orderNo: 0, isActive: true }
  });

  useEffect(() => {
    getTree().then((tree: MenuNode[]) => setAllMenus(flattenTree(tree))).catch(() => {});
  }, []);

  // Populate form when editing
  useEffect(() => {
    if (editMenu) {
      setValue("label", editMenu.label);
      setValue("path", editMenu.path || "");
      setValue("icon", editMenu.icon || "");
      setValue("parentId", editMenu.parentId ?? "");
      setValue("orderNo", editMenu.orderNo);
      setValue("isActive", editMenu.isActive);
    } else {
      reset({ orderNo: 0, isActive: true });
    }
  }, [editMenu, setValue, reset]);

  const onSubmit = async (data: FormData) => {
    try {
      const payload = {
        ...data,
        parentId: data.parentId ? Number(data.parentId) : null,
        orderNo: Number(data.orderNo) || 0,
      };
      if (isEdit && editMenu) {
        await updateMenu(editMenu.id, { ...payload, isActive: data.isActive ?? true });
        alert("Menu updated successfully!");
      } else {
        await createMenu(payload);
        alert("Menu created successfully!");
      }
      reset({ orderNo: 0, isActive: true });
      onSuccess();
    } catch (err: any) {
      alert("Error: " + (err?.response?.data?.message || err?.response?.data?.errors?.join(", ") || err.message));
    }
  };

  return (
    <form onSubmit={handleSubmit(onSubmit)} className="bg-white p-6 rounded-xl shadow border border-gray-100">
      <div className="flex items-center justify-between mb-5">
        <h2 className="text-lg font-bold text-gray-800">
          {isEdit ? "✏️ Edit Menu" : "➕ Add New Menu"}
        </h2>
        {isEdit && onCancelEdit && (
          <button type="button" onClick={onCancelEdit} className="text-xs text-gray-400 hover:text-gray-600 underline">
            Cancel
          </button>
        )}
      </div>

      {/* Label */}
      <div className="mb-4">
        <label className="block text-sm font-medium text-gray-700 mb-1">Label *</label>
        <input
          {...register("label", { required: "Label is required" })}
          className="w-full border border-gray-300 rounded-lg px-3 py-2 text-sm text-gray-800 focus:ring-2 focus:ring-indigo-400 outline-none"
          placeholder="e.g. Dashboard"
        />
        {errors.label && <p className="text-red-500 text-xs mt-1">{errors.label.message}</p>}
      </div>

      {/* Path */}
      <div className="mb-4">
        <label className="block text-sm font-medium text-gray-700 mb-1">Path</label>
        <input
          {...register("path")}
          className="w-full border border-gray-300 rounded-lg px-3 py-2 text-sm text-gray-800 focus:ring-2 focus:ring-indigo-400 outline-none"
          placeholder="e.g. /dashboard"
        />
      </div>

      {/* Icon */}
      <div className="mb-4">
        <label className="block text-sm font-medium text-gray-700 mb-1">Icon (CSS class / emoji)</label>
        <input
          {...register("icon")}
          className="w-full border border-gray-300 rounded-lg px-3 py-2 text-sm text-gray-800 focus:ring-2 focus:ring-indigo-400 outline-none"
          placeholder="e.g. 🏠 or home-icon"
        />
      </div>

      {/* Parent Menu */}
      <div className="mb-4">
        <label className="block text-sm font-medium text-gray-700 mb-1">Parent Menu</label>
        <select
          {...register("parentId")}
          className="w-full border border-gray-300 rounded-lg px-3 py-2 text-sm text-gray-800 focus:ring-2 focus:ring-indigo-400 outline-none bg-white"
        >
          <option value="">— Root (No Parent) —</option>
          {allMenus
            .filter(m => !editMenu || m.id !== editMenu.id)
            .map(m => (
              <option key={m.id} value={m.id}>
                {"  ".repeat(m.depth)}{m.depth > 0 ? "└ " : ""}{m.label}
              </option>
            ))}
        </select>
      </div>

      {/* Order No */}
      <div className="mb-4">
        <label className="block text-sm font-medium text-gray-700 mb-1">Order No</label>
        <input
          type="number"
          {...register("orderNo")}
          className="w-full border border-gray-300 rounded-lg px-3 py-2 text-sm text-gray-800 focus:ring-2 focus:ring-indigo-400 outline-none"
        />
      </div>

      {/* IsActive — only when editing */}
      {isEdit && (
        <div className="mb-5 flex items-center gap-2">
          <input type="checkbox" id="isActive" {...register("isActive")} className="rounded" />
          <label htmlFor="isActive" className="text-sm font-medium text-gray-700">Active</label>
        </div>
      )}

      <button
        type="submit"
        className={`w-full font-semibold py-2.5 rounded-lg text-sm transition-colors duration-200 text-white ${
          isEdit ? "bg-amber-500 hover:bg-amber-400" : "bg-indigo-600 hover:bg-indigo-500"
        }`}
      >
        {isEdit ? "Update Menu" : "Create Menu"}
      </button>
    </form>
  );
}
