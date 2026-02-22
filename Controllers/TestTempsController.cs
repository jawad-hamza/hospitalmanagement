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
    public class TestTempsController : Controller
    {
        private readonly AppDbContext _context;

        public TestTempsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: TestTemps
        public async Task<IActionResult> Index()
        {
            return View(await _context.TestTemps.ToListAsync());
        }

        // GET: TestTemps/Details/5
        public async Task<IActionResult> Details(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var testTemp = await _context.TestTemps
                .FirstOrDefaultAsync(m => m.TestId == id);
            if (testTemp == null)
            {
                return NotFound();
            }

            return View(testTemp);
        }

        // GET: TestTemps/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: TestTemps/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TestId,TestName,TestFee,LoweLimitr,UpperLimit,ApproxDays,ApproxHour,ApproxMinut,Remarks,Status,DeptId,CatId,TestToolId,Groups,Display,DisplayOnReport,Gsort,MainDeptId")] TestTemp testTemp)
        {
            if (ModelState.IsValid)
            {
                _context.Add(testTemp);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(testTemp);
        }

        // GET: TestTemps/Edit/5
        public async Task<IActionResult> Edit(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var testTemp = await _context.TestTemps.FindAsync(id);
            if (testTemp == null)
            {
                return NotFound();
            }
            return View(testTemp);
        }

        // POST: TestTemps/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(decimal id, [Bind("TestId,TestName,TestFee,LoweLimitr,UpperLimit,ApproxDays,ApproxHour,ApproxMinut,Remarks,Status,DeptId,CatId,TestToolId,Groups,Display,DisplayOnReport,Gsort,MainDeptId")] TestTemp testTemp)
        {
            if (id != testTemp.TestId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(testTemp);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TestTempExists(testTemp.TestId))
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
            return View(testTemp);
        }

        // GET: TestTemps/Delete/5
        public async Task<IActionResult> Delete(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var testTemp = await _context.TestTemps
                .FirstOrDefaultAsync(m => m.TestId == id);
            if (testTemp == null)
            {
                return NotFound();
            }

            return View(testTemp);
        }

        // POST: TestTemps/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(decimal id)
        {
            var testTemp = await _context.TestTemps.FindAsync(id);
            if (testTemp != null)
            {
                _context.TestTemps.Remove(testTemp);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TestTempExists(decimal id)
        {
            return _context.TestTemps.Any(e => e.TestId == id);
        }
    }
}
