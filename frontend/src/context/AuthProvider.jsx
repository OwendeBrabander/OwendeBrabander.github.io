import { useEffect, useState } from "react";
 
import { AuthContext } from "./AuthContext";
 
import {
    haalHuidigeGebruikerOp,
    login as loginApi,
    logout as logoutApi
} from "../api/authApi";
 
function AuthProvider({ children }) {
    const [gebruiker, setGebruiker] = useState(null);
    const [laden, setLaden] = useState(true);
    const [authFout, setAuthFout] = useState("");
 
    useEffect(() => {
        let actief = true;
 
        async function controleerLogin() {
            try {
                const gegevens = await haalHuidigeGebruikerOp();
             
                if (actief) {
                    setGebruiker(gegevens);
                    setAuthFout("");
                }
            } catch (error) {
                console.error(error);
             
                if (actief) {
                    setGebruiker(null);
                    setAuthFout(
                        "De aanmeldstatus kon niet worden gecontroleerd."
                    );
                }
            } finally {
                if (actief) {
                    setLaden(false);
                }
            }
        }
 
        controleerLogin();
 
        return () => {
            actief = false;
        };
    }, []);
 
    async function logIn(email, password) {
        await loginApi(email, password);
 
        const gegevens = await haalHuidigeGebruikerOp();
 
        setGebruiker(gegevens);
    }
 
    async function logUit() {
        await logoutApi();
 
        setGebruiker(null);
    }
 

        const rollen = gebruiker?.roles ?? [];
         
        const isEditor = rollen.includes("Editor");
        const isAdmin = rollen.includes("Admin");
         
        const magBeheren = isEditor || isAdmin;
 
    return (
        <AuthContext.Provider
            value={{
                gebruiker,
                laden,
                authFout,
                logIn,
                logUit,
                rollen,
                isEditor,
                isAdmin,
                magBeheren
            }}
        >
            {children}
        </AuthContext.Provider>
    );
}
 
export default AuthProvider;