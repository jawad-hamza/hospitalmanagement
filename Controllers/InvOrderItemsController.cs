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
    public class InvOrderItemsController : Controller
    {
        private readonly AppDbContext _context;

        public InvOrderItemsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: InvOrderItems
        public async Task<IActionResult> Index()
        {
            var appDbContext = _context.InvOrderItems.Include(i => i.VidNavigation);
            return View(await appDbContext.ToListAsync());
        }

        // GET: InvOrderItems/Details/5
        public async Task<IActionResult> Details(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var invOrderItem = await _context.InvOrderItems
                .Include(i => i.VidNavigation)
                .FirstOrDefaultAsync(m => m.EntryId == id);
            if (invOrderItem == null)
            {
                return NotFound();
            }

            return View(invOrderItem);
        }

        // GET: InvOrderItems/Create
        public IActionResult Create()
        {
            ViewData["Vid"] = new SelectList(_context.InvOrders, "Vid", "Vid");
            return View();
        }

        // POST: InvOrderItems/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EntryId,Vid,ItemId,ItemName,Sno,Qty,UnitPrice,UnitSalePrice,Discount,Date,Modifier,LastModified,NetPrice")] InvOrderItem invOrderItem)
        {
            if (ModelState.IsValid)
            {
                _context.Add(invOrderItem);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["Vid"] = new SelectList(_context.InvOrders, "Vid", "Vid", invOrderItem.Vid);
            return View(invOrderItem);
        }

        // GET: InvOrderItems/Edit/5
        public async Task<IActionResult> Edit(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var invOrderItem = await _context.InvOrderItems.FindAsync(id);
            if (invOrderItem == null)
            {
                return NotFound();
            }
            ViewData["Vid"] = new SelectList(_context.InvOrders, "Vid", "Vid", invOrderItem.Vid);
            return View(invOrderItem);
        }

        // POST: InvOrderItems/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(decimal id, [Bind("EntryId,Vid,ItemId,ItemName,Sno,Qty,UnitPrice,UnitSalePrice,Discount,Date,Modifier,LastModified,NetPrice")] InvOrderItem invOrderItem)
        {
            if (id != invOrderItem.EntryId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(invOrderItem);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!InvOrderItemExists(invOrderItem.EntryId))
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
            ViewData["Vid"] = new SelectList(_context.InvOrders, "Vid", "Vid", invOrderItem.Vid);
            return View(invOrderItem);
        }

        // GET: InvOrderItems/Delete/5
        public async Task<IActionResult> Delete(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var invOrderItem = await _context.InvOrderItems
                .Include(i => i.VidNavigation)
                .FirstOrDefaultAsync(m => m.EntryId == id);
            if (invOrderItem == null)
            {
                return NotFound();
            }

            return View(invOrderItem);
        }

        // POST: InvOrderItems/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(decimal id)
        {
            var invOrderItem = await _context.InvOrderItems.FindAsync(id);
            if (invOrderItem != null)
            {
                _context.InvOrderItems.Remove(invOrderItem);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool InvOrderItemExists(decimal id)
        {
            return _context.InvOrderItems.Any(e => e.EntryId == id);
        }
    }
}
