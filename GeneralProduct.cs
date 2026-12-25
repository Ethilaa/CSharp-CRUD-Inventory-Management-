using System;

namespace InventoryOOP2
{
    public class GeneralProduct : Product
    {
        public GeneralProduct(string id, string name, decimal price, int quantity, string stockStatus = null)
            : base(id, name, price, quantity, stockStatus)
        {
        }

        public override string Type
        {
            get { return "General"; }
        }
    }
}
