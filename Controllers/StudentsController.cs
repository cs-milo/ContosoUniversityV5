using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ContosoUniversity.Data;
using ContosoUniversity.Models;
using ContosoUniversity.ViewModels;

namespace ContosoUniversity.Controllers
{
    public class StudentsController : Controller
    {
        private readonly SchoolContext _context;
        private const int PageSize = 5;

        public StudentsController(SchoolContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? sort, string? search, int page = 1)
        {
            ViewData["CurrentSort"] = sort;
            ViewData["NameSort"] = String.IsNullOrEmpty(sort) ? "name_desc" : "";
            ViewData["DateSort"] = sort == "date" ? "date_desc" : "date";
            ViewData["CurrentFilter"] = search;

            var query = _context.Students.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(s => s.LastName.Contains(search) || s.FirstMidName.Contains(search));
            }

            query = sort switch
            {
                "name_desc" => query.OrderByDescending(s => s.LastName),
                "date" => query.OrderBy(s => s.EnrollmentDate),
                "date_desc" => query.OrderByDescending(s => s.EnrollmentDate),
                _ => query.OrderBy(s => s.LastName)
            };

            var total = await query.CountAsync();
            var students = await query.Skip((page - 1) * PageSize).Take(PageSize).ToListAsync();

            ViewData["TotalPages"] = (int)Math.Ceiling(total / (double)PageSize);
            ViewData["Page"] = page;

            return View(students);
        }

        public IActionResult Create()
        {
            return View(new StudentEditViewModel { EnrollmentDate = DateTime.Today });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StudentEditViewModel vm)
        {
            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var s = new Student
            {
                LastName = vm.LastName,
                FirstMidName = vm.FirstMidName,
                EnrollmentDate = vm.EnrollmentDate
            };

            _context.Students.Add(s);
            await _context.SaveChangesAsync();
            TempData["Status"] = "Student created.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id is null) return NotFound();
            var s = await _context.Students.FindAsync(id);
            if (s is null) return NotFound();

            var vm = new StudentEditViewModel
            {
                ID = s.ID,
                LastName = s.LastName,
                FirstMidName = s.FirstMidName,
                EnrollmentDate = s.EnrollmentDate
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, StudentEditViewModel vm)
        {
            if (id != vm.ID) return NotFound();

            if (!ModelState.IsValid)
            {
                return View(vm);
            }

            var s = await _context.Students.FindAsync(id);
            if (s is null) return NotFound();

            s.LastName = vm.LastName;
            s.FirstMidName = vm.FirstMidName;
            s.EnrollmentDate = vm.EnrollmentDate;

            try
            {
                await _context.SaveChangesAsync();
                TempData["Status"] = "Student updated.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateConcurrencyException)
            {
                ModelState.AddModelError(string.Empty, "Unable to save. Try again.");
                return View(vm);
            }
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id is null) return NotFound();
            var s = await _context.Students.AsNoTracking().FirstOrDefaultAsync(m => m.ID == id);
            if (s is null) return NotFound();
            return View(s);
        }
   
// GET: /Students/GroupByEnrollmentDate
public async Task<IActionResult> GroupByEnrollmentDate()
        {
            var data = await _context.Students
                .AsNoTracking()
                .GroupBy(s => s.EnrollmentDate.Date)
                .Select(g => new ContosoUniversity.ViewModels.EnrollmentDateGroup
                {
                    EnrollmentDate = g.Key,
                    StudentCount = g.Count()
                })
                .OrderBy(g => g.EnrollmentDate)
                .ToListAsync();

            return View(data);
        }
    }
}
