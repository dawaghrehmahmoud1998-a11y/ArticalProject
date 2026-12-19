using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using ArticalProject.Core;
using ArticalProject.Data;

namespace ArticalProject.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ILogger<IndexModel> _logger;
        private readonly IDataHelper<Core.Category> dataHelperForCategory;
        private readonly IDataHelper<AuthorPost> dataHelper;
        public readonly int NoOfItem;

        public IndexModel(
            ILogger<IndexModel>logger
            ,IDataHelper<Core.Category> dataHelperForCategory
            ,IDataHelper<Core.AuthorPost> dataHelper)
        {
            _logger = logger;
            this.dataHelperForCategory = dataHelperForCategory;
            this.dataHelper = dataHelper;
            NoOfItem = 6;

            ListOfCategory = new List<Core.Category>();
            ListOfAuthor = new List<AuthorPost>();
        }

        public List<Core.Category> ListOfCategory { get; set; }
        public List<Core.AuthorPost> ListOfAuthor { get; set; }
        public void OnGet(string LoadState, string CategoryName, string search, int id)
        {
            GettAllCategory();

            if (LoadState == null || LoadState == "All")
            {
                GetAllPost();

            }
            else if (LoadState == "ByCategory")
            {
                GetDataByCategoryName(CategoryName);
            }
            else if (LoadState == "Search")
            {
                SearchData(search);
            }
            else if (LoadState == "Next")
            {
                GetNextData(id);
            }
            else if (LoadState == "Prev")
            {
                GetNextData(id - NoOfItem);
            }
        }


        public void GettAllCategory()
        {
            ListOfCategory = dataHelperForCategory.GetAllData();
        }

        private void GetAllPost()
        {
            ListOfAuthor=dataHelper.GetAllData().Take(NoOfItem).ToList();  
        }
        private void GetDataByCategoryName(string CategoryName)
        {
            ListOfAuthor=dataHelper.GetAllData().Where(x=>x.PostCategory==CategoryName).Take(NoOfItem).ToList();  
        }
        private void SearchData(string SearchItem)
        {
            ListOfAuthor = dataHelper.Search(SearchItem);
        }
        private void GetNextData(int id)
        {
            ListOfAuthor = dataHelper.GetAllData().Where(x=>x.Id>id).Take(NoOfItem).ToList();
        }
    }
}
