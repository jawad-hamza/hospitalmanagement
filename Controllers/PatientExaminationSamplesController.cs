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
    public class PatientExaminationSamplesController : Controller
    {
        private readonly AppDbContext _context;

        public PatientExaminationSamplesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: PatientExaminationSamples
        public async Task<IActionResult> Index()
        {
            return View(await _context.PatientExaminationSamples.ToListAsync());
        }

        // GET: PatientExaminationSamples/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var patientExaminationSample = await _context.PatientExaminationSamples
                .FirstOrDefaultAsync(m => m.PatientExaminationId == id);
            if (patientExaminationSample == null)
            {
                return NotFound();
            }

            return View(patientExaminationSample);
        }

        // GET: PatientExaminationSamples/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: PatientExaminationSamples/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PatientExaminationId,PatientExaminationSample1")] PatientExaminationSample patientExaminationSample)
        {
            if (ModelState.IsValid)
            {
                _context.Add(patientExaminationSample);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(patientExaminationSample);
        }

        // GET: PatientExaminationSamples/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var patientExaminationSample = await _context.PatientExaminationSamples.FindAsync(id);
            if (patientExaminationSample == null)
            {
                return NotFound();
            }
            return View(patientExaminationSample);
        }

        // POST: PatientExaminationSamples/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("PatientExaminationId,PatientExaminationSample1")] PatientExaminationSample patientExaminationSample)
        {
            if (id != patientExaminationSample.PatientExaminationId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(patientExaminationSample);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!PatientExaminationSampleExists(patientExaminationSample.PatientExaminationId))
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
            return View(patientExaminationSample);
        }

        // GET: PatientExaminationSamples/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var patientExaminationSample = await _context.PatientExaminationSamples
                .FirstOrDefaultAsync(m => m.PatientExaminationId == id);
            if (patientExaminationSample == null)
            {
                return NotFound();
            }

            return View(patientExaminationSample);
        }

        // POST: PatientExaminationSamples/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var patientExaminationSample = await _context.PatientExaminationSamples.FindAsync(id);
            if (patientExaminationSample != null)
            {
                _context.PatientExaminationSamples.Remove(patientExaminationSample);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool PatientExaminationSampleExists(int id)
        {
            return _context.PatientExaminationSamples.Any(e => e.PatientExaminationId == id);
        }
    }
}
