import { Routes, Route } from "react-router";
 
import Navbar from "./components/Navbar.jsx";
 
import HomePage from "./pages/HomePage.jsx";
import ProjectsPage from "./pages/ProjectsPage.jsx";
import BlogPage from "./pages/BlogPage.jsx";
import NotFoundPage from "./pages/NotFoundPage.jsx";
 
function App() {
    return (
        <>
            <Navbar />
 
            <main className="content">
                <Routes>
                    <Route path="/" element={<HomePage />} />
 
                    <Route
                        path="/projecten"
                        element={<ProjectsPage />}
                    />
 
                    <Route
                        path="/blog"
                        element={<BlogPage />}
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