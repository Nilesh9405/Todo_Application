using System.Security.Cryptography.Xml;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.VisualBasic;
using MyTodo_Application.Data;
using MyTodo_Application.Extension;
using MyTodo_Application.Models;
using MyTodo_Application.ViewModel;

namespace MyTodo_Application.Controllers
{
    public class TodoListController : Controller
    {
        private ApplicationDbContext _context;

        public TodoListController(ApplicationDbContext context)
        {
            _context = context; 
        }

        public  IActionResult Index()
        {

            return View();
        }

        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Index(Todo_ListViewModel td)
        {
            if (ModelState.IsValid)
            {
                var model = td.ViewModel();
                await  _context.todo_Lists.AddAsync(model);
                await  _context.SaveChangesAsync();
                return RedirectToAction("Show");
            }
            else
            {
                return NotFound();
            }  
        }


        [HttpGet]
        public async Task<IActionResult> Show()  
        {
            var list = await _context.todo_Lists.ToListAsync();
            var data = list.ModelView();
            return View(data);  
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var todo = await _context.todo_Lists.FindAsync(id);
            if (todo == null)
                return NotFound();
            var model = todo.ViewModl();
            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Todo_ListViewModel tb)
        {
            if(!ModelState.IsValid)
            {
                return View(tb);
            }
             var model = tb.Viewmodeltomodel();
            if(model==null)
            {
                return NotFound();
            }
            _context.todo_Lists.Update(model);
            await _context.SaveChangesAsync();
            TempData["msg"] = "Todo-List Update successfully.";
            return RedirectToAction("Show");
        }


        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var data = await _context.todo_Lists.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            if (data == null)
            {
                return NotFound();
            }
            var vm = data.Maptomodel();
            return View(vm);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Deledte(Todo_ListViewModel td)
        {
            var entity = td.ToDeleteEntity();

           var data=await _context.todo_Lists.FindAsync(entity.Id);
            if (data == null)
            {
                return NotFound();  
            }
            _context.todo_Lists.Remove(data);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Todo-List deleted successfully.";
            return RedirectToAction("Show");

        }



        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var data = await _context.todo_Lists .AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
            if (data == null)
            {
                return NotFound();  
            }
            var vm = data.Maptomodel();
           
            return View(vm);
        }
    }
}
