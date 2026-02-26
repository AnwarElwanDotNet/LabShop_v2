namespace LapShop.Entities
{
    public class TbPages
    {
        public int PageId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string MetaKeyword { get; set; } = "";
        public string MetaDescription { get; set; } = "";
        public string Image { get; set; } = "";
        public int CurrentState { get; set; }

        public DateTime CreatedDate { get; set; }

        public string CreatedBy { get; set; } = null!;

        public DateTime? UpdatedDate { get; set; }

        public string? UpdatedBy { get; set; }
    }
}
