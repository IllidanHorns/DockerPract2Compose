using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyAwesomeApi.Data; 

namespace MyAwesomeApi.Controllers;

[ApiController]
[Route("[controller]")]
public class WeatherForecastController : ControllerBase
{
    private readonly AppDbContext _context;

    public WeatherForecastController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<WeatherForecast>>> Get()
    {
        var forecasts = await _context.Forecasts.ToListAsync();
        return Ok(forecasts);
    }

    [HttpPost]
    public async Task<ActionResult<WeatherForecast>> Post(WeatherForecast forecast)
    {
        _context.Forecasts.Add(forecast);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = forecast.Id }, forecast);
    }
}