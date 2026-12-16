import { getCsrfToken } from "./csrfApi";

async function csrfHeaders() {
    const token = await getCsrfToken();
 
    return {
        "X-CSRF-TOKEN": token
    };
}

async function verwerkResponse(response) {
    if (response.ok) {
        return await response.json();
    }
 
    if (response.status === 401) {
        throw new Error(
            "Je bent niet ingelogd of je sessie is verlopen."
        );
    }
 
    if (response.status === 403) {
        throw new Error(
            "Je hebt geen toestemming voor deze actie."
        );
    }
 
    if (response.status === 409) {
        throw new Error(
            "Er bestaat al een account met dit e-mailadres."
        );
    }
 
    if (response.status === 400) {
        const gegevens = await response.json();
 
        const meldingen = [];
 
        if (gegevens.errors) {
            if (Array.isArray(gegevens.errors)) {
                for (const fout of gegevens.errors) {
                    meldingen.push(fout.description ?? String(fout));
                }
            } else {
                for (const fouten of Object.values(gegevens.errors)) {
                    meldingen.push(...fouten);
                }
            }
        }
 
        throw new Error(
            meldingen.join(" ") || "Controleer de ingevulde gegevens."
        );
    }
 
    throw new Error("Er is iets misgegaan. Probeer het opnieuw.");
}
 
export async function registreer(email, password) {
    const csrf = await csrfHeaders();
    const response = await fetch("/api/auth/register", {
        method: "POST",
 
        headers: {
            "Content-Type": "application/json",
            ...csrf
        },
 
        credentials: "include",
 
        body: JSON.stringify({
            email,
            password
        })
    });
 
    return await verwerkResponse(response);
}
 
export async function login(email, password) {
    const csrf = await csrfHeaders();
    const response = await fetch("/api/auth/login", {
        method: "POST",
 
        headers: {
            "Content-Type": "application/json",
            ...csrf
        },
 
        credentials: "include",
 
        body: JSON.stringify({
            email,
            password
        })
    });
 
    return await verwerkResponse(response);
}
 
export async function haalHuidigeGebruikerOp() {
    const response = await fetch("/api/auth/me", {
        credentials: "include"
    });
 
    if (response.status === 401) {
        return null;
    }
 
    return await verwerkResponse(response);
}
 
export async function logout() {
    const csrf = await csrfHeaders();
    const response = await fetch("/api/auth/logout", {
        method: "POST",
        credentials: "include",
        headers: {
            ...csrf
        }
    });
 
    return await verwerkResponse(response);
}