using System.Reflection.Metadata.Ecma335;

public class OrderService
{
    public List<Order> ListOfAllOrders { get; set; } = new List<Order>();
    
    // 2.3 
    public List<string> FindTopSpender()
    {
        Dictionary<string, decimal> customerTotals = new Dictionary<string, decimal>();
        List<string> topCustomerNames = new List<string>();
        decimal maxSpent = -1m;

       if (ListOfAllOrders == null || ListOfAllOrders.Count == 0)
        {
            return topCustomerNames;
        }
     // calculam totalul pentru fiecare client
        foreach (Order order in ListOfAllOrders)
        {
            string currentCustomer = order.CustomerName;
            decimal orderPrice = order.CalculateFinalPrice();

            if (string.IsNullOrWhiteSpace(currentCustomer))
            continue;

            if (orderPrice <= 0)
            continue;

            if (customerTotals.ContainsKey(currentCustomer))
            {
                customerTotals[currentCustomer] += orderPrice;
            }
            else
            {
                customerTotals.Add(currentCustomer, orderPrice);
            }
        }

        if (customerTotals.Count == 0)
            return new List<string>();
    
        foreach (KeyValuePair<string, decimal> entry in customerTotals)
        {
        
            if (entry.Value > maxSpent)
            {
                maxSpent = entry.Value;       
                
            }
        }
        
        foreach (var entry in customerTotals)
        {
            if (entry.Value == maxSpent)
                topCustomerNames.Add(entry.Key);
        }

    
        return topCustomerNames;

    }

    //2.4
    public Dictionary<string, int> GetPopularProducts()
{
    Dictionary<string, int> popularProducts = new Dictionary<string, int>();

    if (ListOfAllOrders == null)
{
    throw new InvalidOperationException("Empty list!");
}

    foreach (Order order in ListOfAllOrders)
    {
        if (order == null || order.ListOfItems == null) continue;

        foreach (OrderItem item in order.ListOfItems)
        {
        
         if (popularProducts.ContainsKey(item.ProductName))
            {
             popularProducts[item.ProductName] += item.Quantity;
            }
            else
            {
             popularProducts.Add(item.ProductName, item.Quantity);
            }
            
        }
    }
    return popularProducts;
}
    
}