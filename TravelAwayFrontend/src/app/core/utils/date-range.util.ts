/**
 * Shared local-date helpers for smart coupled travel date pickers.
 * Prevents selecting past dates and automatically adjusts end/check-out dates when start dates move.
 */
export function formatLocalIsoDate(date: Date): string {
  const year = date.getFullYear();
  const month = String(date.getMonth() + 1).padStart(2, '0');
  const day = String(date.getDate()).padStart(2, '0');
  return `${year}-${month}-${day}`;
}

export function getTodayIsoDate(): string {
  return formatLocalIsoDate(new Date());
}

export function addDaysIsoDate(baseIso: string, days: number): string {
  const parsed = baseIso ? new Date(`${baseIso}T00:00:00`) : new Date();
  if (isNaN(parsed.getTime())) {
    const fallback = new Date();
    fallback.setDate(fallback.getDate() + days);
    return formatLocalIsoDate(fallback);
  }
  parsed.setDate(parsed.getDate() + days);
  return formatLocalIsoDate(parsed);
}

export function getMinEndIsoDate(startIso: string): string {
  const today = getTodayIsoDate();
  const effectiveStart = startIso && startIso >= today ? startIso : today;
  return addDaysIsoDate(effectiveStart, 1);
}

export function normalizeCoupledDates(
  startIso: string,
  endIso: string,
  defaultGapDays: number = 3
): { startDate: string; endDate: string; adjusted: boolean } {
  const today = getTodayIsoDate();
  let nextStart = startIso;
  let nextEnd = endIso;
  let adjusted = false;

  if (nextStart && nextStart < today) {
    nextStart = today;
    adjusted = true;
  }

  if (nextStart && (!nextEnd || nextEnd <= nextStart)) {
    nextEnd = addDaysIsoDate(nextStart, Math.max(1, defaultGapDays));
    adjusted = true;
  }

  return { startDate: nextStart, endDate: nextEnd, adjusted };
}
