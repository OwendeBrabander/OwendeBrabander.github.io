import { Link } from "react-router";
 
function NotFoundPage() {
    return (
        <section className="content-box">
            <h1>404 - Pagina niet gevonden</h1>
 
            <p>
                Deze pagina bestaat niet.
            </p>
 
            <Link to="/">
                Terug naar de homepage
            </Link>
        </section>
    );
}
 
export default NotFoundPage;