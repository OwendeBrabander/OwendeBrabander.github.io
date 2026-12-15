import { useEffect, useState } from "react";
import { Link } from "react-router";
import { getBlogposts } from "../api/blogpostsApi";
import { useAuth } from "../hooks/useAuth";
import { useLocation } from "react-router";
 
function BlogPage() {
    const [blogposts, setBlogposts] = useState([]);
    const [laden, setLaden] = useState(true);
    const [fout, setFout] = useState("");
    const { magBeheren } = useAuth();
    const location = useLocation();
 
    useEffect(() => {
        const controller = new AbortController();
 
        async function laadBlogposts() {
            try {
                setLaden(true);
                setFout("");
 
                const gegevens = await getBlogposts(controller.signal);
 
                if (!controller.signal.aborted) {
                    setBlogposts(gegevens);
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
 
        laadBlogposts();
 
        return () => controller.abort();
    }, []);
 
    return (
        <section className="content-box">
            <h1>Mijn blog</h1>

            {location.state?.melding && (
                <p role="status" className="status-message success">
                    {location.state.melding}
                </p>
            )}

            {magBeheren && (
                <Link className="beheer-knop" to="/blog/nieuw">
                    Blogpost toevoegen
                </Link>
            )}
 
            {laden && (
                <p role="status">Blogposts worden geladen...</p>
            )}
 
            {!laden && fout && (
                <p role="alert">{fout}</p>
            )}
 
            {!laden && !fout && blogposts.length === 0 && (
                <p>Er zijn momenteel nog geen blogposts.</p>
            )}
 
            {!laden && !fout && blogposts.length > 0 && (
                <div className="blog-lijst">
                    {blogposts.map((blogpost) => (
                        <article
                            className="blog-kaart"
                            key={blogpost.id}
                        >
                            <h2>
                                <Link to={`/blog/${blogpost.id}`}>
                                    {blogpost.titel}
                                </Link>
                            </h2>
 
                            <p>
                                <strong>Gepubliceerd:</strong>{" "}
                                {new Date(
                                    blogpost.publicatiedatum
                                ).toLocaleDateString("nl-NL")}
                            </p>
                        </article>
                    ))}
                </div>
            )}
        </section>
    );
}
 
export default BlogPage;