using System.Threading.Tasks;
using System.Web.Mvc;
using Test1.Models;
using Test1.Services;

// Please read comments for better understanding of what should be ideally done in a real-world application for
// better performance, security, and maintainability and why have I used certain practices.
namespace Test1.Controllers
{
    // Used async actions for better performance and to avoid blocking the main thread,
    // especially in web applications when concurrecy situations arrive.
    public class EmployeeController : Controller
    {
        // Ideally, the service should be injected via DI using PRIMARY CONSTRUCTOR for better
        // performance and to avoid issues with multiple instances of the service, but .NET Framework 4.8
        // does not have built-in DI, so I have instantiated it directly here.
        public readonly EmployeeService _service = new EmployeeService();

        // Used lambda functions here for better readability.
        // GET: Employee
        public async Task<ActionResult> Index() => 
            View(await _service.GetAllAsync());

        // GET: Employee/Details/5
        public async Task<ActionResult> Details(int id) => 
            View(await _service.GetByIdAsync(id));

        // GET: Employee/Create
        public ActionResult Create() => View();

        // It checks if the model state is valid to prevent invalid data from being saved to the database.
        [HttpPost]
        [ValidateAntiForgeryToken] // For CSRF attacks.
        public async Task<ActionResult> Create(Employee emp)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Error = "Invalid data. Please check the input.";
                return View("Create");
            }
            await _service.SaveAsync(emp);
            return RedirectToAction("Index");
        }
            
        // GET: Employee/Edit/5
        // Lambda function used here for better readability.
        public async Task<ActionResult> Edit(int id) => View("Edit", await _service.GetByIdAsync(id));

        // POST: Employee/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(Employee emp)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Error = "Invalid data. Please check the input.";
                return View("Edit", emp);
            }
            await _service.SaveAsync(emp);
            return RedirectToAction("Index");
        }

        // GET: Employee/Delete/5
        public async Task<ActionResult> Delete(int id) => View(await _service.GetByIdAsync(id));

        // POST: Employee/Delete/5
        [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteConfirmed(int id)
        {
            if (await _service.DeleteAsync(id))
            {
                return RedirectToAction("Index");
            }
            else
            {
                return View("Delete", await _service.GetByIdAsync(id));
            }
        }
    }
}
