import { useEffect, useState } from "react";
import { Link, useParams } from "react-router";
import { getBlogpostById } from "../api/blogpostsApi";
 
function BlogDetailPage() {
    const { id } = useParams();
 
    const [blogpost, setBlogpost] = useState(null);
    const [laden, setLaden] = useState(true);
    const [fout, setFout] = useState("");
 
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
                </article>
            )}
 
            <Link className="terug-link" to="/blog">
                Terug naar blog
            </Link>
        </section>
    );
}
 
export default BlogDetailPage;