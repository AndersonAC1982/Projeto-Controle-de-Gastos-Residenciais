import { useEffect, useMemo, useState } from 'react'
import { ConfirmModal } from '../components/ConfirmModal'
import { LoadingSpinner } from '../components/LoadingSpinner'
import { api, getApiErrorMessage } from '../services/api'
import type { Categoria, Pessoa, TipoTransacao, Transacao, TransacaoInput } from '../types'
import { formatCurrency, maskCurrency, unmaskCurrency } from '../utils/masks'

type ExcluirModal = {
  isOpen: boolean
  id: number | null
  descricao: string
}

export function TransacoesPage() {
  const [transacoes, setTransacoes] = useState<Transacao[]>([])
  const [pessoas, setPessoas] = useState<Pessoa[]>([])
  const [categorias, setCategorias] = useState<Categoria[]>([])

  const [descricao, setDescricao] = useState('')
  const [valor, setValor] = useState('')
  const [tipo, setTipo] = useState<TipoTransacao>('Despesa')
  const [data, setData] = useState('')
  const [pessoaId, setPessoaId] = useState('')
  const [categoriaId, setCategoriaId] = useState('')

  const [editandoId, setEditandoId] = useState<number | null>(null)
  const [erro, setErro] = useState('')
  const [loading, setLoading] = useState(true)
  const [salvando, setSalvando] = useState(false)
  const [modalExcluir, setModalExcluir] = useState<ExcluirModal>({ isOpen: false, id: null, descricao: '' })

  useEffect(() => {
    void carregarDados()
  }, [])

  const pessoaSelecionada = useMemo(() => {
    const id = Number.parseInt(pessoaId, 10)
    return pessoas.find((pessoa) => pessoa.id === id)
  }, [pessoas, pessoaId])

  const ehMenorDeIdade = (pessoaSelecionada?.idade ?? 0) < 18

  useEffect(() => {
    if (ehMenorDeIdade && tipo === 'Receita') {
      setTipo('Despesa')
    }
  }, [ehMenorDeIdade, tipo])

  const categoriasFiltradas = useMemo(() => {
    return categorias.filter((categoria) => categoria.tipo === tipo)
  }, [categorias, tipo])

  async function carregarDados() {
    try {
      setLoading(true)

      const [transacoesResponse, pessoasResponse, categoriasResponse] = await Promise.all([
        api.get<Transacao[]>('/transacoes'),
        api.get<Pessoa[]>('/pessoas'),
        api.get<Categoria[]>('/categorias'),
      ])

      setTransacoes(transacoesResponse.data)
      setPessoas(pessoasResponse.data)
      setCategorias(categoriasResponse.data)
    } catch (error) {
      setErro(getApiErrorMessage(error, 'Erro ao carregar dados.'))
    } finally {
      setLoading(false)
    }
  }

  function validar(): TransacaoInput | null {
    if (!descricao.trim()) {
      setErro('Descricao e obrigatoria.')
      return null
    }

    const valorNumero = unmaskCurrency(valor)
    if (valorNumero <= 0) {
      setErro('Valor deve ser maior que zero.')
      return null
    }

    if (!data) {
      setErro('Data e obrigatoria.')
      return null
    }

    const pessoaNumero = Number.parseInt(pessoaId, 10)
    if (!Number.isInteger(pessoaNumero)) {
      setErro('Selecione uma pessoa.')
      return null
    }

    const categoriaNumero = Number.parseInt(categoriaId, 10)
    if (!Number.isInteger(categoriaNumero)) {
      setErro('Selecione uma categoria.')
      return null
    }

    if (ehMenorDeIdade && tipo === 'Receita') {
      setErro('Menores de 18 anos nao podem registrar receita.')
      return null
    }

    return {
      descricao: descricao.trim(),
      valor: valorNumero,
      tipo,
      data,
      pessoaId: pessoaNumero,
      categoriaId: categoriaNumero,
    }
  }

  async function salvar() {
    const payload = validar()
    if (!payload) {
      return
    }

    try {
      setErro('')
      setSalvando(true)

      if (editandoId) {
        await api.put(`/transacoes/${editandoId}`, payload)
      } else {
        await api.post('/transacoes', payload)
      }

      limparFormulario()
      await carregarDados()
    } catch (error) {
      setErro(getApiErrorMessage(error, 'Erro ao salvar transacao.'))
    } finally {
      setSalvando(false)
    }
  }

  function editar(transacao: Transacao) {
    setDescricao(transacao.descricao)
    setValor(formatCurrency(transacao.valor))
    setTipo(transacao.tipo)
    setData(transacao.data)
    setPessoaId(String(transacao.pessoaId))
    setCategoriaId(String(transacao.categoriaId))
    setEditandoId(transacao.id)
    window.scrollTo({ top: 0, behavior: 'smooth' })
  }

  function limparFormulario() {
    setDescricao('')
    setValor('')
    setTipo('Despesa')
    setData('')
    setPessoaId('')
    setCategoriaId('')
    setEditandoId(null)
    setErro('')
  }

  async function confirmarExclusao() {
    if (!modalExcluir.id) {
      return
    }

    try {
      await api.delete(`/transacoes/${modalExcluir.id}`)
      setModalExcluir({ isOpen: false, id: null, descricao: '' })
      await carregarDados()
    } catch (error) {
      setErro(getApiErrorMessage(error, 'Erro ao excluir transacao.'))
      setModalExcluir({ isOpen: false, id: null, descricao: '' })
    }
  }

  function formatDate(value: string): string {
    if (!value) {
      return ''
    }

    const [year, month, day] = value.split('-')
    if (!year || !month || !day) {
      return value
    }

    return `${day}/${month}/${year}`
  }

  return (
    <div className="page">
      <h2>Gerenciar Transacoes</h2>

      <div className="form-card">
        <h3>{editandoId ? 'Editar Transacao' : 'Nova Transacao'}</h3>

        {erro && <div className="erro">{erro}</div>}

        <div className="input-group">
          <label htmlFor="descricao">Descricao</label>
          <input
            id="descricao"
            type="text"
            value={descricao}
            onChange={(event) => setDescricao(event.target.value)}
            disabled={salvando}
            placeholder="Ex: Aluguel"
          />
        </div>

        <div className="input-group">
          <label htmlFor="valor">Valor</label>
          <input
            id="valor"
            type="text"
            value={valor}
            onChange={(event) => setValor(maskCurrency(event.target.value))}
            disabled={salvando}
            placeholder="R$ 0,00"
          />
        </div>

        <div className="input-group">
          <label htmlFor="pessoa">Pessoa</label>
          <select id="pessoa" value={pessoaId} onChange={(event) => setPessoaId(event.target.value)} disabled={salvando}>
            <option value="">Selecione...</option>
            {pessoas.map((pessoa) => (
              <option key={pessoa.id} value={pessoa.id}>
                {pessoa.nome} ({pessoa.idade} anos)
              </option>
            ))}
          </select>
          {ehMenorDeIdade && <small className="warn-msg">Menor de 18 anos so pode registrar despesa.</small>}
        </div>

        <div className="input-group">
          <label htmlFor="tipo">Tipo</label>
          <select
            id="tipo"
            value={tipo}
            onChange={(event) => setTipo(event.target.value as TipoTransacao)}
            disabled={salvando || ehMenorDeIdade}
          >
            <option value="Despesa">Despesa</option>
            {!ehMenorDeIdade && <option value="Receita">Receita</option>}
          </select>
        </div>

        <div className="input-group">
          <label htmlFor="categoria">Categoria</label>
          <select
            id="categoria"
            value={categoriaId}
            onChange={(event) => setCategoriaId(event.target.value)}
            disabled={salvando}
          >
            <option value="">Selecione...</option>
            {categoriasFiltradas.map((categoria) => (
              <option key={categoria.id} value={categoria.id}>
                {categoria.nome}
              </option>
            ))}
          </select>
        </div>

        <div className="input-group">
          <label htmlFor="data">Data</label>
          <input id="data" type="date" value={data} onChange={(event) => setData(event.target.value)} disabled={salvando} />
        </div>

        <div className="button-group">
          <button type="button" className="btn-primary" onClick={() => void salvar()} disabled={salvando}>
            {salvando ? 'Salvando...' : editandoId ? 'Atualizar' : 'Cadastrar'}
          </button>

          {(editandoId || descricao) && (
            <button type="button" className="btn-secondary" onClick={limparFormulario} disabled={salvando}>
              Cancelar
            </button>
          )}
        </div>
      </div>

      <div className="table-card">
        <h3>Transacoes cadastradas</h3>

        {loading ? (
          <LoadingSpinner message="Carregando transacoes..." />
        ) : (
          <table>
            <thead>
              <tr>
                <th>Data</th>
                <th>Pessoa</th>
                <th>Descricao</th>
                <th>Categoria</th>
                <th style={{ textAlign: 'right' }}>Valor</th>
                <th>Acoes</th>
              </tr>
            </thead>
            <tbody>
              {transacoes.map((transacao) => (
                <tr key={transacao.id}>
                  <td>{formatDate(transacao.data)}</td>
                  <td>{transacao.pessoaNome}</td>
                  <td>{transacao.descricao}</td>
                  <td>{transacao.categoriaNome}</td>
                  <td className={transacao.tipo === 'Receita' ? 'receita' : 'despesa'} style={{ textAlign: 'right' }}>
                    {transacao.tipo === 'Receita' ? '+' : '-'} {formatCurrency(transacao.valor)}
                  </td>
                  <td>
                    <button type="button" className="btn-edit" onClick={() => editar(transacao)}>
                      Editar
                    </button>
                    <button
                      type="button"
                      className="btn-delete"
                      onClick={() =>
                        setModalExcluir({
                          isOpen: true,
                          id: transacao.id,
                          descricao: transacao.descricao,
                        })
                      }
                    >
                      Excluir
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        )}
      </div>

      <ConfirmModal
        isOpen={modalExcluir.isOpen}
        title="Confirmar exclusao"
        message={`Deseja excluir a transacao \"${modalExcluir.descricao}\"?`}
        confirmText="Excluir"
        type="danger"
        onConfirm={() => void confirmarExclusao()}
        onCancel={() => setModalExcluir({ isOpen: false, id: null, descricao: '' })}
      />
    </div>
  )
}