import { useEffect, useState } from "react";
import { getProjects } from "../api/projectsApi";
import { Link } from "react-router";
 
function ProjectsPage() {
    const [projecten, setProjecten] = useState([]);
    const [laden, setLaden] = useState(true);
    const [fout, setFout] = useState("");
 
    
    useEffect(() => {
        const controller = new AbortController();
 
        async function laadProjecten() {
            try {
                setLaden(true);
                setFout("");
 
                const gegevens = await getProjects(controller.signal);
 
                if (!controller.signal.aborted) {
                    setProjecten(gegevens);
                }
            } catch (error) {
                if (!controller.signal.aborted) {
                    setFout(error.message);
                }
            } finally {
                if (!controller.signal.aborted) {
                    setLaden(false);
                }
            }
        }
 
        laadProjecten();
 
        return () => {
            controller.abort();
        };
    }, []);
 
    return (
        <section className="content-box">
            <h1>Mijn projecten</h1>
 
            {laden && (
                <p role="status">Projecten worden geladen...</p>
            )}
 
            {!laden && fout && (
                <p role="alert">{fout}</p>
            )}
 
            {!laden && !fout && projecten.length === 0 && (
                <p>Er zijn momenteel nog geen projecten.</p>
            )}
 
            {!laden && !fout && projecten.length > 0 && (
                <div className="projecten-lijst">
                    {projecten.map((project) => (
                        <article
                            className="project-kaart"
                            key={project.id}
                        >
                            <h2><Link to={`/projecten/${project.id}`}>
                                    {project.titel}
                                </Link></h2>
 
                            <p>{project.beschrijving}</p>
 
                            <p>
                                <strong>Categorie:</strong>{" "}
                                {project.categorie}
                            </p>
                        </article>
                    ))}
                </div>
            )}
        </section>
    );
}
 
export default ProjectsPage;