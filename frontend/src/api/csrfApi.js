export async function getCsrfToken() {
    const response = await fetch("/api/auth/csrf", {
        method: "GET",
        credentials: "include",
        cache: "no-store"
    });
 
    if (!response.ok) {
        throw new Error(
            "Het beveiligingstoken kon niet worden opgehaald."
        );
    }
 
    const gegevens = await response.json();
 
    if (!gegevens.token) {
        throw new Error(
            "De server heeft geen beveiligingstoken teruggegeven."
        );
    }
 
    return gegevens.token;
}