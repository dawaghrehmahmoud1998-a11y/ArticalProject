using ArticalProject.Core;
using ArticalProject.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using static Microsoft.ApplicationInsights.MetricDimensionNames.TelemetryContext;

namespace ArticalProject.Controllers
{
    [Authorize]
    public class PostController : Controller
    {
        private readonly IDataHelper<AuthorPost> dataHelper;
        private readonly IDataHelper<Author> dataHelperForAuthor;
        private readonly IDataHelper<Category> dataHelperForCategory;
        private readonly Code.FilesHelper filesHelper;
        private readonly IWebHostEnvironment webHost;
        private readonly IAuthorizationService authorizationService;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly SignInManager<ApplicationUser> signInManager;
        private int pageItem;
        private Task<AuthorizationResult> result;

        private string UserId;


        // GET: AuthorController
        public PostController(
            IDataHelper<AuthorPost> dataHelper,
            IDataHelper<Author> dataHelperForAuthor,
            IDataHelper<Category> dataHelperForCategory,
            IWebHostEnvironment webHost,
            IAuthorizationService authorizationService,
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager)
        {
            this.webHost = webHost;
            this.authorizationService = authorizationService;
            this.userManager = userManager;
            this.signInManager = signInManager;
            filesHelper = new Code.FilesHelper(this.webHost);
            this.dataHelper = dataHelper;
            this.dataHelperForAuthor = dataHelperForAuthor;
            this.dataHelperForCategory = dataHelperForCategory;
            pageItem = 10;

        }
        // GET: PostController

        public async Task<IActionResult> Index(int? id)
        {
            UserId = userManager.GetUserId(User);

            if (UserId == null)
                return Challenge();

            var result = await authorizationService.AuthorizeAsync(User, "Admin");

            if (result.Succeeded)
            {
                if (id == 0 || id == null)
                {
                    return View(dataHelper.GetAllData().Take(pageItem));
                }
                else
                {
                    var data = dataHelper.GetAllData()
                        .Where(x => x.Id > id)
                        .Take(pageItem);

                    return View(data);
                }
            }
            else
            {
                if (id == 0 || id == null)
                {
                    return View(dataHelper.GetDataByUser(UserId).Take(pageItem));
                }
                else
                {
                    var data = dataHelper.GetDataByUser(UserId)
                        .Where(x => x.Id > id)
                        .Take(pageItem);

                    return View(data);
                }
            }
        }


        public ActionResult Search(string SearchItem)
        {
            SetUser();
            if (result.Result.Succeeded)
            {
                if (SearchItem == null)
                {
                    return View("Index", dataHelper.GetAllData());
                }
                else
                {
                    return View("Index", dataHelper.Search(SearchItem));
                }
            }
            else
            {
                if (SearchItem == null)
                {
                    return View("Index", dataHelper.GetDataByUser(UserId));
                }
                else
                {
                    return View("Index", dataHelper.Search(SearchItem).Where(x=>x.UserId==UserId).ToList());
                }
            }
            
        }


        //[Authorize]
        //public async Task<ActionResult> Index(int? id)
        //{
        //    SetUser();
        //    if (result.Result.Succeeded)
        //    {
        //        if (id == 0 || id == null)
        //        {
        //            return View(dataHelper.GetAllData().Take(pageItem));
        //        }
        //        else
        //        {
        //            var data = dataHelper.GetAllData().Where(x => x.Id > id).Take(pageItem);
        //            return View(data);
        //        }
        //    }
        //    else
        //    {
        //        if (id == 0 || id == null)
        //        {
        //            return View(dataHelper.GetDataByUser(UserId).Take(pageItem));
        //        }
        //        else
        //        {
        //            var data = dataHelper.GetDataByUser(UserId).Where(x => x.Id > id).Take(pageItem);
        //            return View(data);
        //        }
        //    }

        //}

        // GET: PostController/Details/5
        public ActionResult Details(int id)
        {
            SetUser();
            return View(dataHelper.Find(id));
        }

        // GET: PostController/Create
        public ActionResult Create()
        {
            SetUser();
            return View();
        }

        // POST: PostController/Create

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(CoreView.AuthorPostView collection)
        {
            SetUser();

            // جلب بيانات صاحب الحساب
            var author = dataHelperForAuthor.GetAllData()
                .FirstOrDefault(x => x.UserId == UserId);

            // التأكد من وجود صاحب الحساب والاسم الكامل
            if (author == null || string.IsNullOrWhiteSpace(author.FullName))
            {
                return BadRequest("لم يتم العثور على الاسم الكامل في جدول Author. تأكد من تسجيل بيانات صاحب الحساب.");
            }

            var category = dataHelperForCategory.GetAllData()
                .FirstOrDefault(x => x.Name == collection.PostCategory);

            if (category == null)
            {
                return BadRequest("الصنف غير موجود.");
            }

            var Post = new AuthorPost
            {
                AddedDate = DateTime.Now,

                AuthorId = author.Id,
                FullName = author.FullName,
                UserId = UserId,
                UserName = author.UserName,

                CategoryId = category.Id,
                PostCategory = collection.PostCategory,

                PostDescription = collection.PostDescription,
                PostTitle = collection.PostTitle,

                PostImageUrl = filesHelper.uploadFile(
                    collection.PostImageUrl, "Images")
            };

            dataHelper.Add(Post);

            return RedirectToAction(nameof(Index));
        }
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public ActionResult Create(CoreView.AuthorPostView collection)
        //{
        //    SetUser();
        //    try
        //    {
        //        var Post = new AuthorPost
        //        {
        //            AddedDate = DateTime.Now,
        //            Author = collection.Author,
        //            AuthorId = dataHelperForAuthor.GetAllData().Where(x => x.UserId == UserId).Select(x => x.Id).FirstOrDefault(),
        //            Category = collection.Category,
        //            CategoryId = dataHelperForCategory.GetAllData().Where(x => x.Name == collection.PostCategory).Select(x => x.Id).FirstOrDefault(),
        //            FullName = dataHelperForAuthor.GetAllData().Where(x => x.UserId == UserId).Select(x => x.FullName).FirstOrDefault(),
        //            PostCategory = collection.PostCategory,
        //            PostDescription = collection.PostDescription,
        //            PostTitle = collection.PostTitle,
        //            UserId = UserId,
        //            UserName = dataHelperForAuthor.GetAllData().Where(x => x.UserId == UserId).Select(x => x.UserName).FirstOrDefault(),
        //            PostImageUrl = filesHelper.uploadFile(collection.PostImageUrl, "Images"),
        //        };
        //        dataHelper.Add(Post);
        //        return RedirectToAction(nameof(Index));
        //    }
        //    catch
        //    {
        //        return View();

        //    }
        //}

        // GET: PostController/Edit/5
        public ActionResult Edit(int id)
        {
            var authorPost = dataHelper.Find(id);
            CoreView.AuthorPostView authorPostView = new CoreView.AuthorPostView
            {
                AddedDate = DateTime.Now,
                Author = authorPost.Author,
                AuthorId = authorPost.AuthorId,
                Category = authorPost.Category,
                CategoryId = authorPost.CategoryId,
                FullName = authorPost.FullName,
                PostCategory = authorPost.PostCategory,
                PostDescription = authorPost.PostDescription,
                PostTitle = authorPost.PostTitle,
                UserId = authorPost.UserId,
                UserName = authorPost.UserName,
                Id = authorPost.Id
            };
            return View(authorPostView);
        }

        // POST: PostController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, CoreView.AuthorPostView collection)
        {
            try
            {
                SetUser();
                var Post = new AuthorPost
                {
                    AddedDate = DateTime.Now,
                    Author = collection.Author,
                    AuthorId = dataHelperForAuthor.GetAllData().Where(x => x.UserId == UserId).Select(x => x.Id).FirstOrDefault(),
                    Category = collection.Category,
                    CategoryId = dataHelperForCategory.GetAllData().Where(x => x.Name == collection.PostCategory).Select(x => x.Id).FirstOrDefault(),
                    FullName = dataHelperForAuthor.GetAllData().Where(x => x.UserId == UserId).Select(x => x.FullName).FirstOrDefault(),
                    PostCategory = collection.PostCategory,
                    PostDescription = collection.PostDescription,
                    PostTitle = collection.PostTitle,
                    UserId = UserId,
                    UserName = dataHelperForAuthor.GetAllData().Where(x => x.UserId == UserId).Select(x => x.UserName).FirstOrDefault(),
                    PostImageUrl = filesHelper.uploadFile(collection.PostImageUrl, "Images"),
                    Id = collection.Id
                };
                dataHelper.Edit(id,Post);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: PostController/Delete/5
        public ActionResult Delete(int id)
        {
            return View(dataHelper.Find(id));
        }

        // POST: PostController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, AuthorPost collection)
        {
            try
            {
                dataHelper.Delete(id);
                string filePath = "~/Images/" + collection.PostImageUrl;
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
        public void SetUser()
        {
            result = authorizationService.AuthorizeAsync(User, "Admin");
            UserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }
    }
}
