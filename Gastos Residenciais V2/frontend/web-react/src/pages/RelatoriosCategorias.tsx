import { useEffect, useMemo, useState } from 'react'
import { LoadingSpinner } from '../components/LoadingSpinner'
import { api, getApiErrorMessage } from '../services/api'
import type { RelatorioCategoria } from '../types'
import { formatCurrency } from '../utils/masks'

export function RelatoriosCategoriasPage() {
  const [linhas, setLinhas] = useState<RelatorioCategoria[]>([])
  const [loading, setLoading] = useState(true)
  const [erro, setErro] = useState('')

  useEffect(() => {
    void carregar()
  }, [])

  const totalGeral = useMemo(() => {
    return linhas.reduce((acumulador, linha) => acumulador + linha.total, 0)
  }, [linhas])

  async function carregar() {
    try {
      setLoading(true)
      const response = await api.get<RelatorioCategoria[]>('/relatorios/categorias')
      setLinhas(response.data)
    } catch (error) {
      setErro(getApiErrorMessage(error, 'Erro ao carregar relatorio de categorias.'))
    } finally {
      setLoading(false)
    }
  }

  return (
    <div className="page">
      <h2>Relatorio por Categoria</h2>

      <div className="table-card">
        {erro && <div className="erro">{erro}</div>}

        {loading ? (
          <LoadingSpinner message="Carregando relatorio..." />
        ) : (
          <table>
            <thead>
              <tr>
                <th>Categoria</th>
                <th>Tipo</th>
                <th style={{ textAlign: 'right' }}>Total</th>
              </tr>
            </thead>
            <tbody>
              {linhas.map((linha) => (
                <tr key={linha.categoriaId}>
                  <td>{linha.categoriaNome}</td>
                  <td className={linha.tipo === 'Receita' ? 'receita' : 'despesa'}>{linha.tipo}</td>
                  <td className={linha.total >= 0 ? 'receita' : 'despesa'} style={{ textAlign: 'right' }}>
                    {formatCurrency(linha.total)}
                  </td>
                </tr>
              ))}
            </tbody>
            <tfoot>
              <tr>
                <td colSpan={2} style={{ fontWeight: 700 }}>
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