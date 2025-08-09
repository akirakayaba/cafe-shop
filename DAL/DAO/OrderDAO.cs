using Casestudy.DAL.CustomerHelper;
using Casestudy.DAL.DomainClasses;
using Castle.Components.DictionaryAdapter.Xml;
using Microsoft.EntityFrameworkCore;

namespace Casestudy.DAL.DAO
{
    public class OrderDAO
    {
        private readonly AppDbContext _db;
        public OrderDAO(AppDbContext appDbContext)
        {
            this._db = appDbContext;
        }
        /*get order details*/
        public async Task<List<OrderDetailsHelper>> GetTrayDetails(int tid, string email)
        {
            Customer? user = _db.Customer!.FirstOrDefault(user => user.Email == email);
            List<OrderDetailsHelper> allDetails = new();
            // LINQ way of doing INNER JOINS
            var results = from t in _db.Order
                          join ti in _db.OrderLineItems! on t.Id equals ti.OrderId
                          join mi in _db.Product! on ti.ProductId equals mi.Id
                          where (t.CustomerId == user!.Id && t.Id == tid)
                          select new OrderDetailsHelper
                          {
                              OrderId = t.Id,
                              productName = mi.ProductName,
                              CustomerId = user!.Id,
                              QtySold = ti.QtySold,
                              QtyBackOrdered = ti.QtyBackOrdered,
                              MSRP = mi.MSRP,
                              Description = mi.Description,
                              ProductId = ti.ProductId,
                              Qty = ti.QtyOrdered,
                              DateCreated = t.OrderDate.ToString("yyyy/MM/dd - hh:mm tt")
                          };
            allDetails = await results.ToListAsync();
            return allDetails;
        }
        /******************/
        public async Task<List<Order>> GetAll(int id)
        {
            return await _db.Order!.Where(tray => tray.CustomerId == id).ToListAsync<Order>();
        }
        public async Task<int> AddOrder(int userid, OrderSelectionHelper[] selections)
        {
            int OrderId = -1;
            List<string> inventoryMessages = new List<string>();

            using (var trans = await _db.Database.BeginTransactionAsync())
            {
                try
                {
                    Order order = new();
                    order.CustomerId = userid;
                    order.OrderDate = System.DateTime.Now;
                    order.OrderAmount = 0;
                    await _db.Order!.AddAsync(order);
                    await _db.SaveChangesAsync();

                    // then add each item to the line items table
                    decimal total_amount = 0;
                    foreach (OrderSelectionHelper selection in selections)
                    {
                        var product = await _db.Product!.FirstOrDefaultAsync(p => p.Id == selection.item!.Id);
                        if (product == null)
                        {
                            throw new Exception($"Product with ID {selection.item!.Id} not found");
                        }

                        OrderLineItem oItem = new();
                        oItem.ProductId = selection.item!.Id;
                        oItem.OrderId = order.Id;
                        oItem.QtyOrdered = selection.Qty;

                        if (selection.Qty <= product.QtyOnHand)
                        {
                            product.QtyOnHand -= selection.Qty;
                            oItem.QtySold = selection.Qty;
                            oItem.QtyBackOrdered = 0;

                            inventoryMessages.Add($"Product {product.ProductName}: {selection.Qty} units fulfilled from stock");
                        }
                        else
                        {
                            int qtyFromStock = product.QtyOnHand;
                            int qtyBackOrdered = selection.Qty - product.QtyOnHand;

                            product.QtyOnHand = 0;
                            product.QtyOnBackOrder += qtyBackOrdered;
                            oItem.QtySold = qtyFromStock;
                            oItem.QtyBackOrdered = qtyBackOrdered;

                            inventoryMessages.Add($"Product {product.ProductName}: {qtyFromStock} units fulfilled from stock, {qtyBackOrdered} units backordered");
                        }
                        total_amount += selection.item!.MSRP * oItem.QtySold;

                        await _db.OrderLineItems!.AddAsync(oItem);
                        await _db.SaveChangesAsync();
                    }

                    order.OrderAmount = total_amount;
                    await _db.SaveChangesAsync();
                    await trans.CommitAsync();
                    OrderId = order.Id;

                    foreach (var message in inventoryMessages)
                    {
                        Console.WriteLine(message);
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    await trans.RollbackAsync();
                }
            }
            return OrderId;
        }
    }
}