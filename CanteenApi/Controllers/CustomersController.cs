using Canteen.Dtos;
using Canteen.Generic.IRepo;
using Canteen.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata;

namespace Canteen.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {


        private readonly ICustomer _customerRepo;

        public CustomersController(ICustomer customerRepo)
        {
            _customerRepo = customerRepo;
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetCustomerById(int id)
        {
            var customer = await _customerRepo.GetByIdAsync(id);

            if (customer == null)
                return NotFound();

            return Ok(customer);
        }




        [HttpPost("postcuswithwallet")]
        public async Task<IActionResult> AddCustomerWithWallet(createcustomerDtos dto)
        {
            if (dto == null)
                return BadRequest("Please enter valid data");

            var customer = new Customer
            {
                FullName = dto.FullName,
                Role = dto.Role,
                Class = dto.Class,
                Email = dto.Email,
                Phone = dto.Phone
            };

            var wallet = new Wallet
            {
                Balance = dto.WalletBalance,
            };

            await _customerRepo.AddCustomWithWallet(customer, wallet);
            return CreatedAtAction(nameof(GetCustomerById)
                                  , new { id = customer.Id },
                                    new { customer.Id, customer.FullName });

        }



        [HttpGet("customerswithwallet")]

        public async Task<IActionResult> getcuswithwallet()
        {

            var allcus=await _customerRepo.GetAllCustomerswithbalance();

            if (allcus == null) return BadRequest();


            var s = allcus.Select(x => new CustomerwithwalletDto
            {
                FullName = x.FullName,
                Role = x.Role,
                Class = x.Class,
                Email = x.Email,
                Phone = x.Phone,

                walletReadDto = new walletReadDto
                {
                   Balance=x.Wallet.Balance,

                }
            }).ToList();

            return Ok(s);
        }

        [HttpGet("spending-summary")]

        public async Task<IActionResult> GetAllCustomerswithTotalspent()
        {

            var allcus = await _customerRepo.GetAllCustomerswithTotalspent();

            if (allcus == null) return BadRequest();


            var s = allcus.Select(x => new TotalAomuntReadDto
            {
                FullName = x.FullName,
                Role = x.Role,
                Class = x.Class,
                Email = x.Email,
                Phone = x.Phone,

                             // with the orders
                totalspent = x.Orders.Sum(v => v.TotalAmount),
                numoforders = x.Orders.Count()

            }).ToList();


            return Ok(s);
        }

        [HttpGet("{id}withorders")]
        public async Task<IActionResult> getbid(int id)
        {
            var co = await _customerRepo.getbid(id);

            if (co == null) return BadRequest();



            var cus = new cusDtobyidwithord
            {

                FullName = co.FullName,
                Role = co.Role,
                Phone = co.Phone,

                Readorders = co.Orders.Select(x => new orderReadDto
                {
                    Id
                    = x.Id,
                    OrderDate
                    = x.OrderDate,

                    Status = x.Status,
                    TotalAmount = x.TotalAmount



                }).ToList()


            };

            return Ok(cus);

        }

    }


    
}
