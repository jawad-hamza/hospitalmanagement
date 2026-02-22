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
    public class InvPurchasedItemsController : Controller
    {
        private readonly AppDbContext _context;

        public InvPurchasedItemsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: InvPurchasedItems
        public async Task<IActionResult> Index()
        {
            var appDbContext = _context.InvPurchasedItems.Include(i => i.Purchase);
            return View(await appDbContext.ToListAsync());
        }

        // GET: InvPurchasedItems/Details/5
        public async Task<IActionResult> Details(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var invPurchasedItem = await _context.InvPurchasedItems
                .Include(i => i.Purchase)
                .FirstOrDefaultAsync(m => m.EntryId == id);
            if (invPurchasedItem == null)
            {
                return NotFound();
            }

            return View(invPurchasedItem);
        }

        // GET: InvPurchasedItems/Create
        public IActionResult Create()
        {
            ViewData["PurchaseId"] = new SelectList(_context.InvPurchases, "PurchaseId", "PurchaseId");
            return View();
        }

        // POST: InvPurchasedItems/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EntryId,PurchaseId,ItemId,ItemName,Sno,Qty,UnitPrice,Discount,PurchaseType,Warranty,Quality,NetPrice,BatchNo,Expiry,Bonus,Margin")] InvPurchasedItem invPurchasedItem)
        {
            if (ModelState.IsValid)
            {
                _context.Add(invPurchasedItem);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["PurchaseId"] = new SelectList(_context.InvPurchases, "PurchaseId", "PurchaseId", invPurchasedItem.PurchaseId);
            return View(invPurchasedItem);
        }

        // GET: InvPurchasedItems/Edit/5
        public async Task<IActionResult> Edit(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var invPurchasedItem = await _context.InvPurchasedItems.FindAsync(id);
            if (invPurchasedItem == null)
            {
                return NotFound();
            }
            ViewData["PurchaseId"] = new SelectList(_context.InvPurchases, "PurchaseId", "PurchaseId", invPurchasedItem.PurchaseId);
            return View(invPurchasedItem);
        }

        // POST: InvPurchasedItems/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(decimal id, [Bind("EntryId,PurchaseId,ItemId,ItemName,Sno,Qty,UnitPrice,Discount,PurchaseType,Warranty,Quality,NetPrice,BatchNo,Expiry,Bonus,Margin")] InvPurchasedItem invPurchasedItem)
        {
            if (id != invPurchasedItem.EntryId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(invPurchasedItem);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!InvPurchasedItemExists(invPurchasedItem.EntryId))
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
            ViewData["PurchaseId"] = new SelectList(_context.InvPurchases, "PurchaseId", "PurchaseId", invPurchasedItem.PurchaseId);
            return View(invPurchasedItem);
        }

        // GET: InvPurchasedItems/Delete/5
        public async Task<IActionResult> Delete(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var invPurchasedItem = await _context.InvPurchasedItems
                .Include(i => i.Purchase)
                .FirstOrDefaultAsync(m => m.EntryId == id);
            if (invPurchasedItem == null)
            {
                return NotFound();
            }

            return View(invPurchasedItem);
        }

        // POST: InvPurchasedItems/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(decimal id)
        {
            var invPurchasedItem = await _context.InvPurchasedItems.FindAsync(id);
            if (invPurchasedItem != null)
            {
                _context.InvPurchasedItems.Remove(invPurchasedItem);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool InvPurchasedItemExists(decimal id)
        {
            return _context.InvPurchasedItems.Any(e => e.EntryId == id);
        }
    }
}
