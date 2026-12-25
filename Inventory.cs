using System;
using System.ComponentModel;
using System.Linq;

namespace InventoryOOP2
{
    public class Inventory
    {
        // BindingList tells the DataGridView whenever an item is added or removed
        public BindingList<Product> Items { get; } = new BindingList<Product>();

        public Product Find(string id)
        {
            return Items.FirstOrDefault(p => p.Id == id.Trim().ToUpper());
        }

        public void Add(Product p)
        {
            if (Find(p.Id) != null)
                throw new InvalidOperationException("A product with ID " + p.Id + " already exists.");
            Items.Add(p);
        }

        // Replace the old object with the new one (the type may have changed)
        public void Update(Product p)
        {
            Product old = Find(p.Id);
            if (old == null)
                throw new InvalidOperationException("Product " + p.Id + " was not found.");
            Items[Items.IndexOf(old)] = p;
        }

        public void Remove(string id)
        {
            Product p = Find(id);
            if (p == null)
                throw new InvalidOperationException("Product " + id + " was not found.");
            Items.Remove(p);
        }

        public decimal TotalValue
        {
            get { return Items.Sum(p => p.StockValue); }
        }
    }
}
