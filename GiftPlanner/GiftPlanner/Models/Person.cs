namespace GiftPlanner.Models
{
    public class Person
    {
        public int       Id          { get; set; }
        public string    Name        { get; set; } = string.Empty;
        public string?   Email       { get; set; }
        public string?   Preferences { get; set; }
        public decimal?  Budget      { get; set; }
        public string?   Notes       { get; set; }
        public DateTime  CreatedAt   { get; set; }
        public override string ToString() => Name;
    }
}
