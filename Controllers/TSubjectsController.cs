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
    public class TSubjectsController : Controller
    {
        private readonly AppDbContext _context;

        public TSubjectsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: TSubjects
        public async Task<IActionResult> Index()
        {
            return View(await _context.TSubjects.ToListAsync());
        }

        // GET: TSubjects/Details/5
        public async Task<IActionResult> Details(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tSubject = await _context.TSubjects
                .FirstOrDefaultAsync(m => m.SNo == id);
            if (tSubject == null)
            {
                return NotFound();
            }

            return View(tSubject);
        }

        // GET: TSubjects/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: TSubjects/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("SNo,EmployeeId,SubjectName")] TSubject tSubject)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tSubject);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(tSubject);
        }

        // GET: TSubjects/Edit/5
        public async Task<IActionResult> Edit(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tSubject = await _context.TSubjects.FindAsync(id);
            if (tSubject == null)
            {
                return NotFound();
            }
            return View(tSubject);
        }

        // POST: TSubjects/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(decimal id, [Bind("SNo,EmployeeId,SubjectName")] TSubject tSubject)
        {
            if (id != tSubject.SNo)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tSubject);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TSubjectExists(tSubject.SNo))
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
            return View(tSubject);
        }

        // GET: TSubjects/Delete/5
        public async Task<IActionResult> Delete(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tSubject = await _context.TSubjects
                .FirstOrDefaultAsync(m => m.SNo == id);
            if (tSubject == null)
            {
                return NotFound();
            }

            return View(tSubject);
        }

        // POST: TSubjects/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(decimal id)
        {
            var tSubject = await _context.TSubjects.FindAsync(id);
            if (tSubject != null)
            {
                _context.TSubjects.Remove(tSubject);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TSubjectExists(decimal id)
        {
            return _context.TSubjects.Any(e => e.SNo == id);
        }
    }
}
