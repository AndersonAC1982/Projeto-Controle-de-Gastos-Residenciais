import { useEffect, useState } from 'react'
import { ConfirmModal } from '../components/ConfirmModal'
import { LoadingSpinner } from '../components/LoadingSpinner'
import { api, getApiErrorMessage } from '../services/api'
import type { Pessoa, PessoaInput } from '../types'

type ExcluirModal = {
  isOpen: boolean
  id: number | null
  nome: string
}

export function PessoasPage() {
  const [pessoas, setPessoas] = useState<Pessoa[]>([])
  const [nome, setNome] = useState('')
  const [idade, setIdade] = useState('')
  const [editandoId, setEditandoId] = useState<number | null>(null)
  const [erro, setErro] = useState('')
  const [loading, setLoading] = useState(true)
  const [salvando, setSalvando] = useState(false)
  const [modalExcluir, setModalExcluir] = useState<ExcluirModal>({ isOpen: false, id: null, nome: '' })

  useEffect(() => {
    void carregarPessoas()
  }, [])

  async function carregarPessoas() {
    try {
      setLoading(true)
      const response = await api.get<Pessoa[]>('/pessoas')
      setPessoas(response.data)
    } catch (error) {
      setErro(getApiErrorMessage(error, 'Erro ao carregar pessoas.'))
    } finally {
      setLoading(false)
    }
  }

  function validar(): PessoaInput | null {
    if (!nome.trim()) {
      setErro('O nome e obrigatorio.')
      return null
    }

    const idadeNumero = Number.parseInt(idade, 10)
    if (!Number.isInteger(idadeNumero) || idadeNumero < 0 || idadeNumero > 150) {
      setErro('A idade deve estar entre 0 e 150.')
      return null
    }

    return {
      nome: nome.trim(),
      idade: idadeNumero,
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
        await api.put(`/pessoas/${editandoId}`, payload)
      } else {
        await api.post('/pessoas', payload)
      }

      limparFormulario()
      await carregarPessoas()
    } catch (error) {
      setErro(getApiErrorMessage(error, 'Erro ao salvar pessoa.'))
    } finally {
      setSalvando(false)
    }
  }

  function editar(pessoa: Pessoa) {
    setNome(pessoa.nome)
    setIdade(String(pessoa.idade))
    setEditandoId(pessoa.id)
    window.scrollTo({ top: 0, behavior: 'smooth' })
  }

  function limparFormulario() {
    setNome('')
    setIdade('')
    setEditandoId(null)
    setErro('')
  }

  async function confirmarExclusao() {
    if (!modalExcluir.id) {
      return
    }

    try {
      await api.delete(`/pessoas/${modalExcluir.id}`)
      setModalExcluir({ isOpen: false, id: null, nome: '' })
      await carregarPessoas()
    } catch (error) {
      setErro(getApiErrorMessage(error, 'Erro ao excluir pessoa.'))
      setModalExcluir({ isOpen: false, id: null, nome: '' })
    }
  }

  return (
    <div className="page">
      <h2>Gerenciar Pessoas</h2>

      <div className="form-card">
        <h3>{editandoId ? 'Editar Pessoa' : 'Nova Pessoa'}</h3>

        {erro && <div className="erro">{erro}</div>}

        <div className="input-group">
          <label htmlFor="nome">Nome completo</label>
          <input
            id="nome"
            type="text"
            value={nome}
            onChange={(event) => setNome(event.target.value)}
            maxLength={200}
            disabled={salvando}
            placeholder="Ex: Joao Silva"
          />
        </div>

        <div className="input-group">
          <label htmlFor="idade">Idade</label>
          <input
            id="idade"
            type="number"
            value={idade}
            onChange={(event) => setIdade(event.target.value)}
            disabled={salvando}
            placeholder="Ex: 25"
          />
        </div>

        <div className="button-group">
          <button type="button" className="btn-primary" onClick={() => void salvar()} disabled={salvando}>
            {salvando ? 'Salvando...' : editandoId ? 'Atualizar' : 'Cadastrar'}
          </button>

          {(editandoId || nome || idade) && (
            <button type="button" className="btn-secondary" onClick={limparFormulario} disabled={salvando}>
              Cancelar
            </button>
          )}
        </div>
      </div>

      <div className="table-card">
        <h3>Pessoas cadastradas</h3>

        {loading ? (
          <LoadingSpinner message="Carregando pessoas..." />
        ) : (
          <table>
            <thead>
              <tr>
                <th>ID</th>
                <th>Nome</th>
                <th>Idade</th>
                <th style={{ textAlign: 'center' }}>Acoes</th>
              </tr>
            </thead>
            <tbody>
              {pessoas.map((pessoa) => (
                <tr key={pessoa.id}>
                  <td>{pessoa.id}</td>
                  <td>{pessoa.nome}</td>
                  <td>{pessoa.idade} anos</td>
                  <td style={{ textAlign: 'center' }}>
                    <button type="button" className="btn-edit" onClick={() => editar(pessoa)}>
                      Editar
                    </button>
                    <button
                      type="button"
                      className="btn-delete"
                      onClick={() => setModalExcluir({ isOpen: true, id: pessoa.id, nome: pessoa.nome })}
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
        message={`Deseja excluir ${modalExcluir.nome}? As transacoes desta pessoa tambem serao removidas.`}
        confirmText="Excluir"
        type="danger"
        onConfirm={() => void confirmarExclusao()}
        onCancel={() => setModalExcluir({ isOpen: false, id: null, nome: '' })}
      />
    </div>
  )
}