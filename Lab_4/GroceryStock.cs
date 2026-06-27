using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_4
{
    internal class GroceryStock : IInventoryManager
    {
        int availableStock = 50;

        public void CheckStock(string product, int quantity)
        {
            if (string.IsNullOrEmpty(product))
                throw new Exception("Incorrect product details.");

            if (quantity > availableStock)
                throw new Exception("Stock shortage.");

            Console.WriteLine(product + " available.");
        }
    }
}
