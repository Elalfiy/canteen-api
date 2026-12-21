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
                //ليه معملتش ديتو 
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
            // 1️⃣ جلب كل الأوردرات مع العناصر المرتبطة
            var orders = await _Iorder.summary();

            if (orders == null || !orders.Any())
                return NotFound();

            // 2️⃣ تحويل البيانات لـ DTO مع حساب إجمالي الكمية والعائد لكل صنف
            var summary = orders
                .SelectMany(o => o.MenuItems) // نفرد كل العناصر الموجودة في كل طلب
                .GroupBy(mi => mi.Name)       // نجمعهم حسب اسم الصنف
                .Select(g => new SalesSummaryDto
                {
                    ItemName = g.Key,
                    TotalQuantitySold = g.Count(),       // مجموع الكمية
                    TotalRevenue = g.Sum(x => x.Price)   // مجموع العائد
                })
                .ToList();

            // 3️⃣ إرجاع النتيجة
            return Ok(summary);
        }


    }
}

        //[HttpPost("post order for cus")]
        //public async Task<IActionResult> postoederforcustomer(createorderdto dto)
        //{
        //    if (dto == null)
        //        return BadRequest("Invalid payload.");

        //    // Ensure MenuItemIds list exists so the requested items remain in dto.MenuItemIds
        //    dto.MenuItemIds ??= new List<int>();

        //    var order = new Order
        //    {
        //        CustomerId = dto.CustomerId,
        //        OrderDate = DateTime.Now,
        //        Status = "Pending",
        //        TotalAmount = dto.TotalAmount,
        //        MenuItems = new List<MenuItems>()
        //    };

        //    foreach (var id in dto.MenuItemIds)
        //    {
        //        // Create a stub entity with only the key set
        //        var menuItem = new MenuItems { Id = id };

        //        // Attach the stub to the context so EF treats it as existing (won't attempt INSERT)
        //        _context.Attach(menuItem);

        //        // Add the attached entity to the order's navigation collection
        //        order.MenuItems.Add(menuItem);
        //    }

        //    await _Iorder.Add(order);
        //    await _Iorder.Savechages();

        //    return Created("success", order);
        //}