import { useEffect, useState } from "react";
import { Link, useNavigate, useParams } from "react-router";
 
import BlogpostForm from "../components/BlogpostForm.jsx";
import StatusMessage from "../components/StatusMessage.jsx";
import { useAuth } from "../hooks/useAuth";
 
import {
    getBlogpostById,
    createBlogpost,
    updateBlogpost
} from "../api/blogpostsApi";
 
function BlogpostFormPage() {
    const { id } = useParams();
    const navigate = useNavigate();
 
    const { magBeheren, laden: authLaden } = useAuth();
 
    const isBewerken = id !== undefined;
 
    const [blogpost, setBlogpost] = useState(null);
    const [laden, setLaden] = useState(isBewerken);
    const [fout, setFout] = useState("");
 
    useEffect(() => {
        if (!isBewerken || !magBeheren) {
            return;
        }
 
        const controller = new AbortController();
 
        async function laadBlogpost() {
            setLaden(true);
            setFout("");
 
            try {
                const gegevens = await getBlogpostById(
                    id,
                    controller.signal
                );
 
                if (!controller.signal.aborted) {
                    setBlogpost(gegevens);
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
 
        laadBlogpost();
 
        return () => controller.abort();
    }, [id, isBewerken, magBeheren]);
 
    async function handleSave(gegevens) {
        if (isBewerken) {
            await updateBlogpost(id, gegevens);
        } else {
            await createBlogpost(gegevens);
        }
 
        navigate("/blog", {
            state: {
                melding: isBewerken
                    ? "Blogpost succesvol gewijzigd."
                    : "Blogpost succesvol toegevoegd."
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
                    Alleen Editor en Admin mogen blogposts beheren.
                </p>
 
                <Link to="/blog">Terug naar blog</Link>
            </section>
        );
    }
 
    return (
        <section className="content-box">
            <h1>
                {isBewerken
                    ? "Blogpost wijzigen"
                    : "Nieuwe blogpost toevoegen"}
            </h1>
 
            {laden && (
                <p role="status">Blogpost wordt geladen...</p>
            )}
 
            <StatusMessage bericht={fout} type="error" />
 
            {!laden && isBewerken && blogpost === null && !fout && (
                <p>Deze blogpost bestaat niet.</p>
            )}
 
            {!laden && (!isBewerken || blogpost) && (
                <BlogpostForm
                    key={id ?? "nieuw"}
                    blogpost={blogpost}
                    onSave={handleSave}
                />
            )}
 
            <Link className="terug-link" to="/blog">
                Terug naar blog
            </Link>
        </section>
    );
}
 
export default BlogpostFormPage;