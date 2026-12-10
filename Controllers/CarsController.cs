using Demo.Backend.Models;
using Microsoft.AspNetCore.Mvc;

namespace Demo.Backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CarsController : ControllerBase
{
    private static readonly IReadOnlyList<Car> Cars =
    [
        new(1, "Tesla", "Model 3", "Red", 513, 42990m),
        new(2, "Volkswagen", "ID.4", "Blue", 520, 47990m),
        new(3, "Hyundai", "Ioniq 5", "Gray", 507, 45990m)
    ];

    [HttpGet]
    [ProducesResponseType<IEnumerable<Car>>(StatusCodes.Status200OK)]
    public ActionResult<IEnumerable<Car>> GetAll() => Ok(Cars);

    [HttpGet("{id:int}")]
    [ProducesResponseType<Car>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<Car> GetById(int id)
    {
        var car = Cars.FirstOrDefault(c => c.Id == id);
        return car is null ? NotFound() : Ok(car);
    }
}
