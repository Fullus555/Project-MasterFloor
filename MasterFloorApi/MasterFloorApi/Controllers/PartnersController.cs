using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace MasterFloorApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PartnersController : ControllerBase
{
    private readonly MasterFloorTkContext _context;

    public PartnersController(MasterFloorTkContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<List<object>>> GetPartners()
    {
        var partners = await _context.Partners
            .Select(x => new
            {
                x.IdPartner,
                x.TypeOfPartner,
                x.NameOfPartner,
                x.Director,
                x.Telephone,
                x.Rating,

                x.Region,
                x.City,
                x.Street,
                x.HouseNumber,
                x.Index,
                x.Tin,
                x.Email,

                TotalSales =
                    _context.PartnerProducts
                        .Where(p => p.NameOfPartnerFk == x.IdPartner)
                        .Sum(p => (int?)p.ProductQuantity) ?? 0
            })
            .ToListAsync();

        var result = partners.Select(x => new
        {
            x.IdPartner,
            x.TypeOfPartner,
            x.NameOfPartner,
            x.Director,
            x.Telephone,
            x.Rating,

            x.Region,
            x.City,
            x.Street,
            x.HouseNumber,
            x.Index,
            x.Tin,
            x.Email,

            Discount =
                x.TotalSales < 10000 ? 0 :
                x.TotalSales < 50000 ? 5 :
                x.TotalSales < 300000 ? 10 : 15
        });

        return Ok(result);
    }
    [HttpPost]
    public async Task<IActionResult> AddPartner(
    Partner partner)
    {
        try
        {
            partner.IdPartner = 0;
            _context.Partners.Add(partner);

            await _context.SaveChangesAsync();

            return Ok(partner);
        }
        catch (Exception ex)
        {
            return BadRequest(
                ex.InnerException?.Message
                ?? ex.Message);
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePartner(
    int id,
    Partner partner)
    {
        try
        {
            var currentPartner =
                await _context.Partners.FindAsync(id);

            if (currentPartner == null)
                return NotFound();

            currentPartner.NameOfPartner =
                partner.NameOfPartner;

            currentPartner.TypeOfPartner =
                partner.TypeOfPartner;

            currentPartner.Director =
                partner.Director;

            currentPartner.Email =
                partner.Email;

            currentPartner.Telephone =
                partner.Telephone;

            currentPartner.Index =
                partner.Index;

            currentPartner.Region =
                partner.Region;

            currentPartner.City =
                partner.City;

            currentPartner.Street =
                partner.Street;

            currentPartner.HouseNumber =
                partner.HouseNumber;

            currentPartner.Tin =
                partner.Tin;

            currentPartner.Rating =
                partner.Rating;

            await _context.SaveChangesAsync();

            return Ok(currentPartner);
        }
        catch (Exception ex)
        {
            return BadRequest(
                ex.InnerException?.Message
                ?? ex.Message);
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Partner>> GetPartner(int id)
    {
        var partner = await _context.Partners
            .FirstOrDefaultAsync(x => x.IdPartner == id);

        if (partner == null)
            return NotFound();

        return Ok(partner);
    }

    [HttpGet("{id}/history")]
    public async Task<ActionResult<List<object>>>GetPartnerHistory(int id)
    {
        var history = await _context.PartnerProducts
            .Where(x => x.NameOfPartnerFk == id)
            .Select(x => new
            {
                ProductName =
                    x.ProductFkNavigation.NameOfProduct,

                x.ProductQuantity,

                x.SaleDate
            })
            .ToListAsync();

        return Ok(history);
    }
}