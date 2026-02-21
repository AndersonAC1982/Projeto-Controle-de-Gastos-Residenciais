import { formatCurrency, maskCurrency, unmaskCurrency } from './masks';

describe('masks utils', () => {
  it('deve formatar moeda em pt-BR', () => {
    const result = formatCurrency(1234.56);
    expect(result.startsWith('R$')).toBeTrue();
    expect(result).toContain('1.234,56');
  });

  it('deve aplicar mascara durante digitacao', () => {
    expect(maskCurrency('123456')).toContain('1.234,56');
    expect(maskCurrency('abc')).toBe('');
  });

  it('deve remover mascara para valor numerico', () => {
    expect(unmaskCurrency('R$ 1.234,56')).toBeCloseTo(1234.56, 2);
    expect(unmaskCurrency('')).toBe(0);
  });
});
