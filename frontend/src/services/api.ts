import axios from 'axios';

const BASE_URL = 'http://localhost:5083';

const api = axios.create({ baseURL: BASE_URL });

// Attach JWT token to every request
api.interceptors.request.use((config) => {
  if (typeof window !== 'undefined') {
    const token = localStorage.getItem('token');
    if (token) config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});

// ── Auth ──────────────────────────────────────
export const login = (data: { username: string; password: string }) =>
  api.post('/api/auth/login', data).then(res => res.data);

export const register = (data: { username: string; password: string; roleId: number }) =>
  api.post('/api/auth/register', data).then(res => res.data);

export const getRoles = () => api.get('/api/auth/roles').then(res => res.data);
export const getUsers = () => api.get('/api/auth/users').then(res => res.data);

// ── Sidebar Menus ─────────────────────────────
export const getTree = () => api.get('/api/sidebar/tree').then(res => res.data);
export const getUserTree = () => api.get('/api/sidebar/user').then(res => res.data);
export const createMenu = (data: any) => api.post('/api/sidebar', data).then(res => res.data);
export const updateMenu = (id: number, data: any) => api.put(`/api/sidebar/${id}`, data).then(res => res.data);
export const deleteMenu = (id: number) => api.delete(`/api/sidebar/${id}`).then(res => res.data);

// ── Assignments ───────────────────────────────
export const assignRole = (menuId: number, roleId: number) =>
  api.post('/api/sidebar/assign-role', { menuId, roleId }).then(res => res.data);

export const assignUser = (menuId: number, userId: number) =>
  api.post('/api/sidebar/assign-user', { menuId, userId }).then(res => res.data);
