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