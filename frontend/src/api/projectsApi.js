export async function getProjects(signal) {
    const response = await fetch("/api/projects", {
        signal: signal,
    });
 
    if (!response.ok) {
        throw new Error("Projecten konden niet worden opgehaald.");
    }
 
    const projecten = await response.json();
 
    return projecten;
}