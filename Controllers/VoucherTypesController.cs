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
    public class VoucherTypesController : Controller
    {
        private readonly AppDbContext _context;

        public VoucherTypesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: VoucherTypes
        public async Task<IActionResult> Index()
        {
            return View(await _context.VoucherTypes.ToListAsync());
        }

        // GET: VoucherTypes/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var voucherType = await _context.VoucherTypes
                .FirstOrDefaultAsync(m => m.Vouchertype1 == id);
            if (voucherType == null)
            {
                return NotFound();
            }

            return View(voucherType);
        }

        // GET: VoucherTypes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: VoucherTypes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Vouchertype1,Descn")] VoucherType voucherType)
        {
            if (ModelState.IsValid)
            {
                _context.Add(voucherType);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(voucherType);
        }

        // GET: VoucherTypes/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var voucherType = await _context.VoucherTypes.FindAsync(id);
            if (voucherType == null)
            {
                return NotFound();
            }
            return View(voucherType);
        }

        // POST: VoucherTypes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("Vouchertype1,Descn")] VoucherType voucherType)
        {
            if (id != voucherType.Vouchertype1)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(voucherType);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!VoucherTypeExists(voucherType.Vouchertype1))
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
            return View(voucherType);
        }

        // GET: VoucherTypes/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var voucherType = await _context.VoucherTypes
                .FirstOrDefaultAsync(m => m.Vouchertype1 == id);
            if (voucherType == null)
            {
                return NotFound();
            }

            return View(voucherType);
        }

        // POST: VoucherTypes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var voucherType = await _context.VoucherTypes.FindAsync(id);
            if (voucherType != null)
            {
                _context.VoucherTypes.Remove(voucherType);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool VoucherTypeExists(string id)
        {
            return _context.VoucherTypes.Any(e => e.Vouchertype1 == id);
        }
    }
}
