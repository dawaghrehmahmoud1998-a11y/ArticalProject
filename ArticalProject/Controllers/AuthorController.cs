using ArticalProject.Core;
using ArticalProject.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Authorization;

namespace ArticalProject.Controllers
{
    public class AuthorController : Controller
    {
        private readonly IDataHelper<Author> dataHelper;
        private readonly IAuthorizationService authorizationService;
        private readonly Code.FilesHelper filesHelper;
        private readonly IWebHostEnvironment webHost;
        private int pageItem;


        // GET: AuthorController
        public AuthorController(
            IDataHelper<Author> dataHelper,
            IAuthorizationService authorizationService,
             IWebHostEnvironment webHost)
        {
            this.webHost = webHost;
            filesHelper = new Code.FilesHelper(this.webHost);
            this.dataHelper = dataHelper;
            this.authorizationService = authorizationService;
            pageItem = 10;
        }
        [Authorize("Admin")]
        public ActionResult Index(int? id)
        {
            if (id == 0 || id == null)
            {
                return View(dataHelper.GetAllData().Take(pageItem));
            }
            else
            {
                var data = dataHelper.GetAllData().Where(x => x.Id > id).Take(pageItem);
                return View(data);
            }
        }
        [Authorize("Admin")]
        public ActionResult Search(string SearchItem)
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






        // GET: AuthorController/Edit/5
        [Authorize]
        public ActionResult Edit(int id)
        {
            var author = dataHelper.Find(id);

            if (author == null)
            {
                return NotFound("لم يتم العثور على بيانات الناشر");
            }

            CoreView.AuthorView authorView = new CoreView.AuthorView()
            {
                Id = author.Id,
                Bio = author.Bio,
                Facebook = author.Facebook,
                FullName = author.FullName,
                Instagram = author.Instagram,
                Twitter = author.Twitter,
                UserId = author.UserId,
                UserName = author.UserName,
            };

            return View(authorView);
        }
        //public ActionResult Edit(int id)
        //{
        //    var author = dataHelper.Find(id);
        //    if (author==null)
        //    {
        //        return NotFound("لم يتم العثور على بيانات الناشر");
        //    }
        //    CoreView.AuthorView authorView = new CoreView.AuthorView()
        //    {

        //        Id = author.Id,
        //        Bio = author.Bio,
        //        Facebook = author.Facebook,
        //        FullName = author.FullName,
        //        Instagram = author.Instagram,
        //        Twitter = author.Twitter,
        //        UserId = author.UserId,
        //        UserName = author.UserName,
        //    };
        //    return View(authorView);
        //}

        // POST: AuthorController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public ActionResult Edit(int id, CoreView.AuthorView collection)
        {
            try
            {
                var author = new Author
                {
                    Id = collection.Id,
                    Bio = collection.Bio,
                    Facebook = collection.Facebook,
                    FullName = collection.FullName,
                    Instagram = collection.Instagram,
                    Twitter = collection.Twitter,
                    UserId = collection.UserId,
                    UserName = collection.UserName,
                    ProfileImageUrl = filesHelper.uploadFile(collection.ProfileImageUrl, "Images")
                };
                dataHelper.Edit(id, author);
                var result = authorizationService.AuthorizeAsync(User, "Admin");
                if (result.Result.Succeeded)
                {
                    return RedirectToAction(nameof(Index));
                }
                else
                {
                    return Redirect("/AdminIndex");
                }
            }
            catch
            {
                return View();
            }
        }

        // GET: AuthorController/Delete/5
        [Authorize("Admin")]
        public ActionResult Delete(int id)
        {
            var author = dataHelper.Find(id);
            CoreView.AuthorView authorView = new CoreView.AuthorView()
            {

                Id = author.Id,
                Bio = author.Bio,
                Facebook = author.Facebook,
                FullName = author.FullName,
                Instagram = author.Instagram,
                Twitter = author.Twitter,
                UserId = author.UserId,
                UserName = author.UserName,
            };
            return View(authorView);
        }

        // POST: AuthorController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize("Admin")]
        public ActionResult Delete(int id, Author collection)
        {
            try
            {
                dataHelper.Delete(id);
                string filePath = "~/Images/" + collection.ProfileImageUrl;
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
    }
}
