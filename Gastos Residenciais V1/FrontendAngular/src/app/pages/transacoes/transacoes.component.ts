import { Component, OnInit, computed, effect } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { forkJoin } from 'rxjs';
import { ApiService } from '../../services/api.service';
import { Transacao, Pessoa, Categoria } from '../../models';
import { formatCurrency, unmaskCurrency, maskCurrency } from '../../utils/masks';
import { CurrencyFormatPipe } from '../../pipes/currency-format.pipe';
import { LoadingSpinnerComponent } from '../../components/loading-spinner/loading-spinner.component';
import { ConfirmModalComponent } from '../../components/confirm-modal/confirm-modal.component';

@Component({
  selector: 'app-transacoes',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    CurrencyFormatPipe,
    LoadingSpinnerComponent,
    ConfirmModalComponent,
  ],
  templateUrl: './transacoes.component.html',
  styleUrl: './transacoes.component.css',
})
export class TransacoesComponent implements OnInit {
  transacoes: Transacao[] = [];
  pessoas: Pessoa[] = [];
  categorias: Categoria[] = [];

  descricao = '';
  valor = '';
  tipo: 'Receita' | 'Despesa' = 'Despesa';
  data = '';
  pessoaId = '';
  categoriaId = '';
  editando: number | null = null;
  erro = '';
  loading = true;
  salvando = false;
  modalExcluir = { isOpen: false, id: null as number | null, descricao: '' };

  pessoaSelecionada = computed(() =>
    this.pessoas.find((p) => p.id === parseInt(this.pessoaId, 10))
  );
  ehMenorDeIdade = computed(() => {
    const p = this.pessoaSelecionada();
    return p ? p.idade < 18 : false;
  });
  categoriasFiltradas = computed(() => {
    const t = this.tipo;
    return this.categorias.filter((c) => {
      const finalidade = (c as { tipo?: string }).tipo;
      if (finalidade === 'Ambas') return true;
      return finalidade === t;
    });
  });

  constructor(private api: ApiService) {
    effect(() => {
      if (this.ehMenorDeIdade() && this.tipo === 'Receita') {
        this.tipo = 'Despesa';
      }
    });
  }

  ngOnInit(): void {
    this.carregarDados();
  }

  carregarDados(): void {
    this.loading = true;
    this.erro = '';
    forkJoin({
      transacoes: this.api.get<Transacao[]>('/transacoes'),
      pessoas: this.api.get<Pessoa[]>('/pessoas'),
      categorias: this.api.get<Categoria[]>('/categorias'),
    }).subscribe({
      next: ({ transacoes, pessoas, categorias }) => {
        this.transacoes = transacoes;
        this.pessoas = pessoas;
        this.categorias = categorias;
        this.loading = false;
      },
      error: () => {
        this.erro = 'Erro ao carregar dados';
        this.loading = false;
      },
    });
  }

  formatCurrencyVal(v: number): string {
    return formatCurrency(v);
  }

  maskValor(value: string): void {
    this.valor = maskCurrency(value);
  }

  salvar(): void {
    this.erro = '';
    this.salvando = true;
    const valorNum = unmaskCurrency(this.valor);
    const pessoaIdNum = parseInt(this.pessoaId, 10);
    const categoriaIdNum = parseInt(this.categoriaId, 10);
    const dados = {
      descricao: this.descricao.trim(),
      valor: valorNum,
      tipo: this.tipo,
      data: this.data,
      pessoaId: pessoaIdNum,
      categoriaId: categoriaIdNum,
    };
    const req = this.editando
      ? this.api.put(`/transacoes/${this.editando}`, { ...dados, id: this.editando })
      : this.api.post('/transacoes', dados);
    req.subscribe({
      next: () => {
        this.limpar();
        this.carregarDados();
        this.salvando = false;
      },
      error: (err) => {
        const data = err.error;
        this.erro = typeof data === 'string' ? data : (data?.mensagem || 'Erro ao processar requisição');
        this.salvando = false;
      },
    });
  }

  editar(t: Transacao): void {
    this.descricao = t.descricao;
    this.valor = formatCurrency(t.valor);
    this.tipo = t.tipo;
    this.data = t.data.split('T')[0];
    this.pessoaId = t.pessoaId.toString();
    this.categoriaId = t.categoriaId.toString();
    this.editando = t.id;
    window.scrollTo({ top: 0, behavior: 'smooth' });
  }

  limpar(): void {
    this.descricao = '';
    this.valor = '';
    this.tipo = 'Despesa';
    this.data = '';
    this.pessoaId = '';
    this.categoriaId = '';
    this.editando = null;
    this.erro = '';
  }

  abrirModalExcluir(id: number, descricao: string): void {
    this.modalExcluir = { isOpen: true, id, descricao };
  }

  confirmarExclusao(): void {
    if (this.modalExcluir.id == null) return;
    this.api.delete(`/transacoes/${this.modalExcluir.id}`).subscribe({
      next: () => {
        this.modalExcluir = { isOpen: false, id: null, descricao: '' };
        this.carregarDados();
      },
      error: (err) => {
        this.erro = err.error?.mensagem || 'Erro ao excluir';
        this.modalExcluir = { isOpen: false, id: null, descricao: '' };
      },
    });
  }

  cancelarModal(): void {
    this.modalExcluir = { isOpen: false, id: null, descricao: '' };
  }
}
