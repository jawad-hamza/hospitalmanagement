using hospitalproject.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

public class ReceptionViewModel
{
    public Patient Patient { get; set; }
    public Appointment Appointment { get; set; }

    public IEnumerable<SelectListItem> Doctors { get; set; }
    public IEnumerable<SelectListItem> Districts { get; set; }
    public IEnumerable<SelectListItem> Tehsils { get; set; }
    public IEnumerable<SelectListItem> Villages { get; set; }
    public IEnumerable<SelectListItem> Policies { get; set; }
}
