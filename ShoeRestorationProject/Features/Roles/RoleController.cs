using Microsoft.AspNetCore.Mvc;
using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Features.Roles.DTO;
using ShoeRestorationProject.Features.Roles.Service;

namespace ShoeRestorationProject.Features.Roles;

[ApiController]
[Route("/api/roles")]
public class RoleController : ControllerBase
{
    private readonly IRoleService _roleService;


    // TODO Create logger and implement logging
    public RoleController(IRoleService roleService)
    {
        _roleService = roleService;
    }
    
    [HttpGet]
    public async Task<ActionResult<IList<RoleResponse>>> GetAll()
    {
        var result = await _roleService.GetAllAsync();
        if (result.Count == 0)
            return NoContent();
        return Ok(result);
    }
    
    [HttpGet("{id:int}", Name = nameof(GetById))]
    public async Task<ActionResult<RoleResponse>> GetById(int id)
    {
        try
        {
            var result = await _roleService.GetByIdAsync(id);
            return Ok(result);
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    [HttpPost]
    public async Task<ActionResult<RoleResponse>> Add(RoleRequest roleRequest)
    {
        try
        {
            var result = await _roleService.AddAsync(roleRequest);
            return CreatedAtAction(actionName: nameof(GetById),
                routeValues: new {id = result.Id},
                value: result);
        }
        catch (UniqueObjectException ex)
        {
            return Conflict(ex.Message);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<RoleResponse>> Delete(int id)
    {
        try
        {
            var result = await _roleService.DeleteAsync(id);
            return Ok(result);
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<RoleResponse>> Update(int id, RoleRequest roleRequest)
    {
        try
        {
            var result = await _roleService.UpdateAsync(id, roleRequest);
            return Ok(result);
        }
        catch (NotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }
}