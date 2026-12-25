using System;
using System.ComponentModel;

namespace InventoryOOP2
{
    public abstract class Product
    {
        private string name;
        private decimal price;
        private int quantity;
        protected string statusOverride;

        public string Id { get; private set; }

        public string Name
        {
            get { return name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Name is required.");
                name = value.Trim();
            }
        }

        public decimal Price
        {
            get { return price; }
            set
            {
                if (value <= 0) throw new ArgumentException("Price must be greater than 0.");
                price = value;
            }
        }

        public int Quantity
        {
            get { return quantity; }
            set
            {
                if (value < 0) throw new ArgumentException("Quantity cannot be negative.");
                quantity = value;
            }
        }

        protected Product(string id, string name, decimal price, int quantity, string stockStatus = null)
        {
            if (string.IsNullOrWhiteSpace(id)) throw new ArgumentException("Product ID is required.");

            string cleanId = id.Trim().ToUpper();
            // Automatically format IDs into P01, P02, P03... standard
            if (cleanId.StartsWith("P") && int.TryParse(cleanId.Substring(1), out int pNum))
            {
                Id = $"P{pNum:D2}";
            }
            else if (int.TryParse(cleanId, out int rawNum))
            {
                Id = $"P{rawNum:D2}";
            }
            else
            {
                Id = cleanId;
            }

            Name = name;
            Price = price;
            Quantity = quantity;
            statusOverride = stockStatus;
        }

        public abstract string Type { get; }

        // FinalPrice hidden from DataGridView (only Price is displayed in the grid)
        [Browsable(false)]
        public virtual decimal FinalPrice
        {
            get { return Price; }
        }

        public virtual string Note
        {
            get { return ""; }
        }

        // Polymorphic Stock Status: can be chosen by user or auto-evaluated
        public virtual string StockStatus
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(statusOverride))
                    return statusOverride;
                if (Quantity == 0) return "Out of Stock";
                if (Quantity <= 10) return "Low Stock";
                return "In Stock";
            }
            set
            {
                statusOverride = value;
            }
        }

        // StockValue kept for financial calculation but hidden from grid
        [Browsable(false)]
        public decimal StockValue
        {
            get { return FinalPrice * Quantity; }
        }
    }
}
