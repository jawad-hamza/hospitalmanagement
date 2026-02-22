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
    public class DemondOrdersController : Controller
    {
        private readonly AppDbContext _context;

        public DemondOrdersController(AppDbContext context)
        {
            _context = context;
        }

        // GET: DemondOrders
        public async Task<IActionResult> Index()
        {
            return View(await _context.DemondOrders.ToListAsync());
        }

        // GET: DemondOrders/Details/5
        public async Task<IActionResult> Details(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var demondOrder = await _context.DemondOrders
                .FirstOrDefaultAsync(m => m.Orderid == id);
            if (demondOrder == null)
            {
                return NotFound();
            }

            return View(demondOrder);
        }

        // GET: DemondOrders/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: DemondOrders/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Orderid,OrderDate,DealingPerson,Category,Status,NetTotal,Department")] DemondOrder demondOrder)
        {
            if (ModelState.IsValid)
            {
                _context.Add(demondOrder);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(demondOrder);
        }

        // GET: DemondOrders/Edit/5
        public async Task<IActionResult> Edit(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var demondOrder = await _context.DemondOrders.FindAsync(id);
            if (demondOrder == null)
            {
                return NotFound();
            }
            return View(demondOrder);
        }

        // POST: DemondOrders/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(decimal id, [Bind("Orderid,OrderDate,DealingPerson,Category,Status,NetTotal,Department")] DemondOrder demondOrder)
        {
            if (id != demondOrder.Orderid)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(demondOrder);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DemondOrderExists(demondOrder.Orderid))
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
            return View(demondOrder);
        }

        // GET: DemondOrders/Delete/5
        public async Task<IActionResult> Delete(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var demondOrder = await _context.DemondOrders
                .FirstOrDefaultAsync(m => m.Orderid == id);
            if (demondOrder == null)
            {
                return NotFound();
            }

            return View(demondOrder);
        }

        // POST: DemondOrders/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(decimal id)
        {
            var demondOrder = await _context.DemondOrders.FindAsync(id);
            if (demondOrder != null)
            {
                _context.DemondOrders.Remove(demondOrder);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DemondOrderExists(decimal id)
        {
            return _context.DemondOrders.Any(e => e.Orderid == id);
        }
    }
}
