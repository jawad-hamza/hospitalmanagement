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
    public class InvOrdersController : Controller
    {
        private readonly AppDbContext _context;

        public InvOrdersController(AppDbContext context)
        {
            _context = context;
        }

        // GET: InvOrders
        public async Task<IActionResult> Index()
        {
            return View(await _context.InvOrders.ToListAsync());
        }

        // GET: InvOrders/Details/5
        public async Task<IActionResult> Details(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var invOrder = await _context.InvOrders
                .FirstOrDefaultAsync(m => m.Vid == id);
            if (invOrder == null)
            {
                return NotFound();
            }

            return View(invOrder);
        }

        // GET: InvOrders/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: InvOrders/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Vid,SaleDate,Modifier,LastModified,DealingPerson,OrderOrInvoice,Payment,CustommerId,Commesion")] InvOrder invOrder)
        {
            if (ModelState.IsValid)
            {
                _context.Add(invOrder);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(invOrder);
        }

        // GET: InvOrders/Edit/5
        public async Task<IActionResult> Edit(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var invOrder = await _context.InvOrders.FindAsync(id);
            if (invOrder == null)
            {
                return NotFound();
            }
            return View(invOrder);
        }

        // POST: InvOrders/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(decimal id, [Bind("Vid,SaleDate,Modifier,LastModified,DealingPerson,OrderOrInvoice,Payment,CustommerId,Commesion")] InvOrder invOrder)
        {
            if (id != invOrder.Vid)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(invOrder);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!InvOrderExists(invOrder.Vid))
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
            return View(invOrder);
        }

        // GET: InvOrders/Delete/5
        public async Task<IActionResult> Delete(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var invOrder = await _context.InvOrders
                .FirstOrDefaultAsync(m => m.Vid == id);
            if (invOrder == null)
            {
                return NotFound();
            }

            return View(invOrder);
        }

        // POST: InvOrders/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(decimal id)
        {
            var invOrder = await _context.InvOrders.FindAsync(id);
            if (invOrder != null)
            {
                _context.InvOrders.Remove(invOrder);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool InvOrderExists(decimal id)
        {
            return _context.InvOrders.Any(e => e.Vid == id);
        }
    }
}
