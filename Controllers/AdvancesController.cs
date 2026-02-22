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
    public class AdvancesController : Controller
    {
        private readonly AppDbContext _context;

        public AdvancesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Advances
        public async Task<IActionResult> Index()
        {
            return View(await _context.Advances.ToListAsync());
        }

        // GET: Advances/Details/5
        public async Task<IActionResult> Details(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var advance = await _context.Advances
                .FirstOrDefaultAsync(m => m.SNo == id);
            if (advance == null)
            {
                return NotFound();
            }

            return View(advance);
        }

        // GET: Advances/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Advances/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("SNo,EmployeeId,CurrentSalary,DaysOff,Advance1,Deduction,NetSalary,Status,Date,Modifier,LastModified")] Advance advance)
        {
            if (ModelState.IsValid)
            {
                _context.Add(advance);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(advance);
        }

        // GET: Advances/Edit/5
        public async Task<IActionResult> Edit(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var advance = await _context.Advances.FindAsync(id);
            if (advance == null)
            {
                return NotFound();
            }
            return View(advance);
        }

        // POST: Advances/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(decimal id, [Bind("SNo,EmployeeId,CurrentSalary,DaysOff,Advance1,Deduction,NetSalary,Status,Date,Modifier,LastModified")] Advance advance)
        {
            if (id != advance.SNo)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(advance);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AdvanceExists(advance.SNo))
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
            return View(advance);
        }

        // GET: Advances/Delete/5
        public async Task<IActionResult> Delete(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var advance = await _context.Advances
                .FirstOrDefaultAsync(m => m.SNo == id);
            if (advance == null)
            {
                return NotFound();
            }

            return View(advance);
        }

        // POST: Advances/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(decimal id)
        {
            var advance = await _context.Advances.FindAsync(id);
            if (advance != null)
            {
                _context.Advances.Remove(advance);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AdvanceExists(decimal id)
        {
            return _context.Advances.Any(e => e.SNo == id);
        }
    }
}
