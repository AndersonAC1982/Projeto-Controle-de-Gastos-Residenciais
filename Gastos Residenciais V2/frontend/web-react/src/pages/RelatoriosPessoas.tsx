import { useEffect, useMemo, useState } from 'react'
import { LoadingSpinner } from '../components/LoadingSpinner'
import { api, getApiErrorMessage } from '../services/api'
import type { RelatorioPessoa } from '../types'
import { formatCurrency } from '../utils/masks'

export function RelatoriosPessoasPage() {
  const [linhas, setLinhas] = useState<RelatorioPessoa[]>([])
  const [loading, setLoading] = useState(true)
  const [erro, setErro] = useState('')

  useEffect(() => {
    void carregar()
  }, [])

  const totalGeral = useMemo(() => {
    return linhas.reduce((acumulador, linha) => acumulador + linha.saldo, 0)
  }, [linhas])

  async function carregar() {
    try {
      setLoading(true)
      const response = await api.get<RelatorioPessoa[]>('/relatorios/pessoas')
      setLinhas(response.data)
    } catch (error) {
      setErro(getApiErrorMessage(error, 'Erro ao carregar relatorio de pessoas.'))
    } finally {
      setLoading(false)
    }
  }

  return (
    <div className="page">
      <h2>Relatorio por Pessoa</h2>

      <div className="table-card">
        {erro && <div className="erro">{erro}</div>}

        {loading ? (
          <LoadingSpinner message="Carregando relatorio..." />
        ) : (
          <table>
            <thead>
              <tr>
                <th>Pessoa</th>
                <th style={{ textAlign: 'right' }}>Receitas</th>
                <th style={{ textAlign: 'right' }}>Despesas</th>
                <th style={{ textAlign: 'right' }}>Saldo</th>
              </tr>
            </thead>
            <tbody>
              {linhas.map((linha) => (
                <tr key={linha.pessoaId}>
                  <td>{linha.pessoaNome}</td>
                  <td style={{ textAlign: 'right' }}>{formatCurrency(linha.totalReceitas)}</td>
                  <td style={{ textAlign: 'right' }}>{formatCurrency(linha.totalDespesas)}</td>
                  <td className={linha.saldo >= 0 ? 'receita' : 'despesa'} style={{ textAlign: 'right' }}>
                    {formatCurrency(linha.saldo)}
                  </td>
                </tr>
              ))}
            </tbody>
            <tfoot>
              <tr>
                <td colSpan={3} style={{ fontWeight: 700 }}>
                  Total geral
                </td>
                <td className={totalGeral >= 0 ? 'receita' : 'despesa'} style={{ textAlign: 'right', fontWeight: 700 }}>
                  {formatCurrency(totalGeral)}
                </td>
              </tr>
            </tfoot>
          </table>
        )}
      </div>
    </div>
  )
}