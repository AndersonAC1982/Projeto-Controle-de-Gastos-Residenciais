import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ApiService } from '../../services/api.service';
import { Pessoa } from '../../models';
import { LoadingSpinnerComponent } from '../../components/loading-spinner/loading-spinner.component';
import { ConfirmModalComponent } from '../../components/confirm-modal/confirm-modal.component';

@Component({
  selector: 'app-pessoas',
  standalone: true,
  imports: [CommonModule, FormsModule, LoadingSpinnerComponent, ConfirmModalComponent],
  templateUrl: './pessoas.component.html',
  styleUrl: './pessoas.component.css',
})
export class PessoasComponent implements OnInit {
  pessoas: Pessoa[] = [];
  nome = '';
  idade = '';
  editando: number | null = null;
  erro = '';
  loading = true;
  salvando = false;
  modalExcluir = { isOpen: false, id: null as number | null, nome: '' };

  constructor(private api: ApiService) {}

  ngOnInit(): void {
    this.carregarPessoas();
  }

  carregarPessoas(): void {
    this.loading = true;
    this.api.get<Pessoa[]>('/pessoas').subscribe({
      next: (data) => {
        this.pessoas = data;
        this.loading = false;
      },
      error: () => {
        this.erro = 'Erro ao carregar pessoas';
        this.loading = false;
      },
    });
  }

  salvar(): void {
    if (!this.nome.trim()) {
      this.erro = 'O nome e obrigatorio';
      return;
    }

    const idadeNum = parseInt(this.idade, 10);
    if (isNaN(idadeNum) || idadeNum < 0 || idadeNum > 150) {
      this.erro = 'Informe uma idade valida (0 a 150)';
      return;
    }

    this.erro = '';
    this.salvando = true;
    const dados = { nome: this.nome.trim(), idade: idadeNum };
    const req = this.editando
      ? this.api.put(`/pessoas/${this.editando}`, { id: this.editando, ...dados })
      : this.api.post('/pessoas', dados);

    req.subscribe({
      next: () => {
        this.limpar();
        this.carregarPessoas();
        this.salvando = false;
      },
      error: (err) => {
        this.erro = err.error?.message || err.error || 'Erro ao salvar pessoa';
        this.salvando = false;
      },
    });
  }

  editar(p: Pessoa): void {
    this.nome = p.nome;
    this.idade = p.idade.toString();
    this.editando = p.id;
    window.scrollTo({ top: 0, behavior: 'smooth' });
  }

  limpar(): void {
    this.nome = '';
    this.idade = '';
    this.editando = null;
    this.erro = '';
  }

  abrirModalExcluir(id: number, nome: string): void {
    this.modalExcluir = { isOpen: true, id, nome };
  }

  confirmarExclusao(): void {
    if (this.modalExcluir.id == null) return;

    this.api.delete(`/pessoas/${this.modalExcluir.id}`).subscribe({
      next: () => {
        this.modalExcluir = { isOpen: false, id: null, nome: '' };
        this.carregarPessoas();
      },
      error: (err) => {
        this.erro = err.error?.message || 'Erro ao excluir pessoa';
        this.modalExcluir = { isOpen: false, id: null, nome: '' };
      },
    });
  }

  cancelarModal(): void {
    this.modalExcluir = { isOpen: false, id: null, nome: '' };
  }
}
