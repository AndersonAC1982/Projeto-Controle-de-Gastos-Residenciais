import { BrowserRouter, Link, Route, Routes } from 'react-router-dom'
import { CategoriasPage } from './pages/Categorias'
import { PessoasPage } from './pages/Pessoas'
import { RelatoriosCategoriasPage } from './pages/RelatoriosCategorias'
import { RelatoriosPessoasPage } from './pages/RelatoriosPessoas'
import { TransacoesPage } from './pages/Transacoes'
import './App.css'

export default function App() {
  return (
    <BrowserRouter>
      <div className="app">
        <nav className="navbar">
          <h1>Gastos Residenciais V2</h1>
          <div className="nav-links">
            <Link to="/">Pessoas</Link>
            <Link to="/categorias">Categorias</Link>
            <Link to="/transacoes">Transacoes</Link>
            <Link to="/relatorios-pessoas">Relatorio Pessoas</Link>
            <Link to="/relatorios-categorias">Relatorio Categorias</Link>
          </div>
        </nav>

        <main className="main-content">
          <Routes>
            <Route path="/" element={<PessoasPage />} />
            <Route path="/categorias" element={<CategoriasPage />} />
            <Route path="/transacoes" element={<TransacoesPage />} />
            <Route path="/relatorios-pessoas" element={<RelatoriosPessoasPage />} />
            <Route path="/relatorios-categorias" element={<RelatoriosCategoriasPage />} />
          </Routes>
        </main>
      </div>
    </BrowserRouter>
  )
}