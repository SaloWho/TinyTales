import { FormEvent, useState } from 'react';
import { Navigate, useLocation, useNavigate } from 'react-router-dom';
import { useAuth } from '../auth/AuthContext';

type LoginLocationState = {
  returnTo?: string;
};

export function LoginPage() {
  const { isAuthenticated, login } = useAuth();
  const navigate = useNavigate();
  const location = useLocation();
  const state = location.state as LoginLocationState | null;
  const returnTo = state?.returnTo ?? '/admin';
  const [email, setEmail] = useState('admin@tinytales.local');
  const [password, setPassword] = useState('');
  const [error, setError] = useState('');

  if (isAuthenticated) {
    return <Navigate to={returnTo} replace />;
  }

  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();

    if (!email.trim() || !password.trim()) {
      setError('Enter an email and password.');
      return;
    }

    login(email);
    navigate(returnTo, { replace: true });
  }

  return (
    <section className="loginLayout">
      <div className="loginPanel">
        <p className="eyebrow">Admin login</p>
        <h1>Sign in</h1>
        <form className="loginForm" onSubmit={handleSubmit}>
          <label>
            Email
            <input
              autoComplete="username"
              value={email}
              onChange={(event) => setEmail(event.target.value)}
              type="email"
            />
          </label>
          <label>
            Password
            <input
              autoComplete="current-password"
              value={password}
              onChange={(event) => setPassword(event.target.value)}
              type="password"
            />
          </label>
          {error ? <p className="formError">{error}</p> : null}
          <button className="primaryButton" type="submit">Login</button>
        </form>
      </div>
      <aside className="loginAside">
        <strong>TinyTales Admin</strong>
        <span>Stories, games, and learning content live here.</span>
      </aside>
    </section>
  );
}
