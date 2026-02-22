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
    public class InvItemsController : Controller
    {
        private readonly AppDbContext _context;

        public InvItemsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: InvItems
        public async Task<IActionResult> Index()
        {
            var appDbContext = _context.InvItems.Include(i => i.Location);
            return View(await appDbContext.ToListAsync());
        }

        // GET: InvItems/Details/5
        public async Task<IActionResult> Details(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var invItem = await _context.InvItems
                .Include(i => i.Location)
                .FirstOrDefaultAsync(m => m.ItemId == id);
            if (invItem == null)
            {
                return NotFound();
            }

            return View(invItem);
        }

        // GET: InvItems/Create
        public IActionResult Create()
        {
            ViewData["LocationId"] = new SelectList(_context.Locations, "LocId", "LocId");
            return View();
        }

        // POST: InvItems/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ItemId,ItemNo,ItemName,CategoryId,CompanyId,RecentUnitPrice,Purchaseprice,Unit,Alertstock,OpeningStock,PackUnit,Active,LocationId,Remarks,Saleprice2,Purchaseprice2,Usercode,PackingCost,Mfgdate,Expiry,RetailPrice")] InvItem invItem)
        {
            if (ModelState.IsValid)
            {
                _context.Add(invItem);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["LocationId"] = new SelectList(_context.Locations, "LocId", "LocId", invItem.LocationId);
            return View(invItem);
        }

        // GET: InvItems/Edit/5
        public async Task<IActionResult> Edit(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var invItem = await _context.InvItems.FindAsync(id);
            if (invItem == null)
            {
                return NotFound();
            }
            ViewData["LocationId"] = new SelectList(_context.Locations, "LocId", "LocId", invItem.LocationId);
            return View(invItem);
        }

        // POST: InvItems/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(decimal id, [Bind("ItemId,ItemNo,ItemName,CategoryId,CompanyId,RecentUnitPrice,Purchaseprice,Unit,Alertstock,OpeningStock,PackUnit,Active,LocationId,Remarks,Saleprice2,Purchaseprice2,Usercode,PackingCost,Mfgdate,Expiry,RetailPrice")] InvItem invItem)
        {
            if (id != invItem.ItemId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(invItem);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!InvItemExists(invItem.ItemId))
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
            ViewData["LocationId"] = new SelectList(_context.Locations, "LocId", "LocId", invItem.LocationId);
            return View(invItem);
        }

        // GET: InvItems/Delete/5
        public async Task<IActionResult> Delete(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var invItem = await _context.InvItems
                .Include(i => i.Location)
                .FirstOrDefaultAsync(m => m.ItemId == id);
            if (invItem == null)
            {
                return NotFound();
            }

            return View(invItem);
        }

        // POST: InvItems/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(decimal id)
        {
            var invItem = await _context.InvItems.FindAsync(id);
            if (invItem != null)
            {
                _context.InvItems.Remove(invItem);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool InvItemExists(decimal id)
        {
            return _context.InvItems.Any(e => e.ItemId == id);
        }
    }
}
