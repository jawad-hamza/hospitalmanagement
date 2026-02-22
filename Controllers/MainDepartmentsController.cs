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
    public class MainDepartmentsController : Controller
    {
        private readonly AppDbContext _context;

        public MainDepartmentsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: MainDepartments
        public async Task<IActionResult> Index()
        {
            return View(await _context.MainDepartments.ToListAsync());
        }

        // GET: MainDepartments/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mainDepartment = await _context.MainDepartments
                .FirstOrDefaultAsync(m => m.MaidDepartmentId == id);
            if (mainDepartment == null)
            {
                return NotFound();
            }

            return View(mainDepartment);
        }

        // GET: MainDepartments/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: MainDepartments/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MaidDepartmentId,MainDepartmentName,MainDepartmentStatus")] MainDepartment mainDepartment)
        {
            if (ModelState.IsValid)
            {
                _context.Add(mainDepartment);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(mainDepartment);
        }

        // GET: MainDepartments/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mainDepartment = await _context.MainDepartments.FindAsync(id);
            if (mainDepartment == null)
            {
                return NotFound();
            }
            return View(mainDepartment);
        }

        // POST: MainDepartments/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MaidDepartmentId,MainDepartmentName,MainDepartmentStatus")] MainDepartment mainDepartment)
        {
            if (id != mainDepartment.MaidDepartmentId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(mainDepartment);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MainDepartmentExists(mainDepartment.MaidDepartmentId))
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
            return View(mainDepartment);
        }

        // GET: MainDepartments/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var mainDepartment = await _context.MainDepartments
                .FirstOrDefaultAsync(m => m.MaidDepartmentId == id);
            if (mainDepartment == null)
            {
                return NotFound();
            }

            return View(mainDepartment);
        }

        // POST: MainDepartments/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var mainDepartment = await _context.MainDepartments.FindAsync(id);
            if (mainDepartment != null)
            {
                _context.MainDepartments.Remove(mainDepartment);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MainDepartmentExists(int id)
        {
            return _context.MainDepartments.Any(e => e.MaidDepartmentId == id);
        }
    }
}
