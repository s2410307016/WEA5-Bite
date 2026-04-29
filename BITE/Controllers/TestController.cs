//using Microsoft.AspNetCore.Mvc;
//using BITE.Core.Interfaces;

//namespace BITE.Api.Controllers;

//[ApiController]
//[Route("api/test")]
//public class TestController : ControllerBase
//{
//    private readonly IRestaurantRepository _repo;

//    public TestController(IRestaurantRepository repo)
//    {
//        _repo = repo;
//    }

//    [HttpGet("{id:int}")]
//    public async Task<IActionResult> Get(int id)
//    {
//        var result = await _repo.GetByIdAsync(id);

//        if (result == null)
//            return NotFound();

//        return Ok(result);
//    }
//}