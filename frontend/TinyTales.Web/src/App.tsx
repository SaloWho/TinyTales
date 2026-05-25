import { NavLink, Route, Routes } from 'react-router-dom';
import { ProtectedRoute } from './auth/ProtectedRoute';
import { useAuth } from './auth/AuthContext';
import { AdminPage } from './pages/AdminPage';
import { GamesPage } from './pages/GamesPage';
import { HomePage } from './pages/HomePage';
import { LearningPage } from './pages/LearningPage';
import { LearningActivityPage } from './pages/LearningActivityPage';
import { LoginPage } from './pages/LoginPage';
import { MathGamePage } from './pages/MathGamePage';
import { NotFoundPage } from './pages/NotFoundPage';
import { PaintGamePage } from './pages/PaintGamePage';
import { ShapeMatchGamePage } from './pages/ShapeMatchGamePage';
import { StoryReaderPage } from './pages/StoryReaderPage';
import { StoriesPage } from './pages/StoriesPage';

export default function App() {
  const { isAuthenticated } = useAuth();

  return (
    <div className="appShell">
      <header className="siteHeader">
        <NavLink to="/" className="brand" aria-label="TinyTales home">
          <span className="brandMark">Tt</span>
          <span>TinyTales</span>
        </NavLink>
        <nav className="mainNav" aria-label="Main navigation">
          <NavLink to="/stories">Stories</NavLink>
          <NavLink to="/games">Games</NavLink>
          <NavLink to="/learning">Learning</NavLink>
          <NavLink to={isAuthenticated ? '/admin' : '/login'}>
            {isAuthenticated ? 'Admin' : 'Login'}
          </NavLink>
        </nav>
      </header>

      <main>
        <Routes>
          <Route path="/" element={<HomePage />} />
          <Route path="/stories" element={<StoriesPage />} />
          <Route path="/stories/:slug" element={<StoryReaderPage />} />
          <Route path="/games" element={<GamesPage />} />
          <Route path="/games/paint" element={<PaintGamePage />} />
          <Route path="/games/shapes" element={<ShapeMatchGamePage />} />
          <Route path="/games/math" element={<MathGamePage />} />
          <Route path="/learning" element={<LearningPage />} />
          <Route path="/learning/:slug" element={<LearningActivityPage />} />
          <Route path="/login" element={<LoginPage />} />
          <Route
            path="/admin"
            element={(
              <ProtectedRoute>
                <AdminPage />
              </ProtectedRoute>
            )}
          />
          <Route path="*" element={<NotFoundPage />} />
        </Routes>
      </main>
    </div>
  );
}
