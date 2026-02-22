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
    public class AntenatalTestsController : Controller
    {
        private readonly AppDbContext _context;

        public AntenatalTestsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: AntenatalTests
        public async Task<IActionResult> Index()
        {
            return View(await _context.AntenatalTests.ToListAsync());
        }

        // GET: AntenatalTests/Details/5
        public async Task<IActionResult> Details(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var antenatalTest = await _context.AntenatalTests
                .FirstOrDefaultAsync(m => m.Atid == id);
            if (antenatalTest == null)
            {
                return NotFound();
            }

            return View(antenatalTest);
        }

        // GET: AntenatalTests/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: AntenatalTests/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Atid,Atname,Status")] AntenatalTest antenatalTest)
        {
            if (ModelState.IsValid)
            {
                _context.Add(antenatalTest);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(antenatalTest);
        }

        // GET: AntenatalTests/Edit/5
        public async Task<IActionResult> Edit(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var antenatalTest = await _context.AntenatalTests.FindAsync(id);
            if (antenatalTest == null)
            {
                return NotFound();
            }
            return View(antenatalTest);
        }

        // POST: AntenatalTests/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(decimal id, [Bind("Atid,Atname,Status")] AntenatalTest antenatalTest)
        {
            if (id != antenatalTest.Atid)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(antenatalTest);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AntenatalTestExists(antenatalTest.Atid))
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
            return View(antenatalTest);
        }

        // GET: AntenatalTests/Delete/5
        public async Task<IActionResult> Delete(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var antenatalTest = await _context.AntenatalTests
                .FirstOrDefaultAsync(m => m.Atid == id);
            if (antenatalTest == null)
            {
                return NotFound();
            }

            return View(antenatalTest);
        }

        // POST: AntenatalTests/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(decimal id)
        {
            var antenatalTest = await _context.AntenatalTests.FindAsync(id);
            if (antenatalTest != null)
            {
                _context.AntenatalTests.Remove(antenatalTest);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AntenatalTestExists(decimal id)
        {
            return _context.AntenatalTests.Any(e => e.Atid == id);
        }
    }
}
