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
    public class SystemLocationsController : Controller
    {
        private readonly AppDbContext _context;

        public SystemLocationsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: SystemLocations
        public async Task<IActionResult> Index()
        {
            return View(await _context.SystemLocations.ToListAsync());
        }

        // GET: SystemLocations/Details/5
        public async Task<IActionResult> Details(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var systemLocation = await _context.SystemLocations
                .FirstOrDefaultAsync(m => m.SystemLocationId == id);
            if (systemLocation == null)
            {
                return NotFound();
            }

            return View(systemLocation);
        }

        // GET: SystemLocations/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: SystemLocations/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("SystemLocationId,SystemLocationName,Satus")] SystemLocation systemLocation)
        {
            if (ModelState.IsValid)
            {
                _context.Add(systemLocation);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(systemLocation);
        }

        // GET: SystemLocations/Edit/5
        public async Task<IActionResult> Edit(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var systemLocation = await _context.SystemLocations.FindAsync(id);
            if (systemLocation == null)
            {
                return NotFound();
            }
            return View(systemLocation);
        }

        // POST: SystemLocations/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(decimal id, [Bind("SystemLocationId,SystemLocationName,Satus")] SystemLocation systemLocation)
        {
            if (id != systemLocation.SystemLocationId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(systemLocation);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SystemLocationExists(systemLocation.SystemLocationId))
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
            return View(systemLocation);
        }

        // GET: SystemLocations/Delete/5
        public async Task<IActionResult> Delete(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var systemLocation = await _context.SystemLocations
                .FirstOrDefaultAsync(m => m.SystemLocationId == id);
            if (systemLocation == null)
            {
                return NotFound();
            }

            return View(systemLocation);
        }

        // POST: SystemLocations/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(decimal id)
        {
            var systemLocation = await _context.SystemLocations.FindAsync(id);
            if (systemLocation != null)
            {
                _context.SystemLocations.Remove(systemLocation);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SystemLocationExists(decimal id)
        {
            return _context.SystemLocations.Any(e => e.SystemLocationId == id);
        }
    }
}
