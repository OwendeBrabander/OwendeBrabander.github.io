import { useEffect, useState } from "react";
import { Link,useNavigate, useParams } from "react-router";
import { getBlogpostById } from "../api/blogpostsApi";
import { useAuth } from "../hooks/useAuth";
import { deleteBlogpost } from "../api/blogpostsApi";
import StatusMessage from "../components/StatusMessage.jsx";
 
function BlogDetailPage() {
    const { id } = useParams();
    const [blogpost, setBlogpost] = useState(null);
    const [laden, setLaden] = useState(true);
    const [fout, setFout] = useState("");
    const { magBeheren } = useAuth();
    const navigate = useNavigate();
     
    const [verwijderen, setVerwijderen] = useState(false);
    const [verwijderFout, setVerwijderFout] = useState("");
 
    useEffect(() => {
        const controller = new AbortController();
 
        async function laadBlogpost() {
            setLaden(true);
            setFout("");
            setBlogpost(null);
 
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
    }, [id]);
 
    async function handleDelete() {
    const bevestigd = window.confirm(
        "Weet je zeker dat je deze blogpost wilt verwijderen?"
    );

    if (!bevestigd) {
        return;
    }

    setVerwijderen(true);
    setVerwijderFout("");

    try {
        await deleteBlogpost(blogpost.id);

        navigate("/blog", {
            state: {
                melding: "Blogpost succesvol verwijderd."
            }
        });
    } catch (error) {
        setVerwijderFout(error.message);
    } finally {
        setVerwijderen(false);
    }
}

    return (
        <section className="content-box">
            <h1>Blogdetails</h1>
 
            {laden && (
                <p role="status">Blogpost wordt geladen...</p>
            )}
 
            {!laden && fout && (
                <p role="alert">{fout}</p>
            )}
 
            {!laden && !fout && blogpost === null && (
                <p>Deze blogpost bestaat niet.</p>
            )}
 
            {!laden && !fout && blogpost && (
                <article className="blog-kaart">
                    <h2>{blogpost.titel}</h2>
 
                    <p>
                        <strong>Gepubliceerd:</strong>{" "}
                        {new Date(
                            blogpost.publicatiedatum
                        ).toLocaleDateString("nl-NL")}
                    </p>
 
                    <p>{blogpost.inhoud}</p>

                    {magBeheren && (
                    <div>
                        <Link
                            className="beheer-knop"
                            to={`/blog/${blogpost.id}/bewerken`}
                    >
                        Blogpost wijzigen
                    </Link>

                    <button
                        type="button"
                        className="verwijder-knop"
                        onClick={handleDelete}
                        disabled={verwijderen}
                    >
                        {verwijderen
                            ? "Verwijderen..."
                            : "Blogpost verwijderen"}
                    </button>
                </div>
            )}
            <StatusMessage
                bericht={verwijderFout}
                type="error"
            />

                </article>
            )}
 
            <Link className="terug-link" to="/blog">
                Terug naar blog
            </Link>
        </section>
    );
}
 
export default BlogDetailPage;