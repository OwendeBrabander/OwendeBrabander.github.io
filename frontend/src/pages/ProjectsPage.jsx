import { useEffect, useState } from "react";
import { getProjects } from "../api/projectsApi";
import { useAuth } from "../hooks/useAuth";
import { Link, useLocation } from "react-router";
 
function ProjectsPage() {
    const [projecten, setProjecten] = useState([]);
    const [laden, setLaden] = useState(true);
    const [fout, setFout] = useState("");
    const [gekozenCategorie, setGekozenCategorie] = useState("Alles");
    const {magBeheren } = useAuth();
    const location = useLocation();
    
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


        const categorieen = [
            "Alles",
            ...new Set(projecten.map((project) => project.categorie))
        ];

        const gefilterdeProjecten =
    gekozenCategorie === "Alles"
        ? projecten
        : projecten.filter(
            (project) => project.categorie === gekozenCategorie
        );
 
        

 
    return (
        <section className="content-box">
            <h1>Mijn projecten</h1>
            {magBeheren && (
                <Link
                    className="beheer-knop"
                    to="/projecten/nieuw"
                >
                    Project toevoegen
                </Link>
            )}
          {magBeheren && (
              <p className="beheer-info">
                  Je hebt beheerrechten voor projecten.
              </p>
          )}  
          {location.state?.melding && (
                <p role="status" className="status-message success">
                    {location.state.melding}
                </p>
            )}
            <div className="filter-container">
                <label htmlFor="categorie-filter">
                    Filter op categorie:
                </label>
             
                <select
                    id="categorie-filter"
                    value={gekozenCategorie}
                    onChange={(event) =>
                        setGekozenCategorie(event.target.value)
                    }
                >
                    {categorieen.map((categorie) => (
                        <option key={categorie} value={categorie}>
                            {categorie}
                        </option>
                    ))}
                </select>
            </div>
 
            {laden && (
                <p role="status">Projecten worden geladen...</p>
            )}
 
            {!laden && fout && (
                <p role="alert">{fout}</p>
            )}
 
            {!laden && !fout && projecten.length === 0 && (
                <p>Er zijn momenteel nog geen projecten.</p>
            )}

            {!laden && !fout &&
                projecten.length > 0 &&
                gefilterdeProjecten.length === 0 && (
                    <p role="status">
                        Geen projecten gevonden binnen deze categorie.
                    </p>
)}
 
            {!laden && !fout && gefilterdeProjecten.length > 0 && (
                <div className="projecten-lijst">
                    {gefilterdeProjecten.map((project) => (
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