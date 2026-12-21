using Canteen.Generic.IRepo;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Canteen.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WalletController : ControllerBase
    {

        protected readonly Iwallet _iwallet;

        public WalletController(Iwallet iwallet)
        {
            _iwallet = iwallet;
        }




       
    }
}
