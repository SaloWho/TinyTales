import { createContext, ReactNode, useContext, useMemo, useState } from 'react';

type AuthContextValue = {
  isAuthenticated: boolean;
  userName: string | null;
  login: (email: string) => void;
  logout: () => void;
};

const AuthContext = createContext<AuthContextValue | null>(null);

const storageKey = 'tinytales.admin';

export function AuthProvider({ children }: { children: ReactNode }) {
  const [userName, setUserName] = useState<string | null>(() => localStorage.getItem(storageKey));

  const value = useMemo<AuthContextValue>(() => ({
    isAuthenticated: userName !== null,
    userName,
    login: (email: string) => {
      const nextUserName = email.trim();
      localStorage.setItem(storageKey, nextUserName);
      setUserName(nextUserName);
    },
    logout: () => {
      localStorage.removeItem(storageKey);
      setUserName(null);
    },
  }), [userName]);

  return (
    <AuthContext.Provider value={value}>
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  const context = useContext(AuthContext);

  if (!context) {
    throw new Error('useAuth must be used inside AuthProvider.');
  }

  return context;
}
