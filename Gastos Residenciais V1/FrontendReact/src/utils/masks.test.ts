import { describe, expect, it } from 'vitest'
import { formatCurrency, maskCurrency, unmaskCurrency } from './masks'

describe('masks', () => {
  it('formatCurrency deve formatar valor em BRL', () => {
    expect(formatCurrency(1234.56)).toBe('R$ 1.234,56')
  })

  it('maskCurrency deve aplicar mascara durante digitacao', () => {
    expect(maskCurrency('123456')).toBe('R$ 1.234,56')
    expect(maskCurrency('abc')).toBe('')
  })

  it('unmaskCurrency deve converter texto mascarado para numero', () => {
    expect(unmaskCurrency('R$ 1.234,56')).toBeCloseTo(1234.56, 2)
    expect(unmaskCurrency('')).toBe(0)
  })
})
