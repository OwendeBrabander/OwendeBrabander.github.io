import { NavLink } from "react-router";
import { useAuth } from "../hooks/useAuth";
import { useState } from "react";
import StatusMessage from "./StatusMessage.jsx";
 
function Navbar() {

    const { gebruiker, laden, logUit, rollen } = useAuth();
    const [uitlogMelding, setUitlogMelding] = useState("");
    const [uitloggen, setUitloggen] = useState(false);
    const [uitlogType, setUitlogType] = useState("success");

    async function handleLogout() {
    setUitloggen(true);
    setUitlogMelding("");

    try {
        await logUit();

        setUitlogType("success");
        setUitlogMelding("Je bent succesvol uitgelogd.");
    } catch (error) {
        setUitlogType("error");
        setUitlogMelding(error.message);
    } finally {
        setUitloggen(false);
    }
}

    return (
        <header className="site-header">
            <nav aria-label="Hoofdnavigatie">
                <ul className="nav-list">
                    <li>
                        <NavLink to="/">
                            Wie ben ik?
                        </NavLink>
                    </li>
 
                    <li>
                        <NavLink to="/projecten">
                            Projecten
                        </NavLink>
                    </li>
 
                    <li>
                        <NavLink to="/blog">
                            Blog
                        </NavLink>
                    </li>

            {!laden && !gebruiker && (
                <>
                    <li>
                        <NavLink to="/registreren">
                            Registreren
                        </NavLink>
                    </li>
             
                    <li>
                        <NavLink to="/login">
                            Inloggen
                        </NavLink>
                    </li>
                </>
            )}

            {!laden && gebruiker && (
    <>
        <li>
            <span className="nav-gebruiker">
                {gebruiker.email}

                <small className="nav-rollen">
                    Rollen: {rollen.join(", ")}
                </small>
            </span>
        </li>

        <li>
            <button
                type="button"
                className="nav-logout"
                onClick={handleLogout}
                disabled={uitloggen}
            >
                {uitloggen ? "Uitloggen..." : "Uitloggen"}
            </button>
        </li>
    </>
)}
                </ul>
            </nav>
            <StatusMessage
                bericht={uitlogMelding}
                type="success"
            />
        </header>
    );
}
 
export default Navbar;