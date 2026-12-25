  using System;
using System.ComponentModel;

namespace InventoryOOP2
{
    public class PerishableProduct : Product
    {
        public DateTime ExpiryDate { get; set; }

        public PerishableProduct(string id, string name, decimal price, int quantity, DateTime expiry, string stockStatus = null)
            : base(id, name, price, quantity, stockStatus)
        {
            ExpiryDate = expiry.Date;
        }

        public override string Type { get { return "Perishable"; } }

        private int DaysLeft
        {
            get { return (ExpiryDate - DateTime.Today).Days; }
        }

        // 20% discount when 3 days or less are left; free (0) once expired (hidden from grid)
        [Browsable(false)]
        public override decimal FinalPrice
        {
            get
            {
                if (DaysLeft < 0) return 0;
                if (DaysLeft <= 3) return Math.Round(Price * 0.8m, 2);
                return Price;
            }
        }

        public override string Note
        {
            get
            {
                if (DaysLeft < 0) return "EXPIRED";
                if (DaysLeft <= 3) return "20% off - expires in " + DaysLeft + " day(s)";
                return "Expires " + ExpiryDate.ToString("dd-MMM-yyyy");
            }
        }

        // Overrides StockStatus for perishable goods (can be chosen by user or auto-evaluated)
        public override string StockStatus
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(statusOverride))
                    return statusOverride;
                if (DaysLeft < 0) return "Expired";
                if (Quantity == 0) return "Out of Stock";
                if (Quantity <= 10) return "Low Stock";
                return "In Stock";
            }
            set
            {
                statusOverride = value;
            }
        }
    }
}
