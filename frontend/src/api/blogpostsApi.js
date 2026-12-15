import { apiRequest } from "./apiRequest";

export async function getBlogposts(signal) {
    const response = await fetch("/api/blogposts", {
        signal
    });
 
    if (!response.ok) {
        throw new Error("Blogposts konden niet worden opgehaald.");
    }
 
    return await response.json();
}
 
export async function getBlogpostById(id, signal) {
    const response = await fetch(`/api/blogposts/${id}`, {
        signal
    });
 
    if (response.status === 404) {
        return null;
    }
 
    if (!response.ok) {
        throw new Error("De blogpost kon niet worden opgehaald.");
    }
 
    return await response.json();
}

export async function createBlogpost(blogpost) {
    return await apiRequest("/api/blogposts", {
        method: "POST",
 
        headers: {
            "Content-Type": "application/json"
        },
 
        body: JSON.stringify(blogpost)
    });
}
 
export async function updateBlogpost(id, blogpost) {
    return await apiRequest(`/api/blogposts/${id}`, {
        method: "PUT",
 
        headers: {
            "Content-Type": "application/json"
        },
 
        body: JSON.stringify(blogpost)
    });
}
 
export async function deleteBlogpost(id) {
    return await apiRequest(`/api/blogposts/${id}`, {
        method: "DELETE"
    });
}