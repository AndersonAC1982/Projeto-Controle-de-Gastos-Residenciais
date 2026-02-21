export function formatCurrency(value: number): string {
  if (value === undefined || value === null || isNaN(value)) {
    return 'R$ 0,00';
  }
  return value.toLocaleString('pt-BR', {
    style: 'currency',
    currency: 'BRL',
  });
}

export function maskCurrency(value: string): string {
  const cleaned = value.replace(/\D/g, '');
  if (!cleaned) return '';
  const number = parseFloat(cleaned) / 100;
  return formatCurrency(number);
}

export function unmaskCurrency(value: string): number {
  const cleaned = value.replace(/[R$\s.]/g, '').replace(',', '.');
  return parseFloat(cleaned) || 0;
}
