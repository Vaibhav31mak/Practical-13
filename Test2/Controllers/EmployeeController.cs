using System.Threading.Tasks;
using System.Web.Mvc;
using Test2.Models;
using Test2.Services;

namespace Test2.Controllers
{
    public class EmployeeController : Controller
    {
        public readonly EmployeeService _service = new EmployeeService();
        public readonly DesigService _desigService = new DesigService();

        public async Task<ActionResult> Index() =>
            View(await _service.GetAllAsync());

        public async Task<ActionResult> Details(int id) =>
            View(await _service.GetByIdAsync(id));

        // GET: Employee/Create
        public async Task<ActionResult> Create()
        {
            await DropDownList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Create(Employee emp)
        {
            if (!ModelState.IsValid)
            {
                await DropDownList(emp.DesignationId);
                return View("Create", emp);
            }

            await _service.SaveAsync(emp);
            return RedirectToAction("Index");
        }

        // GET: Employee/Edit/5
        public async Task<ActionResult> Edit(int id)
        {
            var employee = await _service.GetByIdAsync(id);
            if (employee == null)
            {
                return HttpNotFound();
            }

            await DropDownList(employee.DesignationId);
            return View("Edit", employee);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> Edit(Employee emp)
        {
            if (!ModelState.IsValid)
            {
                await DropDownList(emp.DesignationId);
                return View("Edit", emp);
            }

            await _service.SaveAsync(emp);
            return RedirectToAction("Index");
        }

        public async Task<ActionResult> Delete(int id) =>
            View(await _service.GetByIdAsync(id));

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

        // I believe even after making these 2 queries here in employeeController, it still follows SRP 
        // because they are functionalities of employees.
        // That's why I haven't made other unnecessary service or controller for same.
        // Query 1
        public async Task<ActionResult> EmployeeColumns()
        {
            var data = await _service.GetEmployeeColumnsAsync();
            return View(data);
        }

        // Query 2
        public async Task<ActionResult> CountByDesignation()
        {
            var data = await _service.GetEmployeeCountByDesignationAsync();
            return View(data);
        }

        // This is reused in both Create and Edit views to populate the dropdown list of designations.
        private async Task DropDownList(int? selectedDesignationId = null)
        {
            var designations = await _desigService.GetAllAsync();
            ViewBag.DesignationId = new SelectList(
                designations,
                "Id",
                "DesignationName",
                selectedDesignationId
            );
        }
    }
}