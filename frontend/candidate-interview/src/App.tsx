import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom';
import CandidateLogin from './pages/CandidateLogin';
import Interview from './pages/Interview';
import './App.css';

function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route path="/" element={<CandidateLogin />} />
        <Route path="/interview" element={<Interview />} />
        <Route path="*" element={<Navigate to="/" />} />
      </Routes>
    </BrowserRouter>
  );
}

export default App;
