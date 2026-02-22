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
    public class PatientDiagnosisSamplesController : Controller
    {
        private readonly AppDbContext _context;

        public PatientDiagnosisSamplesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: PatientDiagnosisSamples
        public async Task<IActionResult> Index()
        {
            return View(await _context.PatientDiagnosisSamples.ToListAsync());
        }

        // GET: PatientDiagnosisSamples/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var patientDiagnosisSample = await _context.PatientDiagnosisSamples
                .FirstOrDefaultAsync(m => m.PatientDiagnosisId == id);
            if (patientDiagnosisSample == null)
            {
                return NotFound();
            }

            return View(patientDiagnosisSample);
        }

        // GET: PatientDiagnosisSamples/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: PatientDiagnosisSamples/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PatientDiagnosisId,PatientDiagnosisSample1")] PatientDiagnosisSample patientDiagnosisSample)
        {
            if (ModelState.IsValid)
            {
                _context.Add(patientDiagnosisSample);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(patientDiagnosisSample);
        }

        // GET: PatientDiagnosisSamples/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var patientDiagnosisSample = await _context.PatientDiagnosisSamples.FindAsync(id);
            if (patientDiagnosisSample == null)
            {
                return NotFound();
            }
            return View(patientDiagnosisSample);
        }

        // POST: PatientDiagnosisSamples/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PatientDiagnosisId,PatientDiagnosisSample1")] PatientDiagnosisSample patientDiagnosisSample)
        {
            if (id != patientDiagnosisSample.PatientDiagnosisId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(patientDiagnosisSample);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PatientDiagnosisSampleExists(patientDiagnosisSample.PatientDiagnosisId))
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
            return View(patientDiagnosisSample);
        }

        // GET: PatientDiagnosisSamples/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var patientDiagnosisSample = await _context.PatientDiagnosisSamples
                .FirstOrDefaultAsync(m => m.PatientDiagnosisId == id);
            if (patientDiagnosisSample == null)
            {
                return NotFound();
            }

            return View(patientDiagnosisSample);
        }

        // POST: PatientDiagnosisSamples/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var patientDiagnosisSample = await _context.PatientDiagnosisSamples.FindAsync(id);
            if (patientDiagnosisSample != null)
            {
                _context.PatientDiagnosisSamples.Remove(patientDiagnosisSample);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PatientDiagnosisSampleExists(int id)
        {
            return _context.PatientDiagnosisSamples.Any(e => e.PatientDiagnosisId == id);
        }
    }
}
