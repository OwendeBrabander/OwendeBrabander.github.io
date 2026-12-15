import { useEffect, useState } from "react";
import { Link, useNavigate, useParams } from "react-router";
 
import ProjectForm from "../components/ProjectForm.jsx";
import StatusMessage from "../components/StatusMessage.jsx";
import { useAuth } from "../hooks/useAuth";
 
import {
    getProjectById,
    createProject,
    updateProject
} from "../api/projectsApi";
 
function ProjectFormPage() {
    const { id } = useParams();
    const navigate = useNavigate();
 
    const { magBeheren, laden: authLaden } = useAuth();
 
    const isBewerken = id !== undefined;
 
    const [project, setProject] = useState(null);
    const [laden, setLaden] = useState(isBewerken);
    const [fout, setFout] = useState("");
 
    useEffect(() => {
        if (!isBewerken || !magBeheren) {
            return;
        }
 
        const controller = new AbortController();
 
        async function laadProject() {
            setLaden(true);
            setFout("");
 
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
 
        return () => controller.abort();
    }, [id, isBewerken, magBeheren]);
 
    async function handleSave(gegevens) {
        if (isBewerken) {
            await updateProject(id, gegevens);
        } else {
            await createProject(gegevens);
        }
 
        navigate("/projecten", {
            state: {
                melding: isBewerken
                    ? "Project succesvol gewijzigd."
                    : "Project succesvol toegevoegd."
            }
        });
    }
 
    if (authLaden) {
        return <p role="status">Rechten worden gecontroleerd...</p>;
    }
 
    if (!magBeheren) {
        return (
            <section className="content-box">
                <h1>Geen toegang</h1>
 
                <p>
                    Alleen Editor en Admin mogen projecten beheren.
                </p>
 
                <Link to="/projecten">
                    Terug naar projecten
                </Link>
            </section>
        );
    }
 
    return (
        <section className="content-box">
            <h1>
                {isBewerken
                    ? "Project wijzigen"
                    : "Nieuw project toevoegen"}
            </h1>
 
            {laden && (
                <p role="status">Project wordt geladen...</p>
            )}
 
            <StatusMessage bericht={fout} type="error" />
 
            {!laden && isBewerken && project === null && !fout && (
                <p>Dit project bestaat niet.</p>
            )}
 
            {!laden && (!isBewerken || project) && (
                <ProjectForm
                    key={id ?? "nieuw"}
                    project={project}
                    onSave={handleSave}
                />
            )}
 
            <Link className="terug-link" to="/projecten">
                Terug naar projecten
            </Link>
        </section>
    );
}
 
export default ProjectFormPage;