using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using MyTodo_Application.Data;
using MyTodo_Application.Extension;
using MyTodo_Application.ViewModel;

namespace MyTodo_Application.Controllers
{
    public class StatusController(ApplicationDbContext _context) : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
      
        public async Task<IActionResult> Index(StatusViewModel st)
        {
            if (ModelState.IsValid)
            {
                var vm = st.ViewModel();
               var data = await  _context.Statuss.AddAsync(vm);
               await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Your Data Has Been Successfully Submited";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                return NotFound();
            }
        }


        [HttpGet]
        public async Task<IActionResult> Show()
        {
            var data = await _context.Statuss.ToListAsync();
            var vm = data.Maptoviewmodel();
            return View(vm);
        }


        [HttpGet]

        public async Task<IActionResult> Delete(int SId)
        {
            var data = await _context.Statuss.FindAsync(SId);
            if (data == null)
            {
                return NotFound();
            }
            var vm = data.Maptomodel();
            return View(vm);
        }




        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(StatusViewModel td)
        {
            var vm = td.ViewModeltomodel();
            var data = await _context.Statuss.FindAsync(vm.SId);
             if (data == null)
             {
                return NotFound();
             }
            _context.Remove(data);
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Todo Deleted Successfully.";
            return RedirectToAction("Show");
        }



    }
}
