using Microsoft.EntityFrameworkCore;
using PracticApteka.Data;
using PracticApteka.Models;

namespace PracticApteka.Services
{
    public class PharmacyService
    {
        private readonly PharmacyContext _context;

        public PharmacyService(PharmacyContext context)
        {
            _context = context;
        }

        public List<Manufacturer> GetManufacturers() =>
            _context.Manufacturers.OrderBy(m => m.Name).ToList();

        public void AddManufacturer(Manufacturer m)
        {
            _context.Manufacturers.Add(m);
            _context.SaveChanges();
        }
        public void UpdateManufacturer(Manufacturer m)
        {
            _context.Entry(m).State = EntityState.Modified;
            _context.SaveChanges();
        }
        public void DeleteManufacturer(int id)
        {
            var m = _context.Manufacturers.Find(id);
            if (m != null) { _context.Manufacturers.Remove(m); _context.SaveChanges(); }
        }

        public List<Category> GetCategories() =>
            _context.Categories.OrderBy(c => c.Name).ToList();

        public void AddCategory(Category c)
        {
            _context.Categories.Add(c);
            _context.SaveChanges();
        }
        public void UpdateCategory(Category c)
        {
            _context.Entry(c).State = EntityState.Modified;
            _context.SaveChanges();
        }
        public void DeleteCategory(int id)
        {
            var c = _context.Categories.Find(id);
            if (c != null) { _context.Categories.Remove(c); _context.SaveChanges(); }
        }

        public List<Pharmacist> GetPharmacists() =>
            _context.Pharmacists.OrderBy(p => p.FullName).ToList();

        public void AddPharmacist(Pharmacist p)
        {
            _context.Pharmacists.Add(p);
            _context.SaveChanges();
        }
        public void UpdatePharmacist(Pharmacist p)
        {
            _context.Entry(p).State = EntityState.Modified;
            _context.SaveChanges();
        }
        public void DeletePharmacist(int id)
        {
            var p = _context.Pharmacists.Find(id);
            if (p != null) { _context.Pharmacists.Remove(p); _context.SaveChanges(); }
        }

        public List<Medication> GetMedications()
        {
            return _context.Medications
                .Include(m => m.Manufacturer)
                .Include(m => m.Category)
                .Include(m => m.Analog)
                .OrderBy(m => m.Name)
                .ToList();
        }

        public void AddMedication(Medication m)
        {
            _context.Medications.Add(m);
            _context.SaveChanges();
        }
        public void UpdateMedication(Medication m)
        {
            _context.Entry(m).State = EntityState.Modified;
            _context.SaveChanges();
        }
        public void DeleteMedication(int id)
        {
            var m = _context.Medications.Find(id);
            if (m != null) { _context.Medications.Remove(m); _context.SaveChanges(); }
        }

        public List<Receipt> GetReceipts()
        {
            return _context.Receipts
                .Include(r => r.Pharmacist)
                .OrderByDescending(r => r.SaleDate)
                .ToList();
        }

        public List<ReceiptDetail> GetReceiptDetails(int receiptId)
        {
            return _context.ReceiptDetails
                .Include(rd => rd.Medication)
                .Where(rd => rd.ReceiptId == receiptId)
                .ToList();
        }

        public Receipt CreateReceipt(Receipt receipt, List<ReceiptDetail> details)
        {
            using var transaction = _context.Database.BeginTransaction();
            try
            {
                receipt.SaleDate = DateTime.Now;
                receipt.TotalSum = details.Sum(d => d.Subtotal);
                _context.Receipts.Add(receipt);
                _context.SaveChanges();

                foreach (var d in details)
                {
                    d.ReceiptId = receipt.Id;
                    _context.ReceiptDetails.Add(d);
                    var med = _context.Medications.Find(d.MedicationId);
                    if (med != null) med.QuantityInStock -= d.Quantity;
                }
                _context.SaveChanges();
                transaction.Commit();
                return receipt;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public void DeleteReceipt(int id)
        {
            var r = _context.Receipts.Find(id);
            if (r != null) { _context.Receipts.Remove(r); _context.SaveChanges(); }
        }

        public List<TopMedication> GetTopMedications(int top = 5)
        {
            return _context.ReceiptDetails
                .GroupBy(rd => rd.MedicationId)
                .Select(g => new TopMedication
                {
                    MedicationId = g.Key,
                    MedicationName = g.First().Medication.Name,
                    TotalSold = g.Sum(rd => rd.Quantity),
                    TotalRevenue = g.Sum(rd => rd.Subtotal)
                })
                .OrderByDescending(t => t.TotalSold)
                .Take(top)
                .ToList();
        }

        public List<RevenueByPharmacist> GetRevenueByPharmacists()
        {
            return _context.Receipts
                .GroupBy(r => r.PharmacistId)
                .Select(g => new RevenueByPharmacist
                {
                    PharmacistId = g.Key,
                    PharmacistName = g.First().Pharmacist.FullName,
                    TotalRevenue = g.Sum(r => r.TotalSum)
                })
                .OrderByDescending(r => r.TotalRevenue)
                .ToList();
        }

        public List<SalesByCategory> GetSalesByCategory()
        {
            return _context.ReceiptDetails
                .GroupBy(rd => rd.Medication.CategoryId)
                .Select(g => new SalesByCategory
                {
                    CategoryId = g.Key,
                    CategoryName = g.First().Medication.Category.Name,
                    TotalSales = g.Sum(rd => rd.Subtotal)
                })
                .OrderByDescending(s => s.TotalSales)
                .ToList();
        }

        public class TopMedication
        {
            public int MedicationId { get; set; }
            public string MedicationName { get; set; } = string.Empty;
            public int TotalSold { get; set; }
            public decimal TotalRevenue { get; set; }
        }

        public class RevenueByPharmacist
        {
            public int PharmacistId { get; set; }
            public string PharmacistName { get; set; } = string.Empty;
            public decimal TotalRevenue { get; set; }
        }

        public class SalesByCategory
        {
            public int CategoryId { get; set; }
            public string CategoryName { get; set; } = string.Empty;
            public decimal TotalSales { get; set; }
        }
    }
}
