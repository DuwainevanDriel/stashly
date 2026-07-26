import { clearToken, getToken } from './auth';
import type {
  CategoryDto,
  CategoryUsageDto,
  MeDto,
  MonthSummaryDto,
  TransactionType,
} from './types';

const BASE_URL = import.meta.env.PUBLIC_API_BASE_URL as string;

export class ApiError extends Error {
  status: number;
  constructor(status: number, message: string) {
    super(message);
    this.status = status;
  }
}

async function request<T>(path: string, options: RequestInit = {}): Promise<T> {
  const token = getToken();
  const headers: Record<string, string> = {
    'Content-Type': 'application/json',
    ...(options.headers as Record<string, string> | undefined),
  };
  if (token) headers.Authorization = `Bearer ${token}`;

  const res = await fetch(`${BASE_URL}${path}`, { ...options, headers });

  if (res.status === 401) {
    clearToken();
    if (typeof window !== 'undefined') window.location.href = '/login';
    throw new ApiError(401, 'Not authenticated');
  }

  if (!res.ok) {
    let message = res.statusText;
    try {
      const body = await res.json();
      message = body.message || body.title || message;
    } catch {
      // ignore — no JSON body
    }
    throw new ApiError(res.status, message);
  }

  if (res.status === 204) return undefined as T;
  return res.json() as Promise<T>;
}

// ---- Auth ----
export interface AuthResponse {
  accessToken: string;
  expiresAtUtc: string;
}

export function register(email: string, password: string) {
  return request<AuthResponse>('/api/auth/register', {
    method: 'POST',
    body: JSON.stringify({ email, password }),
  });
}

export function login(email: string, password: string) {
  return request<AuthResponse>('/api/auth/login', {
    method: 'POST',
    body: JSON.stringify({ email, password }),
  });
}

// ---- User settings ----
export function getMe() {
  return request<MeDto>('/api/me');
}

export function updateMe(update: { currency?: string; accentColor?: string }) {
  return request<void>('/api/me', { method: 'PUT', body: JSON.stringify(update) });
}

// ---- Categories ----
export function getCategories() {
  return request<CategoryDto[]>('/api/categories');
}

export function createCategory(input: { name: string; color: string; invest: boolean }) {
  return request<CategoryDto>('/api/categories', { method: 'POST', body: JSON.stringify(input) });
}

export function updateCategory(
  id: string,
  input: { name: string; color: string; invest: boolean; budgetAmount: number | null }
) {
  return request<CategoryDto>(`/api/categories/${id}`, { method: 'PUT', body: JSON.stringify(input) });
}

export function getCategoryUsage(id: string) {
  return request<CategoryUsageDto>(`/api/categories/${id}/usage`);
}

export function deleteCategory(id: string) {
  return request<void>(`/api/categories/${id}`, { method: 'DELETE' });
}

// ---- Months ----
export function getMonth(month: string) {
  return request<MonthSummaryDto>(`/api/months/${month}`);
}

// ---- Transactions ----
export function createTransaction(input: {
  type: TransactionType;
  amount: number;
  note: string;
  date: string;
  categoryId: string | null;
  repeatMonthly: boolean;
}) {
  return request<{ id: string }>('/api/transactions', { method: 'POST', body: JSON.stringify(input) });
}

export function deleteTransaction(id: string) {
  return request<void>(`/api/transactions/${id}`, { method: 'DELETE' });
}

// ---- Recurring rules ----
export function deleteRecurringRule(id: string) {
  return request<void>(`/api/recurring-rules/${id}`, { method: 'DELETE' });
}
