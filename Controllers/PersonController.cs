using ApiPerson.Application.DTOs;
using ApiPersona.Application.DTOs;
using ApiPersona.Application.Services;
using ApiPersona.Domain;
using ApiPersona.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class PersonaController : ControllerBase
{
    private readonly PersonService _personService;

    public PersonaController(PersonService personService)
    {
        _personService = personService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PersonDto>>> Get()
    {
        // El servicio ahora devuelve PersonDto, el controlador se adapta
        var personsDto = await _personService.GetQueriesAsync();
        return Ok(personsDto);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PersonDto>> GetById(int id)
    {
        // El servicio ahora devuelve PersonDto?
        var personDto = await _personService.GetPersonByIdAsync(id);
        if (personDto == null) return NotFound();

        return Ok(personDto);
    }

    [HttpPost]
    public async Task<ActionResult> Post([FromBody] CreatePersonDto createPersonDto)
    {
        // El servicio ahora espera un CreatePersonDto
        await _personService.CreatePersonAsync(createPersonDto);
        return Ok();
    }

    [HttpPut]
    public async Task<ActionResult> Put([FromBody] UpdatePersonDto updatePersonDto)
    {
        // El controlador ahora recibe el DTO limpio desde el Body de la petición
        var result = await _personService.UpdatePersonAsync(updatePersonDto);

        if (!result) return NotFound(); // Si el servicio devolvió false, tiramos un 404

        return NoContent(); // 204 Exitoso sin contenido
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        var result = await _personService.DeletePersonAsync(id);
        if (!result) return NotFound();

        return NoContent();
    }
}