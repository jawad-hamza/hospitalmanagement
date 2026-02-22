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
    public class TotalAcsController : Controller
    {
        private readonly AppDbContext _context;

        public TotalAcsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: TotalAcs
        public async Task<IActionResult> Index()
        {
            var appDbContext = _context.TotalAcs.Include(t => t.Sale);
            return View(await appDbContext.ToListAsync());
        }

        // GET: TotalAcs/Details/5
        public async Task<IActionResult> Details(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var totalAc = await _context.TotalAcs
                .Include(t => t.Sale)
                .FirstOrDefaultAsync(m => m.SNo == id);
            if (totalAc == null)
            {
                return NotFound();
            }

            return View(totalAc);
        }

        // GET: TotalAcs/Create
        public IActionResult Create()
        {
            ViewData["SaleId"] = new SelectList(_context.InvSales, "SaleId", "SaleId");
            return View();
        }

        // POST: TotalAcs/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("SNo,SaleId,Comession,Tac,Remaining")] TotalAc totalAc)
        {
            if (ModelState.IsValid)
            {
                _context.Add(totalAc);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["SaleId"] = new SelectList(_context.InvSales, "SaleId", "SaleId", totalAc.SaleId);
            return View(totalAc);
        }

        // GET: TotalAcs/Edit/5
        public async Task<IActionResult> Edit(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var totalAc = await _context.TotalAcs.FindAsync(id);
            if (totalAc == null)
            {
                return NotFound();
            }
            ViewData["SaleId"] = new SelectList(_context.InvSales, "SaleId", "SaleId", totalAc.SaleId);
            return View(totalAc);
        }

        // POST: TotalAcs/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(decimal id, [Bind("SNo,SaleId,Comession,Tac,Remaining")] TotalAc totalAc)
        {
            if (id != totalAc.SNo)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(totalAc);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TotalAcExists(totalAc.SNo))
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
            ViewData["SaleId"] = new SelectList(_context.InvSales, "SaleId", "SaleId", totalAc.SaleId);
            return View(totalAc);
        }

        // GET: TotalAcs/Delete/5
        public async Task<IActionResult> Delete(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var totalAc = await _context.TotalAcs
                .Include(t => t.Sale)
                .FirstOrDefaultAsync(m => m.SNo == id);
            if (totalAc == null)
            {
                return NotFound();
            }

            return View(totalAc);
        }

        // POST: TotalAcs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(decimal id)
        {
            var totalAc = await _context.TotalAcs.FindAsync(id);
            if (totalAc != null)
            {
                _context.TotalAcs.Remove(totalAc);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TotalAcExists(decimal id)
        {
            return _context.TotalAcs.Any(e => e.SNo == id);
        }
    }
}
