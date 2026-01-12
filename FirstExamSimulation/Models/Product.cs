using FirstExamSimulation.Models.Common;

namespace FirstExamSimulation.Models
{
    public class Product : BaseEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string ImagePath { get; set; }

        public decimal Price { get; set; }

        public int Rating { get; set; }

        public int CategoryId { get; set; }

        public Category Category { get; set; } = null!;
    }
}
