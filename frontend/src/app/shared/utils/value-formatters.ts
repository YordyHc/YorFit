export function formatBoolean(
  value: unknown,
  trueLabel = 'Sí',
  falseLabel = 'No',
): string {
  if (typeof value !== 'boolean') {
    return '—';
  }

  return value ? trueLabel : falseLabel;
}
