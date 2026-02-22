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
    public class InvSalesController : Controller
    {
        private readonly AppDbContext _context;

        public InvSalesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: InvSales
        public async Task<IActionResult> Index()
        {
            return View(await _context.InvSales.ToListAsync());
        }

        // GET: InvSales/Details/5
        public async Task<IActionResult> Details(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var invSale = await _context.InvSales
                .FirstOrDefaultAsync(m => m.SaleId == id);
            if (invSale == null)
            {
                return NotFound();
            }

            return View(invSale);
        }

        // GET: InvSales/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: InvSales/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("SaleId,ClientId,SaleDate,Modifier,LastModified,DealingPerson,OrderOrInvoice,Payment,CustommerId,Commesion,Posted")] InvSale invSale)
        {
            if (ModelState.IsValid)
            {
                _context.Add(invSale);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(invSale);
        }

        // GET: InvSales/Edit/5
        public async Task<IActionResult> Edit(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var invSale = await _context.InvSales.FindAsync(id);
            if (invSale == null)
            {
                return NotFound();
            }
            return View(invSale);
        }

        // POST: InvSales/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(decimal id, [Bind("SaleId,ClientId,SaleDate,Modifier,LastModified,DealingPerson,OrderOrInvoice,Payment,CustommerId,Commesion,Posted")] InvSale invSale)
        {
            if (id != invSale.SaleId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(invSale);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!InvSaleExists(invSale.SaleId))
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
            return View(invSale);
        }

        // GET: InvSales/Delete/5
        public async Task<IActionResult> Delete(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var invSale = await _context.InvSales
                .FirstOrDefaultAsync(m => m.SaleId == id);
            if (invSale == null)
            {
                return NotFound();
            }

            return View(invSale);
        }

        // POST: InvSales/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(decimal id)
        {
            var invSale = await _context.InvSales.FindAsync(id);
            if (invSale != null)
            {
                _context.InvSales.Remove(invSale);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool InvSaleExists(decimal id)
        {
            return _context.InvSales.Any(e => e.SaleId == id);
        }
    }
}
