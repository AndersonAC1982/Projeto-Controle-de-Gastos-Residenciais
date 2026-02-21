import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ApiService } from '../../services/api.service';
import { LinhaRelatorioCategoria } from '../../models';
import { CurrencyFormatPipe } from '../../pipes/currency-format.pipe';
import { LoadingSpinnerComponent } from '../../components/loading-spinner/loading-spinner.component';

@Component({
  selector: 'app-relatorios-categorias',
  standalone: true,
  imports: [CommonModule, CurrencyFormatPipe, LoadingSpinnerComponent],
  templateUrl: './relatorios-categorias.component.html',
  styleUrl: './relatorios-categorias.component.css',
})
export class RelatoriosCategoriasComponent implements OnInit {
  linhas: LinhaRelatorioCategoria[] = [];
  loading = true;
  erro = '';

  get totalGeral(): number {
    return this.linhas.reduce((acc, l) => acc + l.totalGasto, 0);
  }

  constructor(private api: ApiService) {}

  ngOnInit(): void {
    this.api.get<LinhaRelatorioCategoria[]>('/relatorios/categorias').subscribe({
      next: (data) => {
        this.linhas = data;
        this.loading = false;
      },
      error: () => {
        this.erro = 'Erro ao carregar relatório de categorias.';
        this.loading = false;
      },
    });
  }
}
