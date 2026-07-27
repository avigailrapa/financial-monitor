import { Navigate, NavLink, Route, Routes } from 'react-router-dom'
import AddTransactionPage from './pages/AddTransactionPage'
import MonitorPage from './pages/MonitorPage'
import './App.css'

function App() {
  return (
    <div className="app">
      <nav className="app-nav">
        <NavLink to="/add">Simulator</NavLink>
        <NavLink to="/monitor">Live Dashboard</NavLink>
      </nav>
      <main>
        <Routes>
          <Route path="/add" element={<AddTransactionPage />} />
          <Route path="/monitor" element={<MonitorPage />} />
          <Route path="*" element={<Navigate to="/monitor" replace />} />
        </Routes>
      </main>
    </div>
  )
}

export default App
