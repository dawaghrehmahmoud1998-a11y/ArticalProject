using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
namespace ArticalProject.Core
{
    public class Category
    {
        [Required]
        [Display(Name ="المعرف")]
        public int Id { get; set; }

        [Required(ErrorMessage ="هذا الحقل مطلوب")]
        [Display(Name="اسم المصنف")]
        [MaxLength(50,ErrorMessage ="اعلى قيمة للادخال هي 50 حرف")]
        [MinLength(2,ErrorMessage ="ادنى قيمة للادخال هي حرفان")]
        [DataType(DataType.Text)]
        public string Name { get; set; }=string.Empty;
        //Navigation
        public virtual List<AuthorPost>? AuthorPosts { get; set; }
    }
}
