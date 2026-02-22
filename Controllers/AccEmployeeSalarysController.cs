using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using hospitalproject.Data;
using hospitalproject.Models;

namespace hospitalproject.Controllers
{
    public class AccEmployeeSalarysController : Controller
    {
        private readonly AppDbContext _context;

        public AccEmployeeSalarysController(AppDbContext context)
        {
            _context = context;
        }

        // GET: AccEmployeeSalarys
        public async Task<IActionResult> Index()
        {
            var appDbContext = _context.AccEmployeeSalaries.Include(a => a.Employee);
            return View(await appDbContext.ToListAsync());
        }

        // GET: AccEmployeeSalarys/Details/5
        public async Task<IActionResult> Details(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var accEmployeeSalary = await _context.AccEmployeeSalaries
                .Include(a => a.Employee)
                .FirstOrDefaultAsync(m => m.SalaryId == id);
            if (accEmployeeSalary == null)
            {
                return NotFound();
            }

            return View(accEmployeeSalary);
        }

        // GET: AccEmployeeSalarys/Create
        public IActionResult Create()
        {
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "EmployeeId", "EmployeeId");
            return View();
        }

        // POST: AccEmployeeSalarys/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("SalaryId,EmployeeId,Dayoff,IssueDate,CurrentSalary,Deduction,DeductionReason,AdvanceRemains,NetSalary,Modifier,LastModified")] AccEmployeeSalary accEmployeeSalary)
        {
            if (ModelState.IsValid)
            {
                _context.Add(accEmployeeSalary);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "EmployeeId", "EmployeeId", accEmployeeSalary.EmployeeId);
            return View(accEmployeeSalary);
        }

        // GET: AccEmployeeSalarys/Edit/5
        public async Task<IActionResult> Edit(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var accEmployeeSalary = await _context.AccEmployeeSalaries.FindAsync(id);
            if (accEmployeeSalary == null)
            {
                return NotFound();
            }
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "EmployeeId", "EmployeeId", accEmployeeSalary.EmployeeId);
            return View(accEmployeeSalary);
        }

        // POST: AccEmployeeSalarys/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(decimal id, [Bind("SalaryId,EmployeeId,Dayoff,IssueDate,CurrentSalary,Deduction,DeductionReason,AdvanceRemains,NetSalary,Modifier,LastModified")] AccEmployeeSalary accEmployeeSalary)
        {
            if (id != accEmployeeSalary.SalaryId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(accEmployeeSalary);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AccEmployeeSalaryExists(accEmployeeSalary.SalaryId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["EmployeeId"] = new SelectList(_context.Employees, "EmployeeId", "EmployeeId", accEmployeeSalary.EmployeeId);
            return View(accEmployeeSalary);
        }

        // GET: AccEmployeeSalarys/Delete/5
        public async Task<IActionResult> Delete(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var accEmployeeSalary = await _context.AccEmployeeSalaries
                .Include(a => a.Employee)
                .FirstOrDefaultAsync(m => m.SalaryId == id);
            if (accEmployeeSalary == null)
            {
                return NotFound();
            }

            return View(accEmployeeSalary);
        }

        // POST: AccEmployeeSalarys/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(decimal id)
        {
            var accEmployeeSalary = await _context.AccEmployeeSalaries.FindAsync(id);
            if (accEmployeeSalary != null)
            {
                _context.AccEmployeeSalaries.Remove(accEmployeeSalary);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AccEmployeeSalaryExists(decimal id)
        {
            return _context.AccEmployeeSalaries.Any(e => e.SalaryId == id);
        }
    }
}
