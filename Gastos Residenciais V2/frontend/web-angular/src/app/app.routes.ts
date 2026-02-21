import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', loadComponent: () => import('./pages/pessoas/pessoas.component').then(m => m.PessoasComponent) },
  { path: 'pessoas', loadComponent: () => import('./pages/pessoas/pessoas.component').then(m => m.PessoasComponent) },
  { path: 'categorias', loadComponent: () => import('./pages/categorias/categorias.component').then(m => m.CategoriasComponent) },
  { path: 'transacoes', loadComponent: () => import('./pages/transacoes/transacoes.component').then(m => m.TransacoesComponent) },
  { path: 'relatorios-pessoas', loadComponent: () => import('./pages/relatorios-pessoas/relatorios-pessoas.component').then(m => m.RelatoriosPessoasComponent) },
  { path: 'relatorios-categorias', loadComponent: () => import('./pages/relatorios-categorias/relatorios-categorias.component').then(m => m.RelatoriosCategoriasComponent) },
];
