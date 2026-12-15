import { useState } from "react";
import { Link, useLocation, useNavigate } from "react-router";
 
import { useAuth } from "../hooks/useAuth";
 
function LoginPage() {
    const navigate = useNavigate();
    const location = useLocation();
 
    const { logIn } = useAuth();
 
    const [email, setEmail] = useState("");
    const [password, setPassword] = useState("");
    const [fout, setFout] = useState("");
    const [bezig, setBezig] = useState(false);
 
    async function handleSubmit(event) {
        event.preventDefault();
 
        setFout("");
        setBezig(true);
 
        try {
            await logIn(email, password);
 
            setPassword("");
            navigate("/");
        } catch (error) {
            setFout(error.message);
        } finally {
            setBezig(false);
        }
    }
 
    return (
        <section className="content-box">
            <h1>Inloggen</h1>
 
            {location.state?.melding && (
                <p role="status">
                    {location.state.melding}
                </p>
            )}
 
            <form className="auth-form" onSubmit={handleSubmit}>
                <div className="form-group">
                    <label htmlFor="login-email">
                        E-mailadres
                    </label>
 
                    <input
                        id="login-email"
                        type="email"
                        autoComplete="email"
                        value={email}
                        onChange={(event) =>
                            setEmail(event.target.value)
                        }
                        required
                    />
                </div>
 
                <div className="form-group">
                    <label htmlFor="login-password">
                        Wachtwoord
                    </label>
 
                    <input
                        id="login-password"
                        type="password"
                        autoComplete="current-password"
                        value={password}
                        onChange={(event) =>
                            setPassword(event.target.value)
                        }
                        required
                    />
                </div>
 
                <button type="submit" disabled={bezig}>
                    {bezig ? "Inloggen..." : "Inloggen"}
                </button>
 
                {fout && (
                    <p role="alert">{fout}</p>
                )}
            </form>
 
            <p>
                Nog geen account?{" "}
                <Link to="/registreren">Registreer hier.</Link>
            </p>
        </section>
    );
}
 
export default LoginPage;