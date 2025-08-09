using Casestudy.DAL;
using Casestudy.DAL.CustomerHelper;
using Casestudy.DAL.DAO;
using Casestudy.DAL.DomainClasses;
using Castle.Components.DictionaryAdapter.Xml;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Casestudy.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [AllowAnonymous]
    public class OrderController : ControllerBase
    {
        readonly AppDbContext _ctx;
        public OrderController(AppDbContext ctx)
        {
            _ctx = ctx;
        }
        [Route("{orderid}/{email}")]
        [HttpGet]
        public async Task<ActionResult<List<OrderDetailsHelper>>> GetTrayDetails(int orderid, string email)
        {
            OrderDAO dao = new(_ctx!);
            return await dao.GetTrayDetails(orderid, email);
        }
        [Route("{email}")]
        [HttpGet]
        public async Task<ActionResult<List<Order>>> List(string email)
        {
            List<Order> orders;
            CustomerDAO cDao = new(_ctx!);
            Customer? orderOwner = await cDao.GetByEmail(email);
            OrderDAO tDao = new(_ctx!);
            orders = await tDao.GetAll(orderOwner!.Id);
            return orders;
        }
        [HttpPost]
        [Produces("application/json")]
        public async Task<ActionResult<string>> Index(OrderHelper helper)
        {
            string retVal;
            try
            {
                CustomerDAO cDao = new(_ctx);
                Customer? orderOwner = await cDao.GetByEmail(helper.Email);
                OrderDAO oDao = new(_ctx);
                int orderId = await oDao.AddOrder(orderOwner!.Id, helper.Selections!);
                retVal = orderId > 0
                ? "Order " + orderId + " saved!"
                : "Order not saved";
            }
            catch (Exception ex)
            {
                retVal = "Order not saved " + ex.Message;
            }
            return retVal;
        }
    }
}
