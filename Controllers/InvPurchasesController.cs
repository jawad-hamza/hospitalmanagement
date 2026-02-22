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
    public class InvPurchasesController : Controller
    {
        private readonly AppDbContext _context;

        public InvPurchasesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: InvPurchases
        public async Task<IActionResult> Index()
        {
            return View(await _context.InvPurchases.ToListAsync());
        }

        // GET: InvPurchases/Details/5
        public async Task<IActionResult> Details(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var invPurchase = await _context.InvPurchases
                .FirstOrDefaultAsync(m => m.PurchaseId == id);
            if (invPurchase == null)
            {
                return NotFound();
            }

            return View(invPurchase);
        }

        // GET: InvPurchases/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: InvPurchases/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("PurchaseId,SupplierId,PurchaseDate,Modifier,LastModified,DealingPerson,OrderOrpurchase,Payment,Commesion,Posted")] InvPurchase invPurchase)
        {
            if (ModelState.IsValid)
            {
                _context.Add(invPurchase);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(invPurchase);
        }

        // GET: InvPurchases/Edit/5
        public async Task<IActionResult> Edit(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var invPurchase = await _context.InvPurchases.FindAsync(id);
            if (invPurchase == null)
            {
                return NotFound();
            }
            return View(invPurchase);
        }

        // POST: InvPurchases/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(decimal id, [Bind("PurchaseId,SupplierId,PurchaseDate,Modifier,LastModified,DealingPerson,OrderOrpurchase,Payment,Commesion,Posted")] InvPurchase invPurchase)
        {
            if (id != invPurchase.PurchaseId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(invPurchase);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!InvPurchaseExists(invPurchase.PurchaseId))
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
            return View(invPurchase);
        }

        // GET: InvPurchases/Delete/5
        public async Task<IActionResult> Delete(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var invPurchase = await _context.InvPurchases
                .FirstOrDefaultAsync(m => m.PurchaseId == id);
            if (invPurchase == null)
            {
                return NotFound();
            }

            return View(invPurchase);
        }

        // POST: InvPurchases/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(decimal id)
        {
            var invPurchase = await _context.InvPurchases.FindAsync(id);
            if (invPurchase != null)
            {
                _context.InvPurchases.Remove(invPurchase);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool InvPurchaseExists(decimal id)
        {
            return _context.InvPurchases.Any(e => e.PurchaseId == id);
        }
    }
}
