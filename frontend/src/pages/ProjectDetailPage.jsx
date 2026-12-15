import { useEffect, useState } from "react";
import { Link, useParams } from "react-router";
 
import { getProjectById } from "../api/projectsApi";
 
function ProjectDetailPage() {
    const { id } = useParams();
 
    const [project, setProject] = useState(null);
    const [laden, setLaden] = useState(true);
    const [fout, setFout] = useState("");
 
    useEffect(() => {
    const controller = new AbortController();

    async function laadProject() {
        setLaden(true);
        setFout("");
        setProject(null);

        try {
            const gegevens = await getProjectById(
                id,
                controller.signal
            );

            if (!controller.signal.aborted) {
                setProject(gegevens);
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

    laadProject();

    return () => {
        controller.abort();
    };
}, [id]);

    return (
        <section className="content-box">
            <h1>Projectdetails</h1>
     
            {laden && (
                <p role="status">
                    Project wordt geladen...
                </p>
            )}
     
            {!laden && fout && (
                <p role="alert">
                    {fout}
                </p>
            )}
     
            {!laden && !fout && project === null && (
                <p role="status">
                    Dit project bestaat niet.
                </p>
            )}
     
            {!laden && !fout && project && (
                <article className="project-kaart">
                    <h2>{project.titel}</h2>
     
                    <p>{project.beschrijving}</p>
     
                    <p>
                        <strong>Categorie:</strong>{" "}
                        {project.categorie}
                    </p>
     
                    <p>
                        <strong>Datum:</strong>{" "}
                        {new Date(project.datum).toLocaleDateString("nl-NL")}
                    </p>
     
                    {project.gitHubUrl && (
                        <p>
                            <a
                                href={project.gitHubUrl}
                                target="_blank"
                                rel="noopener noreferrer"
                            >
                                Bekijk op GitHub
                            </a>
                        </p>
                    )}
                </article>
            )}
     
            <Link className="terug-link" to="/projecten">
                Terug naar projecten
            </Link>
        </section>
    );
}
 
export default ProjectDetailPage;