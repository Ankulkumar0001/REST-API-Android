using System.ComponentModel.DataAnnotations;

namespace Rest_Api_For_Android_Practice.modal
{
    public class user_table
    {
        [Key]
        public int id { get; set; }
        public string? name { get; set; }
        public string? email { get; set; }
        public string? mobile { get; set; }
        public string? college { get; set; }
    }
}
