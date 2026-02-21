import { describe, expect, it } from 'vitest'
import { getApiErrorMessage } from './api'

describe('getApiErrorMessage', () => {
  it('retorna mensagem string da API', () => {
    const error = {
      isAxiosError: true,
      response: {
        data: 'Erro customizado',
      },
    }

    expect(getApiErrorMessage(error, 'Fallback')).toBe('Erro customizado')
  })

  it('retorna campo message da API', () => {
    const error = {
      isAxiosError: true,
      response: {
        data: {
          message: 'Mensagem da API',
        },
      },
    }

    expect(getApiErrorMessage(error, 'Fallback')).toBe('Mensagem da API')
  })

  it('retorna fallback para erro nao mapeado', () => {
    expect(getApiErrorMessage(new Error('x'), 'Fallback')).toBe('Fallback')
  })
})
