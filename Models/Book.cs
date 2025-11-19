using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Policy;

namespace Vaida_Simona_Lab3.Models
{
    public class Book
    {
        public int ID { get; set; }

        [Display(Name = "Book Title")]
        public string Title { get; set; }

        [Column(TypeName = "decimal(6, 2)")]
        public decimal Price { get; set; }

        [DataType(DataType.Date)]
        public DateTime PublishingDate { get; set; }

        // Relația cu Publisher (deja definită)
        public int? PublisherID { get; set; }
        public Publisher? Publisher { get; set; }

        // Nou: relația cu Author
        public int? AuthorID { get; set; }
        public Author? Author { get; set; }

    }
}
