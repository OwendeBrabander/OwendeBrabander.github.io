import { geefApiFoutmelding } from "./apiErrors";
 
export async function apiRequest(url, options = {}) {
    let response;
 
    try {
        response = await fetch(url, {
            credentials: "include",
            ...options
        });
    } catch {
        throw new Error(
            "De server is niet bereikbaar. Probeer het later opnieuw."
        );
    }
 
    if (!response.ok) {
        if (response.status === 400) {
            const gegevens = await response.json().catch(() => null);
 
            const fouten = gegevens?.errors;
 
            if (fouten && typeof fouten === "object") {
                const meldingen = Object.values(fouten)
                    .flatMap((waarde) =>
                        Array.isArray(waarde) ? waarde : [waarde]
                    );
 
                if (meldingen.length > 0) {
                    throw new Error(meldingen.join(" "));
                }
            }
 
            throw new Error(
                gegevens?.message ?? geefApiFoutmelding(400)
            );
        }
 
        throw new Error(
            geefApiFoutmelding(response.status)
        );
    }
 
    if (response.status === 204) {
        return null;
    }
 
    return await response.json();
}