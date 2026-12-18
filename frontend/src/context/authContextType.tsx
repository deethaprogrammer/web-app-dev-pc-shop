import { createContext } from "react";

export type AuthUser = {
  id: string;
  username: string;
};

type AuthContextType = {
  user: AuthUser | null;
  login: (user: AuthUser) => void;
  logOut: () => void;
};

export const AuthContext = createContext<AuthContextType | null>(null);