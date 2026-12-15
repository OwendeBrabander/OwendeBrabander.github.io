import { apiRequest } from "./apiRequest";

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

export async function getProjectById(id, signal) {
    const response = await fetch(`/api/projects/${id}`, {
        signal: signal,
    });
 
    if (response.status === 404) {
        return null;
    }
 
    if (!response.ok) {
        throw new Error("Het project kon niet worden opgehaald.");
    }
 
    return await response.json();
}

export async function createProject(project) {
    return await apiRequest("/api/projects", {
        method: "POST",
 
        headers: {
            "Content-Type": "application/json"
        },
 
        body: JSON.stringify(project)
    });
}
 
export async function updateProject(id, project) {
    return await apiRequest(`/api/projects/${id}`, {
        method: "PUT",
 
        headers: {
            "Content-Type": "application/json"
        },
 
        body: JSON.stringify(project)
    });
}
 
export async function deleteProject(id) {
    return await apiRequest(`/api/projects/${id}`, {
        method: "DELETE"
    });
}