export function formatDate(value: unknown): string {
  if (typeof value !== 'string') {
    return '—';
  }

  const match = /^(\d{4})-(\d{2})-(\d{2})$/.exec(value.trim());

  if (!match) {
    return '—';
  }

  const [, year, month, day] = match;
  const yearNumber = Number(year);
  const monthNumber = Number(month);
  const dayNumber = Number(day);
  const parsedDate = new Date(0);
  parsedDate.setUTCFullYear(yearNumber, monthNumber - 1, dayNumber);

  if (
    yearNumber < 1 ||
    parsedDate.getUTCFullYear() !== yearNumber ||
    parsedDate.getUTCMonth() !== monthNumber - 1 ||
    parsedDate.getUTCDate() !== dayNumber
  ) {
    return '—';
  }

  return `${day}/${month}/${year}`;
}

export function formatDateTime(value: unknown): string {
  if (typeof value !== 'string' || value.trim() === '') {
    return '—';
  }

  const date = new Date(value);

  if (Number.isNaN(date.getTime())) {
    return '—';
  }

  return new Intl.DateTimeFormat('es', {
    day: '2-digit',
    month: '2-digit',
    year: 'numeric',
    hour: '2-digit',
    minute: '2-digit',
  }).format(date);
}
