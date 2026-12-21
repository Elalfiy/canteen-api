using Canteen.Generic.IRepo;
using Canteen.Models;
using Canteen.Models.Data;
using Microsoft.EntityFrameworkCore;

namespace Canteen.Generic.Repo
{
    public class WalletRepo : Repo<Wallet>, Iwallet
    {
        public WalletRepo(ApplicationDbcontext context) : base(context)
        {
        }


 

    }
}
