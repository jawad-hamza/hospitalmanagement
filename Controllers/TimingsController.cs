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
    public class TimingsController : Controller
    {
        private readonly AppDbContext _context;

        public TimingsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Timings
        public async Task<IActionResult> Index()
        {
            return View(await _context.Timings.ToListAsync());
        }

        // GET: Timings/Details/5
        public async Task<IActionResult> Details(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var timing = await _context.Timings
                .FirstOrDefaultAsync(m => m.TmId == id);
            if (timing == null)
            {
                return NotFound();
            }

            return View(timing);
        }

        // GET: Timings/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Timings/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TmId,TmName,Discreption,Status")] Timing timing)
        {
            if (ModelState.IsValid)
            {
                _context.Add(timing);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(timing);
        }

        // GET: Timings/Edit/5
        public async Task<IActionResult> Edit(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var timing = await _context.Timings.FindAsync(id);
            if (timing == null)
            {
                return NotFound();
            }
            return View(timing);
        }

        // POST: Timings/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(decimal id, [Bind("TmId,TmName,Discreption,Status")] Timing timing)
        {
            if (id != timing.TmId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(timing);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TimingExists(timing.TmId))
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
            return View(timing);
        }

        // GET: Timings/Delete/5
        public async Task<IActionResult> Delete(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var timing = await _context.Timings
                .FirstOrDefaultAsync(m => m.TmId == id);
            if (timing == null)
            {
                return NotFound();
            }

            return View(timing);
        }

        // POST: Timings/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(decimal id)
        {
            var timing = await _context.Timings.FindAsync(id);
            if (timing != null)
            {
                _context.Timings.Remove(timing);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TimingExists(decimal id)
        {
            return _context.Timings.Any(e => e.TmId == id);
        }
    }
}
