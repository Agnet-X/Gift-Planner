namespace GiftPlanner.Models
{
    public class Occasion
    {
        public int      Id         { get; set; }
        public int      PersonId   { get; set; }
        public string   PersonName { get; set; } = string.Empty;
        public string   Title      { get; set; } = string.Empty;
        public string   Type       { get; set; } = string.Empty;
        public DateTime Date       { get; set; }
        public decimal? Budget     { get; set; }
        public string?  Notes      { get; set; }
        public DateTime CreatedAt  { get; set; }
        public override string ToString() => $"{Title} — {PersonName} ({Date:dd MMM yyyy})";
    }
}
