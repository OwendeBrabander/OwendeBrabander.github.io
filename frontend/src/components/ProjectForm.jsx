import { useState } from "react";
import StatusMessage from "./StatusMessage.jsx";
 
function ProjectForm({ project = null, onSave }) {
    const [titel, setTitel] = useState(project?.titel ?? "");
    const [beschrijving, setBeschrijving] = useState(
        project?.beschrijving ?? ""
    );
    const [categorie, setCategorie] = useState(
        project?.categorie ?? ""
    );
    const [gitHubUrl, setGitHubUrl] = useState(
        project?.gitHubUrl ?? ""
    );
    const [datum, setDatum] = useState(
        project?.datum?.slice(0, 10) ??
        new Date().toLocaleDateString("en-CA")
    );
 
    const [bezig, setBezig] = useState(false);
    const [fout, setFout] = useState("");
 
    async function handleSubmit(event) {
        event.preventDefault();
 
        setFout("");
 
        if (titel.trim().length < 2) {
            setFout("De titel moet minimaal 2 tekens bevatten.");
            return;
        }
 
        if (beschrijving.trim().length < 10) {
            setFout(
                "De beschrijving moet minimaal 10 tekens bevatten."
            );
            return;
        }
 
        if (categorie.trim().length < 2) {
            setFout("Vul een geldige categorie in.");
            return;
        }
 
        if (!datum) {
            setFout("Kies een datum.");
            return;
        }
 
        const gegevens = {
            titel: titel.trim(),
            beschrijving: beschrijving.trim(),
            categorie: categorie.trim(),
            gitHubUrl: gitHubUrl.trim() || null,
            datum
        };
 
        setBezig(true);
 
        try {
            await onSave(gegevens);
        } catch (error) {
            setFout(error.message);
        } finally {
            setBezig(false);
        }
    }
 
    return (
        <form className="beheer-form" onSubmit={handleSubmit}>
            <div className="form-group">
                <label htmlFor="project-titel">Titel</label>
 
                <input
                    id="project-titel"
                    value={titel}
                    onChange={(event) =>
                        setTitel(event.target.value)
                    }
                    required
                    minLength={2}
                    maxLength={100}
                />
            </div>
 
            <div className="form-group">
                <label htmlFor="project-beschrijving">
                    Beschrijving
                </label>
 
                <textarea
                    id="project-beschrijving"
                    value={beschrijving}
                    onChange={(event) =>
                        setBeschrijving(event.target.value)
                    }
                    required
                    minLength={10}
                    maxLength={1000}
                />
            </div>
 
            <div className="form-group">
                <label htmlFor="project-categorie">
                    Categorie
                </label>
 
                <input
                    id="project-categorie"
                    value={categorie}
                    onChange={(event) =>
                        setCategorie(event.target.value)
                    }
                    required
                    minLength={2}
                    maxLength={50}
                />
            </div>
 
            <div className="form-group">
                <label htmlFor="project-github">
                    GitHub-link (optioneel)
                </label>
 
                <input
                    id="project-github"
                    type="url"
                    value={gitHubUrl}
                    onChange={(event) =>
                        setGitHubUrl(event.target.value)
                    }
                />
            </div>
 
            <div className="form-group">
                <label htmlFor="project-datum">Datum</label>
 
                <input
                    id="project-datum"
                    type="date"
                    value={datum}
                    onChange={(event) =>
                        setDatum(event.target.value)
                    }
                    required
                />
            </div>
 
            <button type="submit" disabled={bezig}>
                {bezig ? "Opslaan..." : "Project opslaan"}
            </button>
 
            <StatusMessage
                bericht={fout}
                type="error"
            />
        </form>
    );
}
 
export default ProjectForm;