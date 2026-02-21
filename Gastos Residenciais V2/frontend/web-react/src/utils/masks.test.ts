import { describe, expect, it } from 'vitest'
import { formatCurrency, maskCurrency, unmaskCurrency } from './masks'

describe('masks utils', () => {
  it('formatCurrency formata em BRL pt-BR', () => {
    const result = formatCurrency(1234.56)
    expect(result.startsWith('R$')).toBe(true)
    expect(result).toContain('1.234,56')
  })

  it('maskCurrency aplica mascara durante digitacao', () => {
    const result = maskCurrency('123456')
    expect(result.startsWith('R$')).toBe(true)
    expect(result).toContain('1.234,56')
  })

  it('unmaskCurrency converte texto mascarado para numero', () => {
    expect(unmaskCurrency('R$ 1.234,56')).toBeCloseTo(1234.56, 2)
    expect(unmaskCurrency('')).toBe(0)
  })
})
