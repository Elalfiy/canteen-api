using Canteen.Dtos.order;
using Canteen.Generic.IRepo;
using Canteen.Generic.Repo;
using Canteen.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Diagnostics;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Canteen.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        protected readonly Iorder _Iorder;


        public OrderController(Iorder order)
        {
            _Iorder = order;

        }

        [HttpGet]

        public async Task<IActionResult> Getallorder()
        {
            var all = await _Iorder.Getorderwithcus();

            if (all == null) { return NotFound(); }

            var e = all.Select(x => new cuswithorder
            {
                OrderId= x.Id,
                OrderDate = x.OrderDate,
                Status =x.Status,
                TotalAmount = x.TotalAmount,
                CustomerName = x.Customer.FullName

            }).ToList();


            return Ok(e);

        }

        [HttpGet("customer/{id}")]
        public async Task<IActionResult> GetOrdersByCustomer(int id)
        {
            var orders = await _Iorder.orderwihitems(id);

            if (orders == null || !orders.Any())
                return NotFound("No orders found for this customer.");

            var result = orders.Select(o => new OrderWithItemsDto
            {
                Id = o.Id,
                OrderDate = o.OrderDate,
                Status = o.Status,
                TotalAmount = o.TotalAmount,
                Items = o.MenuItems.Select(m => new MenuItemReadDto
                {
                    Name = m.Name,
                    Price = m.Price
                }).ToList()

            }).ToList();

            return Ok(result);
        }

        [HttpPut("{id}")]

        public async Task<IActionResult> putorder(int id , putdtorder  dto)
        {
            var e=await _Iorder.putorderstuts(id);

            if (e == null) return NotFound();

            e.Status=dto.Status;


           _Iorder.Update(e);
            await _Iorder.Savechages();

            return Ok(e);

        }

        [HttpDelete("{id}")]

        public async Task<IActionResult> dete(int id) {

            var e = await _Iorder.deleteor(id);

             if(e== null) return NotFound();

             _Iorder.Delete(e);
            await _Iorder.Savechages();

            return NoContent();

        }
        [HttpGet("sales-summary")]
        public async Task<IActionResult> GetSalesSummary()
        {
            var orders = await _Iorder.summary();

            if (orders == null || !orders.Any())
                return NotFound();

            var summary = orders
                .SelectMany(o => o.MenuItems)
                .GroupBy(mi => mi.Name)       // group by item name
                .Select(g => new SalesSummaryDto
                {
                    ItemName = g.Key,
                    TotalQuantitySold = g.Count(),
                    TotalRevenue = g.Sum(x => x.Price)
                })
                .ToList();

            return Ok(summary);
        }

    }
}

