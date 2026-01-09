using Microsoft.AspNetCore.Mvc;
using WebApiCrud.Application.DTO.DTO;
using WebApiCrud.Application.DTO.ViewModel;
using WebApiCrud.Application.Interface;

namespace WebApiCrud.Controllers.Products
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IAppService<CreateProductDTO, UpdateProductDTO, ResponseProductDetailVM> _appService;

        public ProductController(IAppService<CreateProductDTO, UpdateProductDTO, ResponseProductDetailVM> appService)
        {
            _appService = appService;
        }

        // GET api/product?page=1&pageSize=10
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
        {
            var result = await _appService.GetAllAsync(page, pageSize);
            return Ok(result);
        }


        // GET api/product/5
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _appService.GetByIdAsync(id);
            return Ok(result);
        }

        // POST api/product
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProductDTO dto)
        {
            var created = await _appService.CreateAsync(dto);

            return CreatedAtAction(
                nameof(GetById),
                new { id = created.Id },
                created
            );
        }


        // PUT api/product/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, UpdateProductDTO dto)
        {
            var updated = await _appService.UpdateAsync(id, dto);
            return Ok(updated);
        }



        // DELETE api/product/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _appService.DeleteAsync(id);
            return NoContent();
        }
    }
}
