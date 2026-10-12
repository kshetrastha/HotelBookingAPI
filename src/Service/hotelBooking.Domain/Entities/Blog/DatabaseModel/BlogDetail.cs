using hotelBooking.Shared.Enumerations.BlogEnumeration;
using System.ComponentModel.DataAnnotations.Schema;

namespace hotelBooking.Domain.Entities.Blog.DatabaseModel
{
    [Table("Detail", Schema = "Blog")]
    public class BlogDetail : EntityBase
    {
        public BlogEnum Category { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Content { get; set; }
        public int TotalView { get; set; }
    }
}
