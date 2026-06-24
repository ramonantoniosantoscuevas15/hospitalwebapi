using AutoMapper;
using AutoMapper.QueryableExtensions;
using hospitalwebapi.DTOs;
using hospitalwebapi.Entidades;
using hospitalwebapi.Utilidades;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.EntityFrameworkCore;

namespace hospitalwebapi.Controllers
{
    [Route("api/paciente")]
    [ApiController]
    public class PacienteController:ControllerBase
    {
        private readonly IOutputCacheStore outputCacheStore;
        private readonly IMapper mapper;
        private readonly AplicationDbContext context;
        private const string cachetag = "paciente";

        public PacienteController(IOutputCacheStore outputCacheStore,IMapper mapper,AplicationDbContext context)
        {
            this.outputCacheStore = outputCacheStore;
            this.mapper = mapper;
            this.context = context;
        }
        [HttpGet("{id:int}", Name = "obtenerporid")]
        [OutputCache(Tags = [cachetag])]
        public async Task<ActionResult<Pacientedto>> Get(int id)
        {
            var paciente = await context.Pacientes
                .ProjectTo<Pacientedto>(mapper.ConfigurationProvider)
                .FirstOrDefaultAsync(p => p.id == id);
            if(paciente == null)
            {
                return NotFound();
            }
            return paciente;
        }
        [HttpPost]
        public async Task<IActionResult> Post([FromForm] CrearPacientedto pacientedto)
        {
            var paciente = mapper.Map<Paciente>(pacientedto);
            context.Add(paciente);
            await context.SaveChangesAsync();
            await outputCacheStore.EvictByTagAsync(cachetag, default);
            return CreatedAtRoute("obtenerporid", new { id = paciente.id }, paciente);
        }
        [HttpGet] //api/paciente/lista
        [OutputCache(Tags = [cachetag])]
        public async Task<List<Pacientedto>> Get([FromQuery] Paginaciondto paginacion)
        {
            var queryable = context.Pacientes;
            await HttpContext.InsertarParametrosPaginacionEncabecera(queryable);
            return await queryable
                .OrderBy(p=>p.nombre)
                .Paginar(paginacion)
                .ProjectTo<Pacientedto>(mapper.ConfigurationProvider)
                .ToListAsync();

        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] CrearPacientedto crearPacientedto)
        {
            var pacienteexistente = await context.Pacientes.AnyAsync(p => p.id == id);
            if (!pacienteexistente)
            {
                return NotFound();
            }
            var paciente = mapper.Map<Paciente>(crearPacientedto);
            paciente.id = id;
            context.Update(paciente);
            await context.SaveChangesAsync();
            await outputCacheStore.EvictByTagAsync(cachetag, default);
            return NotFound();

        }
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var registrosBorrados = await context.Pacientes
                .Where(p => p.id == id)
                .ExecuteDeleteAsync();
            if(registrosBorrados == 0)
            {
                return NotFound();
            }
            await outputCacheStore .EvictByTagAsync(cachetag, default);
            return NotFound();
        }
        [HttpGet("todos")]
        [OutputCache(Tags = [cachetag])]
        public async Task<List<Pacientedto>> Get()
        {
            return await context.Pacientes
                .OrderBy(p => p.nombre)
                .ProjectTo<Pacientedto>(mapper.ConfigurationProvider).ToListAsync();
        }
        [HttpGet("buscar")]
        [OutputCache(Tags = [cachetag])]
        public async Task<List<Pacientedto>> Buscar([FromQuery] PacientesFiltrodto filtrodto)
        {
            var pacientesQueryable = context.Pacientes.AsQueryable();
            if (!string.IsNullOrEmpty(filtrodto.nombre))
            {
                pacientesQueryable = pacientesQueryable.Where(p => p.nombre.Contains(filtrodto.nombre));
            }
            await HttpContext.InsertarParametrosPaginacionEncabecera(pacientesQueryable);
            var paciente = await pacientesQueryable.Paginar(filtrodto.Paginacion)
                .ProjectTo<Pacientedto>(mapper.ConfigurationProvider).ToListAsync();
            return paciente;
        }
    }
}
