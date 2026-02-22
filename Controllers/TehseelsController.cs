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
    public class TehseelsController : Controller
    {
        private readonly AppDbContext _context;

        public TehseelsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Tehseels
        public async Task<IActionResult> Index()
        {
            return View(await _context.Tehseels.ToListAsync());
        }

        // GET: Tehseels/Details/5
        public async Task<IActionResult> Details(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tehseel = await _context.Tehseels
                .FirstOrDefaultAsync(m => m.TehId == id);
            if (tehseel == null)
            {
                return NotFound();
            }

            return View(tehseel);
        }

        // GET: Tehseels/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Tehseels/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TehId,TehName,DidtId")] Tehseel tehseel)
        {
            if (ModelState.IsValid)
            {
                _context.Add(tehseel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(tehseel);
        }

        // GET: Tehseels/Edit/5
        public async Task<IActionResult> Edit(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tehseel = await _context.Tehseels.FindAsync(id);
            if (tehseel == null)
            {
                return NotFound();
            }
            return View(tehseel);
        }

        // POST: Tehseels/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(decimal id, [Bind("TehId,TehName,DidtId")] Tehseel tehseel)
        {
            if (id != tehseel.TehId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(tehseel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TehseelExists(tehseel.TehId))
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
            return View(tehseel);
        }

        // GET: Tehseels/Delete/5
        public async Task<IActionResult> Delete(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var tehseel = await _context.Tehseels
                .FirstOrDefaultAsync(m => m.TehId == id);
            if (tehseel == null)
            {
                return NotFound();
            }

            return View(tehseel);
        }

        // POST: Tehseels/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(decimal id)
        {
            var tehseel = await _context.Tehseels.FindAsync(id);
            if (tehseel != null)
            {
                _context.Tehseels.Remove(tehseel);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TehseelExists(decimal id)
        {
            return _context.Tehseels.Any(e => e.TehId == id);
        }
    }
}
