using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlantaCheck.Api.Data;
using PlantaCheck.Api.Models;

namespace PlantaCheck.Api.Controllers;

public record CrearMaquina(string Codigo, string Nombre, string? Area);

[ApiController]
[Route("api/[controller]")]
public class MaquinasController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    public async Task<List<Maquina>> Listar() =>
        await db.Maquinas.AsNoTracking().ToListAsync();

    [HttpPost]
    public async Task<ActionResult<Maquina>> Crear(CrearMaquina datos)
    {
        if (await db.Maquinas.AnyAsync(m => m.Codigo == datos.Codigo))
            return Conflict("Ya existe una máquina con ese código.");

        var maquina = new Maquina { Codigo = datos.Codigo, Nombre = datos.Nombre, Area = datos.Area };
        db.Maquinas.Add(maquina);
        await db.SaveChangesAsync();
        return Created($"/api/maquinas/{maquina.Id}", maquina);
    }
}