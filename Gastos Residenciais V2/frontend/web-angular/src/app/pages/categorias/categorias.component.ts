import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../services/api.service';
import { Categoria } from '../../models';
import { LoadingSpinnerComponent } from '../../components/loading-spinner/loading-spinner.component';
import { ConfirmModalComponent } from '../../components/confirm-modal/confirm-modal.component';

@Component({
  selector: 'app-categorias',
  standalone: true,
  imports: [CommonModule, FormsModule, LoadingSpinnerComponent, ConfirmModalComponent],
  templateUrl: './categorias.component.html',
  styleUrl: './categorias.component.css',
})
export class CategoriasComponent implements OnInit {
  categorias: Categoria[] = [];
  nome = '';
  tipo: 'Receita' | 'Despesa' = 'Despesa';
  editando: number | null = null;
  erro = '';
  loading = true;
  salvando = false;
  modalExcluir = { isOpen: false, id: null as number | null, nome: '' };

  constructor(private api: ApiService) {}

  ngOnInit(): void {
    this.carregarCategorias();
  }

  carregarCategorias(): void {
    this.loading = true;
    this.api.get<Categoria[]>('/categorias').subscribe({
      next: (data) => {
        this.categorias = data;
        this.loading = false;
      },
      error: () => {
        this.erro = 'Erro ao carregar categorias';
        this.loading = false;
      },
    });
  }

  salvar(): void {
    if (!this.nome.trim()) {
      this.erro = 'O nome da categoria e obrigatorio';
      return;
    }

    this.erro = '';
    this.salvando = true;
    const dados = { nome: this.nome.trim(), tipo: this.tipo };
    const req = this.editando
      ? this.api.put(`/categorias/${this.editando}`, { id: this.editando, ...dados })
      : this.api.post('/categorias', dados);

    req.subscribe({
      next: () => {
        this.limpar();
        this.carregarCategorias();
        this.salvando = false;
      },
      error: (err) => {
        this.erro = err.error?.message || 'Erro ao salvar categoria';
        this.salvando = false;
      },
    });
  }

  editar(c: Categoria): void {
    this.nome = c.nome;
    this.tipo = (c.tipo === 'Receita' ? 'Receita' : 'Despesa') as 'Receita' | 'Despesa';
    this.editando = c.id;
    window.scrollTo({ top: 0, behavior: 'smooth' });
  }

  limpar(): void {
    this.nome = '';
    this.tipo = 'Despesa';
    this.editando = null;
    this.erro = '';
  }

  abrirModalExcluir(id: number, nome: string): void {
    this.modalExcluir = { isOpen: true, id, nome };
  }

  confirmarExclusao(): void {
    if (this.modalExcluir.id == null) return;

    this.api.delete(`/categorias/${this.modalExcluir.id}`).subscribe({
      next: () => {
        this.modalExcluir = { isOpen: false, id: null, nome: '' };
        this.carregarCategorias();
      },
      error: (err) => {
        this.erro = err.error?.message || 'Erro ao excluir categoria';
        this.modalExcluir = { isOpen: false, id: null, nome: '' };
      },
    });
  }

  cancelarModal(): void {
    this.modalExcluir = { isOpen: false, id: null, nome: '' };
  }
}
