# VLC-60 UI spec: Manual payments, Debit orders, Income, category filter, edit item

Parent: VLC-59. Scope: Overview tab + AddEntrySheet. Budgets tab is unchanged (keeps its month selector).

## 1. User and goal

**User:** the account owner, on a phone, at month end.
**Goals:**
1. See what he must pay by hand this month and tick each one off as he pays it.
2. See what leaves automatically (debit orders) and what his wife pays him (income).
3. Filter by category. Fix a wrong amount or category without deleting and re-adding.

**Success:** he opens Overview and in one glance knows "R 2 350 of manual payments still to pay". Ticking an item takes one tap. Editing an amount takes under 3 taps plus typing.

## 2. Flow

```mermaid
flowchart TD
  A[Open Overview] --> B{Any items?}
  B -- no --> E[Empty state: Add your first item]
  B -- yes --> C[Manual tab default, summary shows unpaid total]
  C --> D[Tap checkbox: toggle paid for current month, optimistic]
  C --> F[Tap category chip: filter list]
  F --> G{Matches?}
  G -- no --> H[Filtered-empty: Clear filter]
  G -- yes --> C
  C --> I[Tap row body: Edit sheet]
  I --> J[Save: sheet closes, list and totals update]
  I --> K[Delete: confirm inline, then removed]
  A --> L[Tap +: Add sheet, kind preselected from active tab]
  L --> M[Pick kind, amount, description, category, Save]
```

Month: Overview items are not month-grouped and the Overview header has **no month selector**. "Paid" always refers to the current calendar month and the label says so ("Paid in December"). The month selector stays on Budgets only. (Engineering: Header month prev/next is hidden on home; month still used by Budgets/Invest.)

## 3. Screens

### 3.1 Overview (mobile, 390px, max-width 430)

```
┌──────────────────────────────────────┐
│ Header (title / avatar, no month nav)│
├──────────────────────────────────────┤
│ HeroCard (dark)                      │
│  LEFT EACH MONTH         R 1 250     │
│  ┌────────┐┌────────┐┌────────┐      │
│  │Income  ││Manual  ││Debit   │      │
│  │R 8 000 ││R 3 100 ││R 3 650 │      │
│  └────────┘└────────┘└────────┘      │
├──────────────────────────────────────┤
│ [ Manual 5 ][ Debit orders 8 ][Income 1 ]  ← segmented control
├──────────────────────────────────────┤
│ (•All) (•Groceries) (•Insurance) (•Car) → horizontal scroll chips
├──────────────────────────────────────┤
│ MANUAL PAYMENTS                      │
│ 3 of 5 paid · R 2 350 still to pay   │
│ ▓▓▓▓▓▓░░░░ progress bar              │
│ ┌──────────────────────────────────┐ │
│ │ [☐] ●Rent                R 5 500 │ │
│ │     Housing · Not paid           │ │
│ │──────────────────────────────────│ │
│ │ [✔] ●Gym                   R 450 │ │
│ │     Health · Paid                │ │
│ └──────────────────────────────────┘ │
├──────────────────────────────────────┤
│ Bottom tab bar            (+) FAB    │
└──────────────────────────────────────┘
```

**Hero:** replaces income/expense/net with: headline "Left each month" = Income − Manual − Debit (negative shows in `dangerSoft` with a leading "−"). Three tiles: Income, Manual, Debit orders (all monthly totals, **unfiltered**, ignoring paid state). Tiles are informational, not buttons.

**Segmented control:** reuse the Expense/Income pill from AddEntrySheet (`#ECE8DF` track, `ink` active). Three segments, each with a count: "Manual 5", "Debit orders 8", "Income 1". Default Manual. Selected tab persists in component state for the session. Counts are unfiltered.

**Section header** (inside the tab body, 13px/700/uppercase style used today): "Manual payments" / "Debit orders" / "Income from wife". Under it a summary line:
- Manual: "3 of 5 paid · R 2 350 still to pay" + 6px progress bar (accent fill on `border` track). All paid: "All 5 paid · R 3 100 paid this month" with a check icon.
- Debit orders: "8 debit orders · R 3 650 a month".
- Income: "1 income item · R 8 000 a month".
- When a category filter is active, append a second line "Filtered: Groceries · R 900" (see 3.2). The hero stays unfiltered.

**Row (ItemRow, replaces TransactionRow on Overview):**
- Left: 44×44 touch target containing a 24px checkbox (Manual rows only). Debit/Income rows have the 34px category dot instead.
- Manual rows: checkbox then name and sub-line. No category dot (category shown as text in the sub-line, with a 8px colour dot before it).
- Name 14/600, single line ellipsis. Sub-line 11.5px: "Housing · Not paid" or "Health · Paid". Income sub-line: the "what it is for" text ("For: school fees"). Use `mutedStrong` for sub-line text (see §8).
- Right: amount in FONT_MONO 14/600. Income is `success` with "+" prefix. Expenses `ink`, no sign.
- **Structure (no nested interactives):** the row is a non-interactive container (`<li>`, min height 56px) holding two sibling controls: (1) the checkbox (Manual rows only, 44×44 target), and (2) a separate row-body `<button>` (name, sub-line, amount) that fills the remaining width and opens the Edit sheet. The checkbox is never a descendant of the button, and the container has no click handler or role. Debit/Income rows have only the row-body button. The button's accessible name includes name, amount and, for Manual rows, status, e.g. "Edit Rent, R 8,500, Not paid".
- Rows keep a stable order (alphabetical by description). Ticking does not move the row.

**Paid vs unpaid (never colour alone):**
| | Unpaid | Paid |
|---|---|---|
| Checkbox | empty 24px square, 2px `borderStrong` border, radius 7 | filled `accentColor`, white check icon |
| Row text | `ink` | name and amount `muted-strong`, row background `cardBg` |
| Sub-line | "· Not paid" in `ink-soft`, 600 | "· Paid" in `success`, 600 |
| a11y | `role=checkbox aria-checked=false` label "Mark Rent as paid for December" | `aria-checked=true`, label "Rent paid for December. Tap to mark as unpaid" |

No strikethrough (hurts readability of amounts).

### 3.2 Category filter

Single-select chip row, shown on **Manual** and **Debit orders** tabs only (Income has no category; the row is hidden there). Placed between the segmented control and the list.

- Chips reuse the CategoryChipPicker chip style (20px radius, dot + name, active = `ink` fill). First chip "All" (default, active).
- Only categories that have at least one item in the current tab are shown (avoids dead chips). Horizontally scrollable, no wrap, 8px gap, chip height 44px touch area (visual 34px, padded hit area).
- **One filter value is shared across Manual and Debit** so "Groceries" stays when switching. If the shared category has no items in the other tab, show the filtered-empty state there.
- Active filter summary: "Filtered: Groceries · 2 items · R 900".
- Filter is client-side (data is small). "No category" items: chip "Uncategorised" appears only if such items exist.
- Filter is not persisted across reloads.

### 3.3 Add / Edit sheet (AddEntrySheet reused)

Same bottom sheet shell (radius 22 top, handle, max 88vh scroll). Title row added: "Add item" / "Edit item" (16/700) with a close "×" 44px target at right (the sheet currently has no title; edit mode needs one).

```
 ───── handle ─────
 Edit item                              [×]
 [ Manual ][ Debit order ][ Income ]      ← kind selector (3-segment pill)
 Amount        R [ 5 500.00 ]
 Description   [ Rent                  ]   (Income: "What is it for?")
 Category      (•Housing)(•Health)(+ New)  (hidden for Income)
 [ Save changes ]
 Delete item                                ← text button, danger (edit only)
```

Changes vs today:
- Expense/Income pill becomes a 3-way kind selector. Add flow preselects the kind of the active tab. Default Manual.
- **Date field removed. "Repeat monthly" toggle removed** (everything is monthly).
- Income: Description label becomes "What is it for?", placeholder "e.g. School fees, groceries contribution". Required. Category picker hidden.
- Manual/Debit: label "Description", placeholder "e.g. Rent, Gym membership". Optional as today (falls back to "Manual payment" / "Debit order"). Category: pre-select first non-invest category, or the active filter's category if a filter is on.
- Primary button text: Add: "Add manual payment" / "Add debit order" / "Add income". Edit: "Save changes".
- Edit mode prefilled with existing values. Close with overlay tap or ×. If form is dirty and closed via overlay, just close (no confirm; low cost).
- Changing kind away from Manual discards the paid flag; changing to Manual starts as unpaid. Show hint under selector only when the kind was changed in edit mode: "Changing the type resets the paid tick."
- Delete: tap "Delete item" → button turns into inline confirm row: "Delete Rent? This can't be undone." [Cancel] [Delete] (Delete uses `dangerBg`/`danger` as today). Replaces the expand-row Delete/Stop-repeating actions. "Stop repeating" no longer exists.
- Save button shows "Saving…" and is disabled while the request runs.

## 4. All states

| State | Where | Behaviour / copy |
|---|---|---|
| Loading | Overview | Existing full-shell loader. Optionally 3 skeleton rows (`hoverBg` bars) inside section card. |
| Empty, no items at all | Overview | Hero tiles show R 0. Dashed card: **"Nothing set up yet."** / "Add your manual payments, debit orders and income once. They count every month." Primary button "Add first item" (opens Add sheet). |
| Empty tab | Manual | "No manual payments yet." / "Add the bills you pay by hand each month." + button "Add manual payment" |
| Empty tab | Debit | "No debit orders yet." / "Add payments that leave your account automatically." + "Add debit order" |
| Empty tab | Income | "No income added yet." / "Add what your wife pays you each month." + "Add income" |
| Filtered-empty | Manual / Debit | Dashed card: **"No manual payments in Groceries."** / "Try another category or clear the filter." + secondary button "Clear filter" (resets to All). Summary line hidden; filter chips stay. |
| All paid | Manual | Summary "All 5 paid · R 3 100 paid this month", progress bar full, success colour text (with check icon). |
| None paid | Manual | "0 of 5 paid · R 3 100 still to pay". |
| New month | Manual | All ticks reset automatically (server computes paid per month). Nothing for the user to do. |
| Paid toggle error | Row | Optimistic update; on failure revert and show toast (bottom, above tab bar, 4s): "Couldn't save that tick. Check your connection and try again." Row checkbox `aria-live` announces revert. |
| Save error | Sheet | Inline above button, danger 12.5/600: "Couldn't save your changes. Check your connection and try again." Sheet stays open with data intact. |
| Delete error | Sheet | Same inline style: "Couldn't delete this item. Try again." |
| Validation | Sheet | Amount: "Enter an amount greater than zero." Income description: "Say what this income is for." |
| Page load error | Overview | Existing ErrorShell retry. |
| No permission / session expired | App | Existing behaviour (redirect to login). Single-user app, no role-based states. |
| Offline | – | Same as error states. No offline queue in this release. |
| Long names | Row | Name ellipsis, amount never truncates (flex none). Income "for" text ellipsis on one line; full text visible in edit sheet. |
| 1 000 items | List | Render plain list; no pagination in v1. Engineer may add windowing if scroll jank (>300 rows). Section summary always visible only at top of the list. |
| Large amounts | Row | `R 1 234 567.89` mono; amount column may take up to 45% width, name shrinks first. |
| Negative left | Hero | "−R 450" in `dangerSoft`. Label "Short each month". |

## 5. Copy summary

- Tabs: "Manual", "Debit orders", "Income".
- Section titles: "Manual payments", "Debit orders", "Income from wife".
- Hero label: "Left each month" (negative: "Short each month"). Tiles: "Income", "Manual", "Debit orders".
- Row sub-lines: "{Category} · Not paid", "{Category} · Paid", "Uncategorised · Not paid", income: "For: {text}".
- Filter: "All", "Filtered: {category} · {n} items · {amount}", "Clear filter".
- Sheet: "Add item", "Edit item", "Manual", "Debit order", "Income", "Amount", "Description", "What is it for?", "Category", "Save changes", "Delete item", "Delete {name}? This can't be undone.", "Cancel", "Delete".
- Paid helper under section title (first time only, optional): "Tick each payment once you've paid it. Ticks reset every month."

## 6. Components

| Component | Change |
|---|---|
| `OverviewTab` | Rewritten: hero + segmented control + filter + section list. Drops DonutChart "Where it went" card and date-grouped Transactions (donut can return later as follow-up; flagged to CTO). |
| `HeroCard` | New props `income`, `manual`, `debit`, `left`; labels changed (see 3.1). |
| `TransactionList` / `TransactionRow` | Not used on Overview. Replace with new `ItemList` / `ItemRow`. Keep the old ones only if Budgets/Invest still use them; otherwise delete. |
| `AddEntrySheet` | Kind selector, remove date and repeat toggle, income description label, title row, edit mode (`initial` prop), delete with inline confirm, saving state. |
| `CategoryChipPicker` | Reused as is in sheet. Chip style extracted for the filter bar. |
| `Toggle` | Not used here (repeat toggle removed). |
| **New** `SegmentedControl` | Extract the 2-way pill from AddEntrySheet into a shared generic N-way component; used by sheet kind selector and Overview tabs. Justification: same pattern used twice. |
| **New** `CategoryFilterBar` | Horizontal chip scroller (All + categories). |
| **New** `PaidCheckbox` | 44px target, 24px visual box, accessible checkbox. |
| **New** `ItemRow`, `ItemList`, `SectionSummary` (text + progress bar), `EmptyState` (dashed card + optional button, extract from TransactionList's inline empty). |
| `BudgetsTab`, `BottomTabBar`, `FloatingActionButton` | Unchanged. FAB opens Add sheet with kind of the active tab. |
| `Header` | Hide month navigation on Overview. |
| `types.ts` | `TransactionType` no longer drives Overview; add `RecurringItemDto { id, kind: 'ManualPayment'|'DebitOrder'|'Income', amount, description, categoryId, categoryName, categoryColor, paidThisMonth: boolean|null }`. |

No new tokens. Progress bar and checkbox use existing `accentColor`, `border`, `borderStrong`.

## 7. Responsive behaviour

- **Mobile first (≤430):** layout above. Sheet is bottom-docked. Single column.
- **≥ 431px:** app stays at MAX_WIDTH 430 centred as today; no layout change. (If the app later goes wide, tabs become three side-by-side sections; out of scope.)
- Filter bar scrolls horizontally with edge fade; chips don't wrap.
- **React Native differences (if/when ported):** segmented control → native segmented/`Pressable` group; sheet → modal bottom sheet; checkbox → `Pressable` with `accessibilityRole="checkbox"` and `accessibilityState={{checked}}`; horizontal chips → `ScrollView horizontal`; toast → native snackbar; haptic light impact on tick.

## 8. Accessibility (WCAG 2.2 AA)

- **Contrast gap:** token `muted` (#8B867A) on white is ~3.5:1 and fails AA for 11.5px text. All new small text (sub-lines, summary, hints) uses `mutedStrong` (#6E6A60, ~5.4:1 on white). `success` #1B7A53 on white ~5.4:1 passes. Existing `muted` uses elsewhere are out of scope but recommended for a follow-up.
- Paid/unpaid is conveyed by icon + the text "Paid"/"Not paid", not colour.
- Touch targets ≥ 44×44: checkbox, rows (56px tall), filter chips (hit area 44px), segmented segments (min 44px), sheet close, delete, FAB.
- Focus order: header → hero (not focusable) → segmented control → filter chips → rows (checkbox, then row-body edit button, per row; two separate tab stops on Manual rows) → FAB → tab bar. Sheet: focus moves to sheet title on open, trapped, returns to the triggering row-body button on close. Esc closes.
- Segmented control: `role=tablist/tab` for Overview (list panel is `tabpanel`); `role=radiogroup` for sheet kind selector.
- Filter chips: `role=radiogroup`, `aria-checked`. Filter result count announced via `aria-live=polite` ("2 manual payments in Groceries").
- Every input has a visible `<label>`; amount input has currency in label ("Amount in rand"). Errors linked with `aria-describedby`.
- Focus ring: 2px `ink` outline with 2px offset on all interactive elements (global `input:focus` currently only sets border colour; add `:focus-visible` for buttons). Target size and focus-not-obscured (2.2): FAB and tab bar must not cover the focused row, so the list keeps its 130px bottom padding.
- Respect `prefers-reduced-motion` for sheet and progress bar transitions.

## 9. Acceptance criteria for engineering

- [ ] Overview shows no month selector and no date/month grouping of items.
- [ ] Segmented control with Manual / Debit orders / Income and unfiltered counts; Manual is default.
- [ ] Hero shows Left each month (Income − Manual − Debit), plus Income, Manual, Debit orders tiles; negative result shows "Short each month" in danger colour.
- [ ] Each tab shows a summary line with total; Manual shows "x of y paid · R z still to pay" and a progress bar.
- [ ] Row container is non-interactive; the Manual checkbox and the row-body edit button are siblings (no interactive element nested in another), each its own tab stop, both ≥ 44px.
- [ ] Manual rows have a 44px checkbox; tapping toggles the paid flag for the current month optimistically, reverts with the specified toast on failure; row order does not change on toggle.
- [ ] Paid state is shown via filled checkbox + "Paid" text; unpaid via empty box + "Not paid" text.
- [ ] Paid flags are per calendar month; a new month shows all unpaid.
- [ ] Category filter chips on Manual and Debit tabs only; single-select; "All" default; only categories present in the tab appear; filter shared between the two tabs; summary line shows filtered total; hero unaffected.
- [ ] Filtered-empty and all empty-state copy matches §4 exactly, incl. "Clear filter" button.
- [ ] Tapping a row body opens AddEntrySheet in edit mode, prefilled (kind, amount, description, category); Save updates the list and totals; error copy per §4.
- [ ] Delete lives in the edit sheet with inline confirm; no Stop repeating action remains.
- [ ] Add sheet: kind selector (3 options) preselected from the active tab (or Manual from FAB on other tabs); no Date field; no Repeat monthly toggle; Income shows "What is it for?" (required) and no category picker.
- [ ] Budgets tab behaves as before (month selector kept) and compares against the current month's expense items.
- [ ] Sub-lines and hints use `mutedStrong`; all interactive targets ≥ 44px; checkbox/radio/tab ARIA roles per §8; focus-visible ring on buttons.
- [ ] Verified with: 0 items, 1 item, 1 000 items, 60-character description, R 9 999 999.99 amount, active filter with no matches.

## 10. Open questions for CTO / owner (non-blocking, defaults assumed)

1. Debit orders: is a "debit day of month" needed? Default: no.
2. Donut "Where it went" is removed from Overview. Default: drop; may re-add as a by-category breakdown of Manual + Debit later.
3. Multiple income sources / non-wife income: label is hard-coded "Income from wife". Default: yes, per brief; make the string a single constant so it can change.
