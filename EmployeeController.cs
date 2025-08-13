using Microsoft.AspNetCore.Mvc;
using System.Linq;

public class EmployeeController : Controller
{
    private readonly AppDbContext _context;
    public EmployeeController(AppDbContext context) { _context = context; }

    [HttpGet]
    public IActionResult Index() => View(_context.Employees.ToList());

    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost]
    public IActionResult Create(Employee employee)
    {
        if (ModelState.IsValid)
        {
            _context.Employees.Add(employee);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        return View(employee);
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var employee = _context.Employees.Find(id);
        if (employee == null) return NotFound();
        return View(employee);
    }

    [HttpPost]
    public IActionResult Edit(Employee employee)
    {
        if (ModelState.IsValid)
        {
            _context.Employees.Update(employee);
            _context.SaveChanges();
            return RedirectToAction("Table");
        }
        return View(employee);
    }

    [HttpGet]
    public IActionResult Delete(int id)
    {
        var employee = _context.Employees.Find(id);
        if (employee == null) return NotFound();
        return View(employee);
    }

    [HttpPost, ActionName("Delete")]
    public IActionResult DeleteConfirmed(int id)
    {
        var employee = _context.Employees.Find(id);
        if (employee != null)
        {
            _context.Employees.Remove(employee);
            _context.SaveChanges();
        }
        return RedirectToAction("Table");
    }

    [HttpGet]
    public IActionResult Timesheet() => View();

    [HttpGet]
    public IActionResult Table() => View(_context.Employees.ToList());
}
