import { NavLink } from "react-router";
 
function Navbar() {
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
                </ul>
            </nav>
        </header>
    );
}
 
export default Navbar;