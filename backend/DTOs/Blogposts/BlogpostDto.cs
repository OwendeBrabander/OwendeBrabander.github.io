namespace PortfolioApi.DTOs.Blogposts;
 
public class BlogpostDto
{
    public int Id { get; set; }
 
    public string Titel { get; set; } = string.Empty;
 
    public string Inhoud { get; set; } = string.Empty;
 
    public DateTime Publicatiedatum { get; set; }
}
// gebruikt voor het weergeven van een blogpost, met eigenschappen voor de titel, inhoud en publicatiedatum.