using System.Diagnostics;
using Homework_3_11.Models;
using Microsoft.AspNetCore.Mvc;

namespace Homework_3_11.Controllers
{
    public class HomeController : Controller
    {
        private string _connectionString = @"Data Source=.\sqlexpress;Initial Catalog=ToDoItems;Integrated Security=true;TrustServerCertificate=true;";

        public IActionResult Index()
        {
            var db = new ToDoItemsDB(_connectionString);
            var vm = new ActiveItemsViewModel
            {
                ActiveItems = db.GetNotCompleteItems()
            };
            return View(vm);
        }

        public IActionResult Completed()
        {
            var db = new ToDoItemsDB(_connectionString);
            var vm = new CompletedViewModel
            {
                CompletedItems = db.GetCompletedItems()
            };
            return View(vm);
        }

        [HttpPost]
        public IActionResult MarkAsCompleted(int id)
        {
            var db = new ToDoItemsDB(_connectionString);
            db.MarkTaskCompleted(id);

            return Redirect("/");
        }

        public IActionResult Categories()
        {
            var db = new ToDoItemsDB(_connectionString);
            var vm = new CategoriesViewModel
            {
                Categories  = db.GetCategories()
            };
            return View(vm);
        }

        public IActionResult NewCategory()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SaveNewCategory(string name)
        {
            var db = new ToDoItemsDB(_connectionString);
            db.SaveNewCategory(name);

            return Redirect("/home/categories");
        }


        public IActionResult EditCategory(int id)
        {
            var db = new ToDoItemsDB(_connectionString);

            var vm = new EditCategoryViewModel
            {
                Category = db.GetCategoryById(id)
            };
            return View(vm);
        }

        [HttpPost]
        public IActionResult UpdateCategory(Category category)
        {
            var db = new ToDoItemsDB(_connectionString);
            db.UpdateCategoryName(category);
            return Redirect("/home/categories");
        }


        public IActionResult ByCategory()
        {
            return View();
        }

        public IActionResult NewItem()
        {
            var db = new ToDoItemsDB(_connectionString);
            var vm = new NewItemViewModel
            {
                Categories = db.GetCategories()
            };
            return View(vm);
        }

        public IActionResult SaveNewItem(ToDoItem item)
        {
            var db = new ToDoItemsDB(_connectionString);
            db.SaveNewItem(item);
            return Redirect("/");
        }
    }
}
