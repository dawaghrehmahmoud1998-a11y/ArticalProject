using System.ComponentModel.DataAnnotations;

namespace ArticalProject.CoreView
{
    public class AuthorView
    {


        [Required]
        [Display(Name = "المعرف")]
        public int Id { get; set; }
        [Required]
        [Display(Name = "معرف المستخدم")]
        public string? UserId { get; set; }
        [Required]
        [Display(Name = " اسم المستخدم")]
        public string? UserName { get; set; }
        [Required]
        [Display(Name = " الاسم الكامل")]
        public string? FullName { get; set; }

        [Display(Name = "الصوره ")]
        public IFormFile? ProfileImageUrl { get; set; }

        [Display(Name = "السيرة الذاتية")]
        public string? Bio { get; set; }
        [Display(Name = "فيسبوك")]
        public string? Facebook { get; set; }
        [Display(Name = "انستغرام")]
        public string? Instagram { get; set; }
        [Display(Name = "تويتر")]
        public string? Twitter { get; set; }
    }
}
