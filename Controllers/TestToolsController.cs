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
    public class TestToolsController : Controller
    {
        private readonly AppDbContext _context;

        public TestToolsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: TestTools
        public async Task<IActionResult> Index()
        {
            return View(await _context.TestTools.ToListAsync());
        }

        // GET: TestTools/Details/5
        public async Task<IActionResult> Details(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var testTool = await _context.TestTools
                .FirstOrDefaultAsync(m => m.ToolId == id);
            if (testTool == null)
            {
                return NotFound();
            }

            return View(testTool);
        }

        // GET: TestTools/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: TestTools/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ToolId,ToolName")] TestTool testTool)
        {
            if (ModelState.IsValid)
            {
                _context.Add(testTool);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(testTool);
        }

        // GET: TestTools/Edit/5
        public async Task<IActionResult> Edit(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var testTool = await _context.TestTools.FindAsync(id);
            if (testTool == null)
            {
                return NotFound();
            }
            return View(testTool);
        }

        // POST: TestTools/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(decimal id, [Bind("ToolId,ToolName")] TestTool testTool)
        {
            if (id != testTool.ToolId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(testTool);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TestToolExists(testTool.ToolId))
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
            return View(testTool);
        }

        // GET: TestTools/Delete/5
        public async Task<IActionResult> Delete(decimal? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var testTool = await _context.TestTools
                .FirstOrDefaultAsync(m => m.ToolId == id);
            if (testTool == null)
            {
                return NotFound();
            }

            return View(testTool);
        }

        // POST: TestTools/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(decimal id)
        {
            var testTool = await _context.TestTools.FindAsync(id);
            if (testTool != null)
            {
                _context.TestTools.Remove(testTool);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TestToolExists(decimal id)
        {
            return _context.TestTools.Any(e => e.ToolId == id);
        }
    }
}
