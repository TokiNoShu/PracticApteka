using PracticApteka.Data;
using PracticApteka.Models;
using System.Configuration;
using System.Data;
using System.Windows;

namespace PracticApteka
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            using (var context = new PharmacyContext())
            {
                context.Database.EnsureCreated();
                if (!context.Manufacturers.Any())
                {
                    context.Manufacturers.AddRange(
                        new Manufacturer { Name = "Фармстандарт", Address = "г. Москва" },
                        new Manufacturer { Name = "Байер", Address = "г. Берлин" }
                    );
                    context.SaveChanges();
                }

                if (!context.Categories.Any())
                {
                    context.Categories.AddRange(
                        new Category { Name = "По рецепту", Description = "Отпуск по рецепту" },
                        new Category { Name = "Без рецепта", Description = "Свободный отпуск" }
                    );
                    context.SaveChanges();
                }

                if (!context.Medications.Any())
                {
                    var meds = new[]
                    {
            new Medication { Name = "Анальгин", ManufacturerId = 1, CategoryId = 2, Price = 50, QuantityInStock = 100 },
            new Medication { Name = "Парацетамол", ManufacturerId = 1, CategoryId = 2, Price = 80, QuantityInStock = 200 },
            new Medication { Name = "Аспирин", ManufacturerId = 2, CategoryId = 2, Price = 120, QuantityInStock = 150 },
            new Medication { Name = "Амоксициллин", ManufacturerId = 1, CategoryId = 1, Price = 250, QuantityInStock = 50 },
            new Medication { Name = "Цефтриаксон", ManufacturerId = 2, CategoryId = 1, Price = 350, QuantityInStock = 30 }
        };
                    context.Medications.AddRange(meds);
                    context.SaveChanges();

                    var analgin = context.Medications.Find(1);
                    if (analgin != null) analgin.AnalogOfId = 2;
                    context.SaveChanges();
                }

                if (!context.Pharmacists.Any())
                {
                    context.Pharmacists.AddRange(
                        new Pharmacist { FullName = "Иванова Мария Петровна" },
                        new Pharmacist { FullName = "Сидоров Алексей Иванович" }
                    );
                    context.SaveChanges();
                }
            }
        }
    }

}
