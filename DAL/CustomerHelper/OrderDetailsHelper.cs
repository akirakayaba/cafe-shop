namespace Casestudy.DAL.CustomerHelper
{
    public class OrderDetailsHelper
    {
        public int OrderId { get; set; }
        public string? productName { get; set; }
        public string? ProductId { get; set; }
        public int Qty { get; set; }
        public string? Description { get; set; }
        public int CustomerId { get; set; }
        public string? DateCreated { get; set; }
        //public int QtyOrdered { get; set; } //same as quantity 
        public int QtySold { get; set; }
        public int QtyBackOrdered { get; set; }
        public decimal MSRP { get; set; }
    }
}
