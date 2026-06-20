using System;
using System.Collections.Generic;
using System.Text;

namespace Lab_3
{
    internal class Item
    {
        int Item_Code;
        string? Item_Name;
        int Stock_Quantity;

        public Item(int Item_Code, string Item_Name, int Stock_Quantity)
        {
            this.Item_Code = Item_Code;
            this.Item_Name = Item_Name;
            this.Stock_Quantity = Stock_Quantity;
        }

        public void Display()
        {
            Console.WriteLine($"{Item_Code}\t{Item_Name}\t{Stock_Quantity}");
        }
    }
}
