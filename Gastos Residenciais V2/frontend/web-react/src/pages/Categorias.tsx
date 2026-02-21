import { useEffect, useState } from 'react'
import { ConfirmModal } from '../components/ConfirmModal'
import { LoadingSpinner } from '../components/LoadingSpinner'
import { api, getApiErrorMessage } from '../services/api'
import type { Categoria, CategoriaInput, TipoTransacao } from '../types'

type ExcluirModal = {
  isOpen: boolean
  id: number | null
  nome: string
}

export function CategoriasPage() {
  const [categorias, setCategorias] = useState<Categoria[]>([])
  const [nome, setNome] = useState('')
  const [tipo, setTipo] = useState<TipoTransacao>('Despesa')
  const [editandoId, setEditandoId] = useState<number | null>(null)
  const [erro, setErro] = useState('')
  const [loading, setLoading] = useState(true)
  const [salvando, setSalvando] = useState(false)
  const [modalExcluir, setModalExcluir] = useState<ExcluirModal>({ isOpen: false, id: null, nome: '' })

  useEffect(() => {
    void carregarCategorias()
  }, [])

  async function carregarCategorias() {
    try {
      setLoading(true)
      const response = await api.get<Categoria[]>('/categorias')
      setCategorias(response.data)
    } catch (error) {
      setErro(getApiErrorMessage(error, 'Erro ao carregar categorias.'))
    } finally {
      setLoading(false)
    }
  }

  function validar(): CategoriaInput | null {
    if (!nome.trim()) {
      setErro('O nome da categoria e obrigatorio.')
      return null
    }

    return {
      nome: nome.trim(),
      tipo,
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
        await api.put(`/categorias/${editandoId}`, payload)
      } else {
        await api.post('/categorias', payload)
      }

      limparFormulario()
      await carregarCategorias()
    } catch (error) {
      setErro(getApiErrorMessage(error, 'Erro ao salvar categoria.'))
    } finally {
      setSalvando(false)
    }
  }

  function editar(categoria: Categoria) {
    setNome(categoria.nome)
    setTipo(categoria.tipo)
    setEditandoId(categoria.id)
    window.scrollTo({ top: 0, behavior: 'smooth' })
  }

  function limparFormulario() {
    setNome('')
    setTipo('Despesa')
    setEditandoId(null)
    setErro('')
  }

  async function confirmarExclusao() {
    if (!modalExcluir.id) {
      return
    }

    try {
      await api.delete(`/categorias/${modalExcluir.id}`)
      setModalExcluir({ isOpen: false, id: null, nome: '' })
      await carregarCategorias()
    } catch (error) {
      setErro(getApiErrorMessage(error, 'Erro ao excluir categoria.'))
      setModalExcluir({ isOpen: false, id: null, nome: '' })
    }
  }

  return (
    <div className="page">
      <h2>Gerenciar Categorias</h2>

      <div className="form-card">
        <h3>{editandoId ? 'Editar Categoria' : 'Nova Categoria'}</h3>

        {erro && <div className="erro">{erro}</div>}

        <div className="input-group">
          <label htmlFor="categoria-nome">Nome</label>
          <input
            id="categoria-nome"
            type="text"
            value={nome}
            onChange={(event) => setNome(event.target.value)}
            maxLength={50}
            disabled={salvando}
            placeholder="Ex: Salario"
          />
        </div>

        <div className="input-group">
          <label htmlFor="categoria-tipo">Tipo</label>
          <select
            id="categoria-tipo"
            value={tipo}
            onChange={(event) => setTipo(event.target.value as TipoTransacao)}
            disabled={salvando}
          >
            <option value="Receita">Receita</option>
            <option value="Despesa">Despesa</option>
          </select>
        </div>

        <div className="button-group">
          <button type="button" className="btn-primary" onClick={() => void salvar()} disabled={salvando}>
            {salvando ? 'Salvando...' : editandoId ? 'Atualizar' : 'Cadastrar'}
          </button>

          {(editandoId || nome) && (
            <button type="button" className="btn-secondary" onClick={limparFormulario} disabled={salvando}>
              Cancelar
            </button>
          )}
        </div>
      </div>

      <div className="table-card">
        <h3>Categorias cadastradas</h3>

        {loading ? (
          <LoadingSpinner message="Carregando categorias..." />
        ) : (
          <table>
            <thead>
              <tr>
                <th>ID</th>
                <th>Nome</th>
                <th>Tipo</th>
                <th style={{ textAlign: 'center' }}>Acoes</th>
              </tr>
            </thead>
            <tbody>
              {categorias.length === 0 ? (
                <tr>
                  <td colSpan={4} style={{ textAlign: 'center' }}>
                    Nenhuma categoria cadastrada.
                  </td>
                </tr>
              ) : (
                categorias.map((categoria) => (
                  <tr key={categoria.id}>
                    <td>{categoria.id}</td>
                    <td>{categoria.nome}</td>
                    <td className={categoria.tipo === 'Receita' ? 'receita' : 'despesa'}>{categoria.tipo}</td>
                    <td style={{ textAlign: 'center' }}>
                      <button type="button" className="btn-edit" onClick={() => editar(categoria)}>
                        Editar
                      </button>
                      <button
                        type="button"
                        className="btn-delete"
                        onClick={() => setModalExcluir({ isOpen: true, id: categoria.id, nome: categoria.nome })}
                      >
                        Excluir
                      </button>
                    </td>
                  </tr>
                ))
              )}
            </tbody>
          </table>
        )}
      </div>

      <ConfirmModal
        isOpen={modalExcluir.isOpen}
        title="Confirmar exclusao"
        message={`Deseja excluir a categoria ${modalExcluir.nome}?`}
        confirmText="Excluir"
        type="danger"
        onConfirm={() => void confirmarExclusao()}
        onCancel={() => setModalExcluir({ isOpen: false, id: null, nome: '' })}
      />
    </div>
  )
}