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
    public class FinancialYearsController : Controller
    {
        private readonly AppDbContext _context;

        public FinancialYearsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: FinancialYears
        public async Task<IActionResult> Index()
        {
            return View(await _context.FinancialYears.ToListAsync());
        }

        // GET: FinancialYears/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var financialYear = await _context.FinancialYears
                .FirstOrDefaultAsync(m => m.FinancialYearId == id);
            if (financialYear == null)
            {
                return NotFound();
            }

            return View(financialYear);
        }

        // GET: FinancialYears/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: FinancialYears/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FinancialYearId,Year,YearName,StartDate,EndDate,Status,DefaultStatus,Lock")] FinancialYear financialYear)
        {
            if (ModelState.IsValid)
            {
                _context.Add(financialYear);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(financialYear);
        }

        // GET: FinancialYears/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var financialYear = await _context.FinancialYears.FindAsync(id);
            if (financialYear == null)
            {
                return NotFound();
            }
            return View(financialYear);
        }

        // POST: FinancialYears/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("FinancialYearId,Year,YearName,StartDate,EndDate,Status,DefaultStatus,Lock")] FinancialYear financialYear)
        {
            if (id != financialYear.FinancialYearId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(financialYear);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FinancialYearExists(financialYear.FinancialYearId))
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
            return View(financialYear);
        }

        // GET: FinancialYears/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var financialYear = await _context.FinancialYears
                .FirstOrDefaultAsync(m => m.FinancialYearId == id);
            if (financialYear == null)
            {
                return NotFound();
            }

            return View(financialYear);
        }

        // POST: FinancialYears/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var financialYear = await _context.FinancialYears.FindAsync(id);
            if (financialYear != null)
            {
                _context.FinancialYears.Remove(financialYear);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool FinancialYearExists(int id)
        {
            return _context.FinancialYears.Any(e => e.FinancialYearId == id);
        }
    }
}
