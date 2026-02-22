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
    public class PatientPlanSamplesController : Controller
    {
        private readonly AppDbContext _context;

        public PatientPlanSamplesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: PatientPlanSamples
        public async Task<IActionResult> Index()
        {
            return View(await _context.PatientPlanSamples.ToListAsync());
        }

        // GET: PatientPlanSamples/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var patientPlanSample = await _context.PatientPlanSamples
                .FirstOrDefaultAsync(m => m.PatientPlanId == id);
            if (patientPlanSample == null)
            {
                return NotFound();
            }

            return View(patientPlanSample);
        }

        // GET: PatientPlanSamples/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: PatientPlanSamples/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PatientPlanId,PatientPlanSample1")] PatientPlanSample patientPlanSample)
        {
            if (ModelState.IsValid)
            {
                _context.Add(patientPlanSample);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(patientPlanSample);
        }

        // GET: PatientPlanSamples/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var patientPlanSample = await _context.PatientPlanSamples.FindAsync(id);
            if (patientPlanSample == null)
            {
                return NotFound();
            }
            return View(patientPlanSample);
        }

        // POST: PatientPlanSamples/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PatientPlanId,PatientPlanSample1")] PatientPlanSample patientPlanSample)
        {
            if (id != patientPlanSample.PatientPlanId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(patientPlanSample);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PatientPlanSampleExists(patientPlanSample.PatientPlanId))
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
            return View(patientPlanSample);
        }

        // GET: PatientPlanSamples/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var patientPlanSample = await _context.PatientPlanSamples
                .FirstOrDefaultAsync(m => m.PatientPlanId == id);
            if (patientPlanSample == null)
            {
                return NotFound();
            }

            return View(patientPlanSample);
        }

        // POST: PatientPlanSamples/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var patientPlanSample = await _context.PatientPlanSamples.FindAsync(id);
            if (patientPlanSample != null)
            {
                _context.PatientPlanSamples.Remove(patientPlanSample);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PatientPlanSampleExists(int id)
        {
            return _context.PatientPlanSamples.Any(e => e.PatientPlanId == id);
        }
    }
}
