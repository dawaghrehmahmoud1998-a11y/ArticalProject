using ArticalProject.Core;
using ArticalProject.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace ArticalProject.Pages
{
    [Authorize]
    public class AdminIndexModel : PageModel
    {
        private readonly IDataHelper<AuthorPost> dataHelper;

        public AdminIndexModel(IDataHelper<AuthorPost>dataHelper)
        {
            this.dataHelper = dataHelper;
        }
        public int AllPost { get; set; }
        public int PostLastMonth { get; set; }
        public int PostThisYear { get; set; }
        public void OnGet()
        {
            var datam = DateTime.Now.AddMinutes(-1);
            var datay = DateTime.Now.AddYears(-1);
            var userid = User.FindFirst(ClaimTypes.NameIdentifier).Value;
            AllPost=dataHelper.GetDataByUser(userid).Where(x=>x.AddedDate>=datam).Count();
            PostThisYear = dataHelper.GetDataByUser(userid).Where(x=>x.AddedDate>=datay).Count();
        }
    }
}
