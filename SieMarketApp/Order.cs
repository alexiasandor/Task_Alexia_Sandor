public class Order
{
    public string CustomerName { get; set; }
    public List<OrderItem> ListOfItems { get; set; } = new List<OrderItem>();

    public decimal CalculateFinalPrice()
    {
        decimal total = 0;

        foreach (var item in ListOfItems)
        {
            
            if (item.Quantity <= 0 || item.UnitPrice <= 0)
            {
                throw new InvalidOperationException(
                    $"Invalid item: {item.ProductName}, Quantity: {item.Quantity}, UnitPrice: {item.UnitPrice}");
            }

            total += item.Quantity * item.UnitPrice;
        }


        if (total > 500)
        {
             
            total = total - (total * 0.10m); 
        }

        return total;
    }
}