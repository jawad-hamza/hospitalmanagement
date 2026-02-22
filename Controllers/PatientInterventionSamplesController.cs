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
    public class PatientInterventionSamplesController : Controller
    {
        private readonly AppDbContext _context;

        public PatientInterventionSamplesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: PatientInterventionSamples
        public async Task<IActionResult> Index()
        {
            return View(await _context.PatientInterventionSamples.ToListAsync());
        }

        // GET: PatientInterventionSamples/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var patientInterventionSample = await _context.PatientInterventionSamples
                .FirstOrDefaultAsync(m => m.PatientInterventionId == id);
            if (patientInterventionSample == null)
            {
                return NotFound();
            }

            return View(patientInterventionSample);
        }

        // GET: PatientInterventionSamples/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: PatientInterventionSamples/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PatientInterventionId,PatientInterventionSample1")] PatientInterventionSample patientInterventionSample)
        {
            if (ModelState.IsValid)
            {
                _context.Add(patientInterventionSample);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(patientInterventionSample);
        }

        // GET: PatientInterventionSamples/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var patientInterventionSample = await _context.PatientInterventionSamples.FindAsync(id);
            if (patientInterventionSample == null)
            {
                return NotFound();
            }
            return View(patientInterventionSample);
        }

        // POST: PatientInterventionSamples/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PatientInterventionId,PatientInterventionSample1")] PatientInterventionSample patientInterventionSample)
        {
            if (id != patientInterventionSample.PatientInterventionId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(patientInterventionSample);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PatientInterventionSampleExists(patientInterventionSample.PatientInterventionId))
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
            return View(patientInterventionSample);
        }

        // GET: PatientInterventionSamples/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var patientInterventionSample = await _context.PatientInterventionSamples
                .FirstOrDefaultAsync(m => m.PatientInterventionId == id);
            if (patientInterventionSample == null)
            {
                return NotFound();
            }

            return View(patientInterventionSample);
        }

        // POST: PatientInterventionSamples/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var patientInterventionSample = await _context.PatientInterventionSamples.FindAsync(id);
            if (patientInterventionSample != null)
            {
                _context.PatientInterventionSamples.Remove(patientInterventionSample);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PatientInterventionSampleExists(int id)
        {
            return _context.PatientInterventionSamples.Any(e => e.PatientInterventionId == id);
        }
    }
}
