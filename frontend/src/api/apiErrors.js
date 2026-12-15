export function geefApiFoutmelding(status) {
    if (status === 401) {
        return "Je moet eerst inloggen om deze actie uit te voeren.";
    }
 
    if (status === 403) {
        return "Je bent ingelogd, maar hebt geen toestemming. Alleen Editor en Admin mogen deze actie uitvoeren.";
    }
 
    if (status === 404) {
        return "Het gevraagde onderdeel bestaat niet.";
    }
 
    if (status === 400) {
        return "De ingevoerde gegevens zijn niet geldig.";
    }
 
    return "Er is iets misgegaan bij het verwerken van je verzoek.";
}