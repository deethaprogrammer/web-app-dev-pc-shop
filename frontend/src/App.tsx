import { BrowserRouter } from 'react-router-dom';
import { AuthProvider } from './context/AuthContext.tsx';
import Router from "./Router.tsx";
import Navbar from './components/navbar/Navbar'

export default function App() {
  return (
    <>
      <BrowserRouter>
        <AuthProvider>
          <Navbar />
          <Router/>
        </AuthProvider>
      </BrowserRouter>
    </>
  )
}

