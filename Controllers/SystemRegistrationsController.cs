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
    public class SystemRegistrationsController : Controller
    {
        private readonly AppDbContext _context;

        public SystemRegistrationsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: SystemRegistrations
        public async Task<IActionResult> Index()
        {
            var appDbContext = _context.SystemRegistrations.Include(s => s.SystemLocation);
            return View(await appDbContext.ToListAsync());
        }

        // GET: SystemRegistrations/Details/5
        public async Task<IActionResult> Details(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var systemRegistration = await _context.SystemRegistrations
                .Include(s => s.SystemLocation)
                .FirstOrDefaultAsync(m => m.SregId == id);
            if (systemRegistration == null)
            {
                return NotFound();
            }

            return View(systemRegistration);
        }

        // GET: SystemRegistrations/Create
        public IActionResult Create()
        {
            ViewData["SystemLocationId"] = new SelectList(_context.SystemLocations, "SystemLocationId", "SystemLocationId");
            return View();
        }

        // POST: SystemRegistrations/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("SregId,SystemNam,SystemMac,RegDate,RegBy,Status,SystemLocationId,License")] SystemRegistration systemRegistration)
        {
            if (ModelState.IsValid)
            {
                _context.Add(systemRegistration);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["SystemLocationId"] = new SelectList(_context.SystemLocations, "SystemLocationId", "SystemLocationId", systemRegistration.SystemLocationId);
            return View(systemRegistration);
        }

        // GET: SystemRegistrations/Edit/5
        public async Task<IActionResult> Edit(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var systemRegistration = await _context.SystemRegistrations.FindAsync(id);
            if (systemRegistration == null)
            {
                return NotFound();
            }
            ViewData["SystemLocationId"] = new SelectList(_context.SystemLocations, "SystemLocationId", "SystemLocationId", systemRegistration.SystemLocationId);
            return View(systemRegistration);
        }

        // POST: SystemRegistrations/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(decimal id, [Bind("SregId,SystemNam,SystemMac,RegDate,RegBy,Status,SystemLocationId,License")] SystemRegistration systemRegistration)
        {
            if (id != systemRegistration.SregId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(systemRegistration);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SystemRegistrationExists(systemRegistration.SregId))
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
            ViewData["SystemLocationId"] = new SelectList(_context.SystemLocations, "SystemLocationId", "SystemLocationId", systemRegistration.SystemLocationId);
            return View(systemRegistration);
        }

        // GET: SystemRegistrations/Delete/5
        public async Task<IActionResult> Delete(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var systemRegistration = await _context.SystemRegistrations
                .Include(s => s.SystemLocation)
                .FirstOrDefaultAsync(m => m.SregId == id);
            if (systemRegistration == null)
            {
                return NotFound();
            }

            return View(systemRegistration);
        }

        // POST: SystemRegistrations/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(decimal id)
        {
            var systemRegistration = await _context.SystemRegistrations.FindAsync(id);
            if (systemRegistration != null)
            {
                _context.SystemRegistrations.Remove(systemRegistration);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SystemRegistrationExists(decimal id)
        {
            return _context.SystemRegistrations.Any(e => e.SregId == id);
        }
    }
}
