using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using hospitalproject.Models;     // 👈 your project namespace
using hospitalproject.Data;       // 👈 where your DbContext is
using hospitalproject.ViewModels

public class ReceptionController : Controller
{
    private readonly DbContext _context;

    public ReceptionController(AppDbContext context)
    {
        _context = context;
    }

    public IActionResult Create()
    {
        var vm = new ReceptionViewModel
        {
            Patient = new Patient(),
            Appointment = new Appointment(),

            Doctors = _context.Doctor
                .Select(d => new SelectListItem
                {
                    Value = d.DoctorID.ToString(),
                    Text = d.Name
                }).ToList(),

            Districts = _context.District
                .Select(d => new SelectListItem
                {
                    Value = d.DistId.ToString(),
                    Text = d.Name
                }).ToList(),

            Tehsils = _context.Tehseel
                .Select(t => new SelectListItem
                {
                    Value = t.TehID.ToString(),
                    Text = t.TehName
                }).ToList(),

            Villages = _context.Village
                .Select(v => new SelectListItem
                {
                    Value = v.VillageID.ToString(),
                    Text = v.Name
                }).ToList(),

            Policies = _context.Policy
                .Select(p => new SelectListItem
                {
                    Value = p.Pname,
                    Text = p.Pname
                }).ToList()
        };

        return View(vm);
    }
}
