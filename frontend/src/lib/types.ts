// Mirrors the DTO shapes returned by Stashly.Api (backend/src/Stashly.Api/Endpoints/*.cs).

export type TransactionType = 'income' | 'expense';
export type CurrencyCode = 'ZAR' | 'USD' | 'EUR' | 'GBP';
export type BudgetStatus = 'noBudget' | 'normal' | 'nearLimit' | 'over';

export interface MeDto {
  email: string;
  currency: CurrencyCode;
  accentColor: string;
  firstMonth: string;
}

export interface CategoryDto {
  id: string;
  name: string;
  color: string;
  invest: boolean;
  budgetAmount: number | null;
}

export interface CategoryUsageDto {
  transactionCount: number;
}

export interface TransactionDto {
  id: string;
  type: TransactionType;
  amount: number;
  note: string;
  date: string;
  categoryId: string | null;
  categoryName: string | null;
  categoryColor: string | null;
  recurringRuleId: string | null;
  isInvestment: boolean;
}

export interface CategorySpendDto {
  categoryId: string | null;
  name: string;
  color: string;
  amount: number;
  percentOfExpense: number;
}

export interface BudgetProgressDto {
  categoryId: string;
  name: string;
  color: string;
  budgetAmount: number | null;
  spent: number;
  status: BudgetStatus;
}

export interface MonthSummaryDto {
  month: string;
  firstMonth: string;
  canPrev: boolean;
  canNext: boolean;
  income: number;
  expense: number;
  net: number;
  investMonth: number;
  investAll: number;
  kept: number;
  categorySpend: CategorySpendDto[];
  transactions: TransactionDto[];
  budgets: BudgetProgressDto[];
}
