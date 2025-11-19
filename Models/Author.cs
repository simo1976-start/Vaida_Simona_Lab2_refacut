using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Vaida_Simona_Lab3.Models
{
    public class Author
    {
        public int ID { get; set; }

        [Display(Name = "First name")]
        public string FirstName { get; set; }

        [Display(Name = "Last name")]
        public string LastName { get; set; }

        // Navigație inversă: un autor poate avea mai multe cărți
        public ICollection<Book>? Books { get; set; }
    }
}
