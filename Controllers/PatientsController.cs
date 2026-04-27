using Microsoft.AspNetCore.Mvc;
using PatientSummaryApi.Data;
namespace PatientSummaryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PatientsController : ControllerBase
{
    private readonly PatientRepository _repo;
    public PatientsController(PatientRepository repo)=>_repo=repo;

    [HttpGet("{id}")]
    public IActionResult GetPatient(int id)
    {
        var patient = _repo.GetById(id);
        if(patient is null)
            return NotFound(new { message = $"Patient with ID {id} was not found."});
        return Ok(patient);
    }
}