import { useState } from "react";
import StatusMessage from "./StatusMessage.jsx";
 
function BlogpostForm({ blogpost = null, onSave }) {
    const [titel, setTitel] = useState(blogpost?.titel ?? "");
    const [inhoud, setInhoud] = useState(blogpost?.inhoud ?? "");
    const [publicatiedatum, setPublicatiedatum] = useState(
        blogpost?.publicatiedatum?.slice(0, 10) ??
        new Date().toLocaleDateString("en-CA")
    );
 
    const [bezig, setBezig] = useState(false);
    const [fout, setFout] = useState("");
 
    async function handleSubmit(event) {
        event.preventDefault();
 
        if (titel.trim().length < 2) {
            setFout("De titel moet minimaal 2 tekens bevatten.");
            return;
        }
 
        if (inhoud.trim().length < 10) {
            setFout("De inhoud moet minimaal 10 tekens bevatten.");
            return;
        }
 
        if (!publicatiedatum) {
            setFout("Kies een publicatiedatum.");
            return;
        }
 
        setFout("");
        setBezig(true);
 
        try {
            await onSave({
                titel: titel.trim(),
                inhoud: inhoud.trim(),
                publicatiedatum
            });
        } catch (error) {
            setFout(error.message);
        } finally {
            setBezig(false);
        }
    }
 
    return (
        <form className="beheer-form" onSubmit={handleSubmit}>
            <div className="form-group">
                <label htmlFor="blog-titel">Titel</label>
 
                <input
                    id="blog-titel"
                    value={titel}
                    onChange={(event) =>
                        setTitel(event.target.value)
                    }
                    required
                    minLength={2}
                    maxLength={150}
                />
            </div>
 
            <div className="form-group">
                <label htmlFor="blog-inhoud">Inhoud</label>
 
                <textarea
                    id="blog-inhoud"
                    value={inhoud}
                    onChange={(event) =>
                        setInhoud(event.target.value)
                    }
                    required
                    minLength={10}
                    maxLength={10000}
                />
            </div>
 
            <div className="form-group">
                <label htmlFor="blog-datum">
                    Publicatiedatum
                </label>
 
                <input
                    id="blog-datum"
                    type="date"
                    value={publicatiedatum}
                    onChange={(event) =>
                        setPublicatiedatum(event.target.value)
                    }
                    required
                />
            </div>
 
            <button type="submit" disabled={bezig}>
                {bezig ? "Opslaan..." : "Blogpost opslaan"}
            </button>
 
            <StatusMessage bericht={fout} type="error" />
        </form>
    );
}
 
export default BlogpostForm;