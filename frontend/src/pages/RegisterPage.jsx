import { useState } from "react";
import { Link, useNavigate } from "react-router";
 
import { registreer } from "../api/authApi";
 
function RegisterPage() {
    const navigate = useNavigate();
 
    const [email, setEmail] = useState("");
    const [password, setPassword] = useState("");
    const [fout, setFout] = useState("");
    const [bezig, setBezig] = useState(false);
 
    async function handleSubmit(event) {
        event.preventDefault();
 
        setFout("");
        setBezig(true);
 
        try {
            await registreer(email, password);
 
            navigate("/login", {
                state: {
                    melding:
                        "Registratie gelukt! Je kunt nu inloggen."
                }
            });
        } catch (error) {
            setFout(error.message);
        } finally {
            setBezig(false);
        }
    }
 
    return (
        <section className="content-box">
            <h1>Registreren</h1>
 
            <p>
                Maak een account aan om in te loggen.
                Nieuwe accounts krijgen automatisch de rol Gast.
            </p>
 
            <form className="auth-form" onSubmit={handleSubmit}>
                <div className="form-group">
                    <label htmlFor="register-email">
                        E-mailadres
                    </label>
 
                    <input
                        id="register-email"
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
                    <label htmlFor="register-password">
                        Wachtwoord
                    </label>
 
                    <input
                        id="register-password"
                        type="password"
                        autoComplete="new-password"
                        minLength={8}
                        value={password}
                        onChange={(event) =>
                            setPassword(event.target.value)
                        }
                        required
                    />
 
                    <small>
                        Minimaal 8 tekens, met een hoofdletter,
                        kleine letter, cijfer en speciaal teken.
                    </small>
                </div>
 
                <button type="submit" disabled={bezig}>
                    {bezig ? "Registreren..." : "Registreren"}
                </button>
 
                {fout && (
                    <p role="alert">{fout}</p>
                )}
            </form>
 
            <p>
                Heb je al een account?{" "}
                <Link to="/login">Log dan in.</Link>
            </p>
        </section>
    );
}
 
export default RegisterPage;