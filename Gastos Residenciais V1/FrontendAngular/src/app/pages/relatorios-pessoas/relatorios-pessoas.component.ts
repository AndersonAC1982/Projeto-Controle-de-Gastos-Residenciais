import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ApiService } from '../../services/api.service';
import { LinhaRelatorioPessoa } from '../../models';
import { CurrencyFormatPipe } from '../../pipes/currency-format.pipe';
import { LoadingSpinnerComponent } from '../../components/loading-spinner/loading-spinner.component';

@Component({
  selector: 'app-relatorios-pessoas',
  standalone: true,
  imports: [CommonModule, CurrencyFormatPipe, LoadingSpinnerComponent],
  templateUrl: './relatorios-pessoas.component.html',
  styleUrl: './relatorios-pessoas.component.css',
})
export class RelatoriosPessoasComponent implements OnInit {
  linhas: LinhaRelatorioPessoa[] = [];
  loading = true;
  erro = '';

  get totalGeral(): number {
    return this.linhas.reduce((acc, l) => acc + l.saldoTotal, 0);
  }

  constructor(private api: ApiService) {}

  ngOnInit(): void {
    this.api.get<LinhaRelatorioPessoa[]>('/relatorios/pessoas').subscribe({
      next: (data) => {
        this.linhas = data;
        this.loading = false;
      },
      error: () => {
        this.erro = 'Erro ao carregar relatório de pessoas.';
        this.loading = false;
      },
    });
  }
}
