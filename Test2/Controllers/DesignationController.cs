using System.Threading.Tasks;
using System.Web.Mvc;
using Test2.Models;

namespace Test2.Controllers
{
    public class DesignationController : Controller
    {
        // Same pattern as EmployeeController
        public readonly Services.DesigService _service = new Services.DesigService();

        // GET: Designation
        public async Task<ActionResult> Index() =>
            View(await _service.GetAllAsync());

        // GET: Designation/Details/5
        public async Task<ActionResult> Details(int id) =>
            View(await _service.GetByIdAsync(id));
         
        // GET: Designation/Create
        public ActionResult Create() => View();

        // POST: Designation/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Designation designation)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Error = "Invalid data. Please check the input.";
                return View("Create", designation);
            }

            await _service.SaveAsync(designation);
            return RedirectToAction("Index");
        }

        // GET: Designation/Edit/5
        public async Task<ActionResult> Edit(int id) =>
            View("Edit", await _service.GetByIdAsync(id));

        // POST: Designation/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(Designation designation)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Error = "Invalid data. Please check the input.";
                return View("Edit", designation);
            }

            await _service.SaveAsync(designation);
            return RedirectToAction("Index");
        }

        // GET: Designation/Delete/5
        public async Task<ActionResult> Delete(int id) =>
            View(await _service.GetByIdAsync(id));

        // POST: Designation/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            if (await _service.DeleteAsync(id))
            {
                return RedirectToAction("Index");
            }

            return View("Delete", await _service.GetByIdAsync(id));
        }
    }
}