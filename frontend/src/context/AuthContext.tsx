import { useState, type ReactNode } from "react";
import { AuthContext, type AuthUser } from "./authContextType";
import { useNavigate } from "react-router-dom";

export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<AuthUser | null>(null);
  const Navigate = useNavigate();

  return (
    <AuthContext.Provider
      value={{
        user,
        login: (user) => {
          setUser(user);
          Navigate('/');
        },
        logOut: () => {
          setUser(null);
          Navigate('/Login');
        },
      }}
    >
      {children}
    </AuthContext.Provider>
  )
}