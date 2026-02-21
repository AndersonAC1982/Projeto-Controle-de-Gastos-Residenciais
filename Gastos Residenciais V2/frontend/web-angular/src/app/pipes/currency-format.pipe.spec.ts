import { CurrencyFormatPipe } from './currency-format.pipe';

describe('CurrencyFormatPipe', () => {
  const pipe = new CurrencyFormatPipe();

  it('deve formatar valor em BRL', () => {
    const result = pipe.transform(9876.54);
    expect(result.startsWith('R$')).toBeTrue();
    expect(result).toContain('9.876,54');
  });

  it('deve tratar valor invalido', () => {
    expect(pipe.transform(Number.NaN)).toBe('R$ 0,00');
  });
});
