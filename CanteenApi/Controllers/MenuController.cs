using Canteen.Dtos.menr;
using Canteen.Generic.IRepo;
using Canteen.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace Canteen.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MenuController : ControllerBase
    {

        protected readonly IMenu _menu;

        public MenuController(IMenu menu)
        {
            _menu = menu;
        }


        [HttpPost]

        public async Task<IActionResult> postnewitem(MenuReadDto dto)
        {

            if (dto == null)
            {
                return BadRequest("not found");

            }

            var exist = await _menu.GetByName(dto.Name);

            if (exist != null)
            {
                return BadRequest("this item already exist");
            }

            MenuItems menu = new MenuItems()
            {
                Name = dto.Name,

                Price = dto.Price,
                IsAvailable = dto.IsAvailable,


            };

            await _menu.Add(menu);
            await _menu.Savechages();

            return Created("created", menu);

        }

        [HttpDelete("{id}")]

        public async Task<IActionResult> delete(int id)
        {
            var t = await  _menu.Deletebyid(id);

            if (t == null)
            {
                return NotFound();
            }
              if (t.Orders.Count()>0)
            {
                return BadRequest("cantdete this item order exist");
            }
            

                _menu.Delete(t);
                await _menu.Savechages();

             
            
            return NoContent();

        }
    }
}