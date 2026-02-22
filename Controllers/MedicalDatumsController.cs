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
    public class MedicalDatumsController : Controller
    {
        private readonly AppDbContext _context;

        public MedicalDatumsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: MedicalDatums
        public async Task<IActionResult> Index()
        {
            return View(await _context.MedicalData.ToListAsync());
        }

        // GET: MedicalDatums/Details/5
        public async Task<IActionResult> Details(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var medicalDatum = await _context.MedicalData
                .FirstOrDefaultAsync(m => m.Mdid == id);
            if (medicalDatum == null)
            {
                return NotFound();
            }

            return View(medicalDatum);
        }

        // GET: MedicalDatums/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: MedicalDatums/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Mdid,PatientId,AppId,History,Examination,Diagnose,Intervention,Plan,Treatment,CheckupDate,Status,Remarks,Antinatel,Lmp,Edd,Weeks,Gravidity,Parity,TestRecom,AntRemarks,Delivery,DeliveryType,BabyGender,AC,DeliveryDate,Complications,DeliveryRemarks,TreatedBy,Misc")] MedicalDatum medicalDatum)
        {
            if (ModelState.IsValid)
            {
                _context.Add(medicalDatum);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(medicalDatum);
        }

        // GET: MedicalDatums/Edit/5
        public async Task<IActionResult> Edit(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var medicalDatum = await _context.MedicalData.FindAsync(id);
            if (medicalDatum == null)
            {
                return NotFound();
            }
            return View(medicalDatum);
        }

        // POST: MedicalDatums/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(decimal id, [Bind("Mdid,PatientId,AppId,History,Examination,Diagnose,Intervention,Plan,Treatment,CheckupDate,Status,Remarks,Antinatel,Lmp,Edd,Weeks,Gravidity,Parity,TestRecom,AntRemarks,Delivery,DeliveryType,BabyGender,AC,DeliveryDate,Complications,DeliveryRemarks,TreatedBy,Misc")] MedicalDatum medicalDatum)
        {
            if (id != medicalDatum.Mdid)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(medicalDatum);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MedicalDatumExists(medicalDatum.Mdid))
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
            return View(medicalDatum);
        }

        // GET: MedicalDatums/Delete/5
        public async Task<IActionResult> Delete(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var medicalDatum = await _context.MedicalData
                .FirstOrDefaultAsync(m => m.Mdid == id);
            if (medicalDatum == null)
            {
                return NotFound();
            }

            return View(medicalDatum);
        }

        // POST: MedicalDatums/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(decimal id)
        {
            var medicalDatum = await _context.MedicalData.FindAsync(id);
            if (medicalDatum != null)
            {
                _context.MedicalData.Remove(medicalDatum);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MedicalDatumExists(decimal id)
        {
            return _context.MedicalData.Any(e => e.Mdid == id);
        }
    }
}
