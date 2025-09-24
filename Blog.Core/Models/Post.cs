using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Blog.Core.Models;

namespace Blog.APIs.Models
{
    public class Post
    {
        
        public int Id { get; set; }
        [Required(ErrorMessage = "Title is required")]
        public string Title { get; set; }
        [Required(ErrorMessage = "Content is required")]

        public string Content { get; set; }
        [DataType(DataType.DateTime)]
        public DateTime time { get; set; } = DateTime.Now;
        //Relation 
       
        public ICollection<Comment> comments { get; set; }
        [ForeignKey("Category")]
        public int CategoryId { get; set; }
        public Category Category { get; set; }



    }
}
