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
    public class RefHospitalsController : Controller
    {
        private readonly AppDbContext _context;

        public RefHospitalsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: RefHospitals
        public async Task<IActionResult> Index()
        {
            return View(await _context.RefHospitals.ToListAsync());
        }

        // GET: RefHospitals/Details/5
        public async Task<IActionResult> Details(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var refHospital = await _context.RefHospitals
                .FirstOrDefaultAsync(m => m.RhlId == id);
            if (refHospital == null)
            {
                return NotFound();
            }

            return View(refHospital);
        }

        // GET: RefHospitals/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: RefHospitals/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("RhlId,Rhname,Rhaddress,Rhtype,Rhphone")] RefHospital refHospital)
        {
            if (ModelState.IsValid)
            {
                _context.Add(refHospital);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(refHospital);
        }

        // GET: RefHospitals/Edit/5
        public async Task<IActionResult> Edit(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var refHospital = await _context.RefHospitals.FindAsync(id);
            if (refHospital == null)
            {
                return NotFound();
            }
            return View(refHospital);
        }

        // POST: RefHospitals/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(decimal id, [Bind("RhlId,Rhname,Rhaddress,Rhtype,Rhphone")] RefHospital refHospital)
        {
            if (id != refHospital.RhlId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(refHospital);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!RefHospitalExists(refHospital.RhlId))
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
            return View(refHospital);
        }

        // GET: RefHospitals/Delete/5
        public async Task<IActionResult> Delete(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var refHospital = await _context.RefHospitals
                .FirstOrDefaultAsync(m => m.RhlId == id);
            if (refHospital == null)
            {
                return NotFound();
            }

            return View(refHospital);
        }

        // POST: RefHospitals/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(decimal id)
        {
            var refHospital = await _context.RefHospitals.FindAsync(id);
            if (refHospital != null)
            {
                _context.RefHospitals.Remove(refHospital);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool RefHospitalExists(decimal id)
        {
            return _context.RefHospitals.Any(e => e.RhlId == id);
        }
    }
}
