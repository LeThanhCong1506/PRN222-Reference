using Repository.Entities;

public class PaintingResponse
{
    public List<PantherProfile>? Profiles { get; set; }
    public int TotalPages { get; set; }
    public int PageIndex { get; set; }
}