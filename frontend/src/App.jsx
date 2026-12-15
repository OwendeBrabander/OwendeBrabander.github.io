import { Routes, Route } from "react-router";
 
import Navbar from "./components/Navbar.jsx"; 
import HomePage from "./pages/HomePage.jsx";
import ProjectsPage from "./pages/ProjectsPage.jsx";
import BlogPage from "./pages/BlogPage.jsx";
import NotFoundPage from "./pages/NotFoundPage.jsx";
import ProjectDetailPage from "./pages/ProjectDetailPage.jsx";
import BlogDetailPage from "./pages/BlogDetailPage.jsx";
import LoginPage from "./pages/LoginPage.jsx";
import RegisterPage from "./pages/RegisterPage.jsx";
import { useAuth } from "./hooks/useAuth";
import StatusMessage from "./components/StatusMessage.jsx"
import ProjectFormPage from "./pages/ProjectFormPage.jsx";
import BlogpostFormPage from "./pages/BlogpostFormPage.jsx";
 
function App() {

  const { laden, authFout } = useAuth();

    return (
        <>
            <Navbar />
 
            <main className="content">
              {laden && (
                  <StatusMessage
                      bericht="Aanmeldstatus wordt gecontroleerd..."
                      type="info"
                  />
              )}
               
              {authFout && (
                  <StatusMessage
                      bericht={authFout}
                      type="error"
                  />
              )}
                <Routes>
                    <Route path="/" element={<HomePage />} />
 
                    <Route
                        path="/projecten"
                        element={<ProjectsPage />}
                    />

                    <Route
                        path="/projecten/:id"
                        element={<ProjectDetailPage />}
                    />

                    <Route
                        path="/projecten/nieuw"
                        element={<ProjectFormPage />}
                    />

                    <Route
                        path="/projecten/:id/bewerken"
                        element={<ProjectFormPage />}
                    />

                    <Route
                        path="/blog"
                        element={<BlogPage />}
                    />

                    <Route
                        path="/blog/:id"
                        element={<BlogDetailPage />}
                    />  

                    <Route
                        path="/blog/nieuw"
                        element={<BlogpostFormPage />}
                    />

                    <Route
                        path="/blog/:id/bewerken"
                        element={<BlogpostFormPage />}
                    />

                    <Route
                        path="/login"
                        element={<LoginPage />}
                    />

                    <Route
                        path="/registreren"
                        element={<RegisterPage />}
                    />

                    <Route
                        path="*"
                        element={<NotFoundPage />}
                    />
                </Routes>
            </main>
 
            <footer className="site-footer">
                <p>© 2026 Owen de Brabander</p>
            </footer>
        </>
    );
}
 
export default App;