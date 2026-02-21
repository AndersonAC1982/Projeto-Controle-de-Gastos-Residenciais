export function formatCurrency(value: number): string {
  if (!Number.isFinite(value)) {
    return 'R$ 0,00'
  }

  return value.toLocaleString('pt-BR', {
    style: 'currency',
    currency: 'BRL',
  })
}

export function maskCurrency(input: string): string {
  const onlyDigits = input.replace(/\D/g, '')

  if (!onlyDigits) {
    return ''
  }

  const number = Number(onlyDigits) / 100
  return formatCurrency(number)
}

export function unmaskCurrency(input: string): number {
  const normalized = input.replace(/[R$\s.]/g, '').replace(',', '.')
  const parsed = Number.parseFloat(normalized)

  return Number.isFinite(parsed) ? parsed : 0
}