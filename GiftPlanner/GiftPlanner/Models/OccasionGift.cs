namespace GiftPlanner.Models
{
    public class OccasionGift
    {
        public int      Id           { get; set; }
        public int      OccasionId   { get; set; }
        public int      GiftId       { get; set; }
        public string   GiftName     { get; set; } = string.Empty;
        public string   GiftCategory { get; set; } = string.Empty;
        public decimal  GiftPrice    { get; set; }
        public string   Status       { get; set; } = "Planned";
        public string?  Notes        { get; set; }
        public DateTime AssignedAt   { get; set; }
    }
}
