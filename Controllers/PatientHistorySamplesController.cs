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
    public class PatientHistorySamplesController : Controller
    {
        private readonly AppDbContext _context;

        public PatientHistorySamplesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: PatientHistorySamples
        public async Task<IActionResult> Index()
        {
            return View(await _context.PatientHistorySamples.ToListAsync());
        }

        // GET: PatientHistorySamples/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var patientHistorySample = await _context.PatientHistorySamples
                .FirstOrDefaultAsync(m => m.PatientHistoryId == id);
            if (patientHistorySample == null)
            {
                return NotFound();
            }

            return View(patientHistorySample);
        }

        // GET: PatientHistorySamples/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: PatientHistorySamples/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PatientHistoryId,PatientHistorySample1")] PatientHistorySample patientHistorySample)
        {
            if (ModelState.IsValid)
            {
                _context.Add(patientHistorySample);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(patientHistorySample);
        }

        // GET: PatientHistorySamples/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var patientHistorySample = await _context.PatientHistorySamples.FindAsync(id);
            if (patientHistorySample == null)
            {
                return NotFound();
            }
            return View(patientHistorySample);
        }

        // POST: PatientHistorySamples/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PatientHistoryId,PatientHistorySample1")] PatientHistorySample patientHistorySample)
        {
            if (id != patientHistorySample.PatientHistoryId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(patientHistorySample);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PatientHistorySampleExists(patientHistorySample.PatientHistoryId))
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
            return View(patientHistorySample);
        }

        // GET: PatientHistorySamples/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var patientHistorySample = await _context.PatientHistorySamples
                .FirstOrDefaultAsync(m => m.PatientHistoryId == id);
            if (patientHistorySample == null)
            {
                return NotFound();
            }

            return View(patientHistorySample);
        }

        // POST: PatientHistorySamples/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var patientHistorySample = await _context.PatientHistorySamples.FindAsync(id);
            if (patientHistorySample != null)
            {
                _context.PatientHistorySamples.Remove(patientHistorySample);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PatientHistorySampleExists(int id)
        {
            return _context.PatientHistorySamples.Any(e => e.PatientHistoryId == id);
        }
    }
}
