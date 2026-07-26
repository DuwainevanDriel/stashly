import { useEffect, useState } from 'react';
import { QueryClient, QueryClientProvider, useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { COLORS, FONT_SANS, MAX_WIDTH } from '../lib/tokens';
import { SettingsContext, type Settings } from '../lib/settings-context';
import * as api from '../lib/api';
import { isAuthenticated, clearToken } from '../lib/auth';
import { nowKey, shiftMonth, todayISO } from '../lib/dates';
import Header from './Header';
import BottomTabBar, { type Tab } from './BottomTabBar';
import FloatingActionButton from './FloatingActionButton';
import AddEntrySheet from './AddEntrySheet/AddEntrySheet';
import OverviewTab from './tabs/OverviewTab';
import BudgetsTab from './tabs/BudgetsTab';
import InvestTab from './tabs/InvestTab';
import type { CategoryDto } from '../lib/types';

const queryClient = new QueryClient();

export default function AppShell() {
  const [ready, setReady] = useState(false);

  useEffect(() => {
    if (!isAuthenticated()) {
      window.location.href = '/login';
      return;
    }
    setReady(true);
  }, []);

  if (!ready) return null;

  return (
    <QueryClientProvider client={queryClient}>
      <AppContent />
    </QueryClientProvider>
  );
}

function AppContent() {
  const queryClient = useQueryClient();
  const [tab, setTab] = useState<Tab>('home');
  const [month, setMonth] = useState(nowKey());
  const [addOpen, setAddOpen] = useState(false);

  const meQuery = useQuery({ queryKey: ['me'], queryFn: api.getMe });
  const categoriesQuery = useQuery({ queryKey: ['categories'], queryFn: api.getCategories });
  const monthQuery = useQuery({ queryKey: ['month', month], queryFn: () => api.getMonth(month) });

  const invalidateMonth = () => queryClient.invalidateQueries({ queryKey: ['month'] });
  const invalidateAll = () => {
    invalidateMonth();
    queryClient.invalidateQueries({ queryKey: ['categories'] });
  };

  const createTransactionMutation = useMutation({
    mutationFn: api.createTransaction,
    onSuccess: () => { invalidateMonth(); setAddOpen(false); },
  });
  const deleteTransactionMutation = useMutation({
    mutationFn: api.deleteTransaction,
    onSuccess: invalidateMonth,
  });
  const deleteRecurringRuleMutation = useMutation({
    mutationFn: api.deleteRecurringRule,
    onSuccess: invalidateMonth,
  });
  const createCategoryMutation = useMutation({
    mutationFn: api.createCategory,
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['categories'] }),
  });
  const updateCategoryMutation = useMutation({
    mutationFn: (vars: { id: string; input: Parameters<typeof api.updateCategory>[1] }) => api.updateCategory(vars.id, vars.input),
    onSuccess: invalidateAll,
  });
  const deleteCategoryMutation = useMutation({
    mutationFn: api.deleteCategory,
    onSuccess: invalidateAll,
  });

  if (meQuery.isLoading || categoriesQuery.isLoading || monthQuery.isLoading) {
    return <LoadingShell />;
  }

  if (meQuery.isError || categoriesQuery.isError || monthQuery.isError) {
    return <ErrorShell onRetry={() => { meQuery.refetch(); categoriesQuery.refetch(); monthQuery.refetch(); }} />;
  }

  const me = meQuery.data!;
  const categories = categoriesQuery.data!;
  const summary = monthQuery.data!;

  const settings: Settings = { currency: me.currency, accentColor: me.accentColor };

  const defaultDate = month === nowKey() ? todayISO() : `${month}-01`;

  return (
    <SettingsContext.Provider value={settings}>
      <div style={{ minHeight: '100vh', background: COLORS.pageBg, display: 'flex', justifyContent: 'center', fontFamily: FONT_SANS, color: COLORS.ink }}>
        <div style={{ width: '100%', maxWidth: MAX_WIDTH, background: COLORS.cardBg, minHeight: '100vh', position: 'relative', display: 'flex', flexDirection: 'column' }}>
          <Header
            month={month}
            canPrev={summary.canPrev}
            canNext={summary.canNext}
            onPrev={() => summary.canPrev && setMonth(shiftMonth(month, -1))}
            onNext={() => summary.canNext && setMonth(shiftMonth(month, 1))}
          />

          {tab === 'home' && (
            <OverviewTab
              summary={summary}
              onDeleteTransaction={(id) => deleteTransactionMutation.mutate(id)}
              onStopRepeating={(id) => deleteRecurringRuleMutation.mutate(id)}
            />
          )}
          {tab === 'budget' && (
            <BudgetsTab
              categories={categories}
              budgetProgress={summary.budgets}
              onSaveCategory={(id, input) => updateCategoryMutation.mutate({ id, input })}
              onDeleteCategory={(id) => deleteCategoryMutation.mutate(id)}
            />
          )}
          {tab === 'invest' && <InvestTab summary={summary} />}

          <BottomTabBar tab={tab} onChange={setTab} />
          <FloatingActionButton onClick={() => setAddOpen(true)} />

          <AddEntrySheet
            open={addOpen}
            onClose={() => setAddOpen(false)}
            categories={categories}
            defaultDate={defaultDate}
            onSubmit={(input) => createTransactionMutation.mutate(input)}
            onAddCategory={(input) => createCategoryMutation.mutateAsync(input as Omit<CategoryDto, 'id' | 'budgetAmount'>)}
          />
        </div>
      </div>
    </SettingsContext.Provider>
  );
}

function LoadingShell() {
  return (
    <div style={{ minHeight: '100vh', background: COLORS.pageBg, display: 'flex', justifyContent: 'center', alignItems: 'center', fontFamily: FONT_SANS, color: COLORS.muted }}>
      Loading…
    </div>
  );
}

function ErrorShell({ onRetry }: { onRetry: () => void }) {
  return (
    <div style={{ minHeight: '100vh', background: COLORS.pageBg, display: 'flex', flexDirection: 'column', gap: 12, justifyContent: 'center', alignItems: 'center', fontFamily: FONT_SANS, color: COLORS.ink }}>
      <div>Something went wrong loading your data.</div>
      <button
        onClick={onRetry}
        style={{ border: 'none', background: COLORS.ink, color: COLORS.cardBg, borderRadius: 10, padding: '10px 16px', fontSize: 13, fontWeight: 600, cursor: 'pointer' }}
      >
        Retry
      </button>
      <button
        onClick={() => { clearToken(); window.location.href = '/login'; }}
        style={{ border: 'none', background: 'transparent', color: COLORS.muted, fontSize: 12, cursor: 'pointer' }}
      >
        Log out
      </button>
    </div>
  );
}
