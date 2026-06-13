namespace GiftPlanner.Models
{
    public class Gift
    {
        public int      Id          { get; set; }
        public string   Name        { get; set; } = string.Empty;
        public string   Category    { get; set; } = string.Empty;
        public decimal  Price       { get; set; }
        public string?  Description { get; set; }
        public string?  Link        { get; set; }
        public DateTime CreatedAt   { get; set; }
        public override string ToString() => $"{Name} (${Price:F2})";
    }
}
