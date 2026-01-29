using FabrykaModels;
using Microsoft.EntityFrameworkCore;

namespace FabrykaAPI;

public static class DbExtensions
{
    public static void UseMigration(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();

        var context = scope.ServiceProvider.GetRequiredService<FabrykaModels.FabrykaDbContext>();

        context.Database.Migrate();
        DataSeeder.Seed(context);
    }
}

public class DataSeeder
{
    public static void Seed(FabrykaModels.FabrykaDbContext dbContext)
    {
        if (!dbContext.Hale.Any())
            dbContext.Hale.AddRange(Hale);

        if (!dbContext.Maszyny.Any())
            dbContext.Maszyny.AddRange(Maszyny);
    
        dbContext.SaveChanges();
    }

    public static IEnumerable<FabrykaModels.Hala> Hale =>
    [
        new Hala { Nazwa = "Production Hall 1", Adres = "4 Industrial St." },
        new Hala { Nazwa = "Warehouse", Adres = "5 Industrial St." },
        new Hala { Nazwa = "Office", Adres = "1 Main St." }
    ];

    public static IEnumerable<FabrykaModels.Maszyna> Maszyny =>
    [
       
            new Maszyna
            {
                Nazwa = "Lathe",
                DataUruchomienia = new DateTime(2024, 11, 28, 13, 10, 0),
                HalaId = 1,
                Opis = "Machine for machining shafts and sleeves by turning."
            },
            new Maszyna
            {
                Nazwa = "Printer",
                DataUruchomienia = new DateTime(2024, 12, 4, 12, 28, 0),
                HalaId = 3,
                Opis = "Device for printing production documents and labels."
            },
            new Maszyna
            {
                Nazwa = "Forklift",
                DataUruchomienia = new DateTime(2024, 11, 13, 13, 10, 0),
                HalaId = 1,
                Opis = "Used to transport pallets and loads in the production hall."
            },
            new Maszyna
            {
                Nazwa = "Plotter",
                DataUruchomienia = new DateTime(2024, 11, 27, 13, 11, 0),
                HalaId = 2,
                Opis = "Device for printing technical drawings and templates."
            },
            new Maszyna
            {
                Nazwa = "Lathe 2",
                DataUruchomienia = null,
                HalaId = 2,
                Opis = "Second lathe for precision serial parts machining."
            },
            new Maszyna
            {
                Nazwa = "3D Printer",
                DataUruchomienia = new DateTime(2024, 12, 3, 12, 26, 0),
                HalaId = 1,
                Opis = "3D printer for prototypes and spare parts."
            },
            new Maszyna
            {
                Nazwa = "CNC Milling Machine",
                DataUruchomienia = new DateTime(2024, 11, 29, 8, 15, 0),
                HalaId = 2,
                Opis = "Numerically controlled milling machine for complex shapes."
            },
            new Maszyna
            {
                Nazwa = "Hydraulic Press",
                DataUruchomienia = new DateTime(2024, 11, 30, 6, 45, 0),
                HalaId = 3,
                Opis = "Press for bending, stamping and forming metal elements."
            },
            new Maszyna
            {
                Nazwa = "Welding Robot",
                DataUruchomienia = new DateTime(2024, 12, 1, 14, 20, 0),
                HalaId = 1,
                Opis = "Robotic station for automatic welding of parts."
            },
            new Maszyna
            {
                Nazwa = "Assembly Line A",
                DataUruchomienia = new DateTime(2024, 12, 2, 5, 55, 0),
                HalaId = 2,
                Opis = "Automated line for assembling main components."
            },
            new Maszyna
            {
                Nazwa = "Paint Booth",
                DataUruchomienia = new DateTime(2024, 11, 25, 10, 30, 0),
                HalaId = 3,
                Opis = "Booth for painting and drying painted parts."
            },
            new Maszyna
            {
                Nazwa = "Laser Cutter",
                DataUruchomienia = new DateTime(2024, 11, 26, 16, 5, 0),
                HalaId = 1,
                Opis = "Machine for precise sheet metal cutting with a laser beam."
            },
            new Maszyna
            {
                Nazwa = "3D Scanner",
                DataUruchomienia = new DateTime(2024, 12, 5, 9, 0, 0),
                HalaId = 2,
                Opis = "Device for scanning parts and creating 3D models."
            },
            new Maszyna
            {
                Nazwa = "Mixer",
                DataUruchomienia = null,
                HalaId = 3,
                Opis = "Machine for mixing liquid or granular raw materials."
            },
            new Maszyna
            {
                Nazwa = "Automatic Packer",
                DataUruchomienia = new DateTime(2024, 11, 24, 7, 40, 0),
                HalaId = 1,
                Opis = "Device for automatic packing of finished products."
            },
            new Maszyna
            {
                Nazwa = "Test Line B",
                DataUruchomienia = null,
                HalaId = 2,
                Opis = "Station for automatic product quality testing."
            },
            new Maszyna
            {
                Nazwa = "Conveyor Belt",
                DataUruchomienia = new DateTime(2024, 11, 21, 6, 20, 0),
                HalaId = 1,
                Opis = "Transports parts between production stations."
            },
            new Maszyna
            {
                Nazwa = "Industrial Dryer",
                DataUruchomienia = new DateTime(2024, 11, 22, 11, 45, 0),
                HalaId = 2,
                Opis = "Device for drying parts after washing or painting."
            },
            new Maszyna
            {
                Nazwa = "Ball Mill",
                DataUruchomienia = new DateTime(2024, 11, 23, 13, 0, 0),
                HalaId = 3,
                Opis = "Mill for crushing and grinding raw materials."
            },
            new Maszyna
            {
                Nazwa = "Precision Lathe",
                DataUruchomienia = null,
                HalaId = 1,
                Opis = "Lathe for very accurate machining of small parts."
            },
            new Maszyna
            {
                Nazwa = "Packing Line C",
                DataUruchomienia = new DateTime(2024, 12, 6, 9, 10, 0),
                HalaId = 2,
                Opis = "Line for final packing and labeling of products."
            },
            new Maszyna
            {
                Nazwa = "Automated Warehouse",
                DataUruchomienia = new DateTime(2024, 12, 7, 15, 35, 0),
                HalaId = 3,
                Opis = "Automated system for storing and dispensing components."
            },
            new Maszyna
            {
                Nazwa = "Cooling Unit",
                DataUruchomienia = new DateTime(2024, 11, 19, 4, 55, 0),
                HalaId = 1,
                Opis = "Provides cooling for machines and technological systems."
            },
            new Maszyna
            {
                Nazwa = "Climatic Chamber",
                DataUruchomienia = null,
                HalaId = 2,
                Opis = "Chamber for testing products under different temperature and humidity."
            },
            new Maszyna
            {
                Nazwa = "Press Brake",
                DataUruchomienia = new DateTime(2024, 11, 18, 17, 25, 0),
                HalaId = 3,
                Opis = "Machine for bending sheets at a set angle."
            },
            new Maszyna
            {
                Nazwa = "Palletizing Robot",
                DataUruchomienia = new DateTime(2024, 12, 8, 7, 5, 0),
                HalaId = 1,
                Opis = "Robot for arranging boxes and products on pallets."
            }

    ];
}
