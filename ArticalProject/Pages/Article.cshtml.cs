using ArticalProject.Core;
using ArticalProject.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Testing.Platform.Extensions.Messages;

namespace ArticalProject.Pages
{
    public class ArticleModel : PageModel
    {
        private readonly IDataHelper<AuthorPost> DataHelperForPost;
        public AuthorPost authorPost;

        public ArticleModel(IDataHelper<Core.AuthorPost> dataHelper)
        {
            this.DataHelperForPost = dataHelper;
            authorPost=new AuthorPost();
        }


        public void OnGet()
        {
            var id = HttpContext.Request.RouteValues["id"];
            authorPost = DataHelperForPost.Find(Convert.ToInt32(id));
        }
    }
}
