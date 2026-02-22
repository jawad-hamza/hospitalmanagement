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
    public class InvSaledItemsController : Controller
    {
        private readonly AppDbContext _context;

        public InvSaledItemsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: InvSaledItems
        public async Task<IActionResult> Index()
        {
            var appDbContext = _context.InvSaledItems.Include(i => i.Sale);
            return View(await appDbContext.ToListAsync());
        }

        // GET: InvSaledItems/Details/5
        public async Task<IActionResult> Details(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var invSaledItem = await _context.InvSaledItems
                .Include(i => i.Sale)
                .FirstOrDefaultAsync(m => m.EntryId == id);
            if (invSaledItem == null)
            {
                return NotFound();
            }

            return View(invSaledItem);
        }

        // GET: InvSaledItems/Create
        public IActionResult Create()
        {
            ViewData["SaleId"] = new SelectList(_context.InvSales, "SaleId", "SaleId");
            return View();
        }

        // POST: InvSaledItems/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EntryId,SaleId,ItemId,ItemName,Sno,Qty,UnitPrice,UnitSalePrice,Discount,SaleType,Particulars,Warranty,NetPrice")] InvSaledItem invSaledItem)
        {
            if (ModelState.IsValid)
            {
                _context.Add(invSaledItem);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["SaleId"] = new SelectList(_context.InvSales, "SaleId", "SaleId", invSaledItem.SaleId);
            return View(invSaledItem);
        }

        // GET: InvSaledItems/Edit/5
        public async Task<IActionResult> Edit(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var invSaledItem = await _context.InvSaledItems.FindAsync(id);
            if (invSaledItem == null)
            {
                return NotFound();
            }
            ViewData["SaleId"] = new SelectList(_context.InvSales, "SaleId", "SaleId", invSaledItem.SaleId);
            return View(invSaledItem);
        }

        // POST: InvSaledItems/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(decimal id, [Bind("EntryId,SaleId,ItemId,ItemName,Sno,Qty,UnitPrice,UnitSalePrice,Discount,SaleType,Particulars,Warranty,NetPrice")] InvSaledItem invSaledItem)
        {
            if (id != invSaledItem.EntryId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(invSaledItem);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!InvSaledItemExists(invSaledItem.EntryId))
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
            ViewData["SaleId"] = new SelectList(_context.InvSales, "SaleId", "SaleId", invSaledItem.SaleId);
            return View(invSaledItem);
        }

        // GET: InvSaledItems/Delete/5
        public async Task<IActionResult> Delete(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var invSaledItem = await _context.InvSaledItems
                .Include(i => i.Sale)
                .FirstOrDefaultAsync(m => m.EntryId == id);
            if (invSaledItem == null)
            {
                return NotFound();
            }

            return View(invSaledItem);
        }

        // POST: InvSaledItems/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(decimal id)
        {
            var invSaledItem = await _context.InvSaledItems.FindAsync(id);
            if (invSaledItem != null)
            {
                _context.InvSaledItems.Remove(invSaledItem);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool InvSaledItemExists(decimal id)
        {
            return _context.InvSaledItems.Any(e => e.EntryId == id);
        }
    }
}
