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
        new Hala { Nazwa = "Hala Produkcyjna 1", Adres = "ul. Przemysłowa 4" },
        new Hala { Nazwa = "Magazyn", Adres = "ul. Przemysłowa 5" },
        new Hala { Nazwa = "Biuro", Adres = "ul. Główna 1" }
    ];

    public static IEnumerable<FabrykaModels.Maszyna> Maszyny =>
    [
       
            new Maszyna
            {
                Nazwa = "Tokarka",
                DataUruchomienia = new DateTime(2024, 11, 28, 13, 10, 0),
                HalaId = 1,
                Opis = "Maszyna do obróbki wałków i tulei przez toczenie."
            },
            new Maszyna
            {
                Nazwa = "Drukarka",
                DataUruchomienia = new DateTime(2024, 12, 4, 12, 28, 0),
                HalaId = 3,
                Opis = "Urządzenie do drukowania dokumentów produkcyjnych i etykiet."
            },
            new Maszyna
            {
                Nazwa = "Wózek widłowy",
                DataUruchomienia = new DateTime(2024, 11, 13, 13, 10, 0),
                HalaId = 1,
                Opis = "Służy do transportu palet i ładunków w hali produkcyjnej."
            },
            new Maszyna
            {
                Nazwa = "Ploter",
                DataUruchomienia = new DateTime(2024, 11, 27, 13, 11, 0),
                HalaId = 2,
                Opis = "Urządzenie do wydruku rysunków technicznych i szablonów."
            },
            new Maszyna
            {
                Nazwa = "Tokarka 2",
                DataUruchomienia = null,
                HalaId = 2,
                Opis = "Druga tokarka do obróbki precyzyjnych detali seryjnych."
            },
            new Maszyna
            {
                Nazwa = "Drukarka 3D",
                DataUruchomienia = new DateTime(2024, 12, 3, 12, 26, 0),
                HalaId = 1,
                Opis = "Drukarka 3D do wykonywania prototypów i części zamiennych."
            },
            new Maszyna
            {
                Nazwa = "Frezarka CNC",
                DataUruchomienia = new DateTime(2024, 11, 29, 8, 15, 0),
                HalaId = 2,
                Opis = "Frezarka sterowana numerycznie do obróbki skomplikowanych kształtów."
            },
            new Maszyna
            {
                Nazwa = "Prasa hydrauliczna",
                DataUruchomienia = new DateTime(2024, 11, 30, 6, 45, 0),
                HalaId = 3,
                Opis = "Prasa do gięcia, tłoczenia i formowania elementów metalowych."
            },
            new Maszyna
            {
                Nazwa = "Robot spawalniczy",
                DataUruchomienia = new DateTime(2024, 12, 1, 14, 20, 0),
                HalaId = 1,
                Opis = "Zrobotyzowane stanowisko do automatycznego spawania detali."
            },
            new Maszyna
            {
                Nazwa = "Linia montażowa A",
                DataUruchomienia = new DateTime(2024, 12, 2, 5, 55, 0),
                HalaId = 2,
                Opis = "Zautomatyzowana linia do montażu głównych podzespołów."
            },
            new Maszyna
            {
                Nazwa = "Komora lakiernicza",
                DataUruchomienia = new DateTime(2024, 11, 25, 10, 30, 0),
                HalaId = 3,
                Opis = "Komora do malowania i suszenia elementów lakierowanych."
            },
            new Maszyna
            {
                Nazwa = "Wycinarka laserowa",
                DataUruchomienia = new DateTime(2024, 11, 26, 16, 5, 0),
                HalaId = 1,
                Opis = "Maszyna do precyzyjnego cięcia blach wiązką laserową."
            },
            new Maszyna
            {
                Nazwa = "Skaner 3D",
                DataUruchomienia = new DateTime(2024, 12, 5, 9, 0, 0),
                HalaId = 2,
                Opis = "Urządzenie do skanowania elementów i tworzenia modeli 3D."
            },
            new Maszyna
            {
                Nazwa = "Mieszalnik",
                DataUruchomienia = null,
                HalaId = 3,
                Opis = "Maszyna do mieszania surowców ciekłych lub sypkich."
            },
            new Maszyna
            {
                Nazwa = "Pakowarka automatyczna",
                DataUruchomienia = new DateTime(2024, 11, 24, 7, 40, 0),
                HalaId = 1,
                Opis = "Urządzenie do automatycznego pakowania wyrobów gotowych."
            },
            new Maszyna
            {
                Nazwa = "Linia testowa B",
                DataUruchomienia = null,
                HalaId = 2,
                Opis = "Stanowisko do automatycznego testowania jakości produktów."
            },
            new Maszyna
            {
                Nazwa = "Przenośnik taśmowy",
                DataUruchomienia = new DateTime(2024, 11, 21, 6, 20, 0),
                HalaId = 1,
                Opis = "Transportuje detale pomiędzy stanowiskami produkcyjnymi."
            },
            new Maszyna
            {
                Nazwa = "Suszarka przemysłowa",
                DataUruchomienia = new DateTime(2024, 11, 22, 11, 45, 0),
                HalaId = 2,
                Opis = "Urządzenie do suszenia detali po myciu lub malowaniu."
            },
            new Maszyna
            {
                Nazwa = "Młyn kulowy",
                DataUruchomienia = new DateTime(2024, 11, 23, 13, 0, 0),
                HalaId = 3,
                Opis = "Młyn do rozdrabniania i mielenia surowców."
            },
            new Maszyna
            {
                Nazwa = "Stokarka precyzyjna",
                DataUruchomienia = null,
                HalaId = 1,
                Opis = "Tokarka do bardzo dokładnej obróbki małych elementów."
            },
            new Maszyna
            {
                Nazwa = "Linia pakowania C",
                DataUruchomienia = new DateTime(2024, 12, 6, 9, 10, 0),
                HalaId = 2,
                Opis = "Linia do końcowego pakowania i etykietowania produktów."
            },
            new Maszyna
            {
                Nazwa = "Magazyn automatyczny",
                DataUruchomienia = new DateTime(2024, 12, 7, 15, 35, 0),
                HalaId = 3,
                Opis = "Zautomatyzowany system składowania i wydawania komponentów."
            },
            new Maszyna
            {
                Nazwa = "Agregat chłodniczy",
                DataUruchomienia = new DateTime(2024, 11, 19, 4, 55, 0),
                HalaId = 1,
                Opis = "Zapewnia chłodzenie maszyn i układów technologicznych."
            },
            new Maszyna
            {
                Nazwa = "Komora klimatyczna",
                DataUruchomienia = null,
                HalaId = 2,
                Opis = "Komora do badań wyrobów w różnych warunkach temperatury i wilgotności."
            },
            new Maszyna
            {
                Nazwa = "Prasa krawędziowa",
                DataUruchomienia = new DateTime(2024, 11, 18, 17, 25, 0),
                HalaId = 3,
                Opis = "Maszyna do gięcia blach pod zadanym kątem."
            },
            new Maszyna
            {
                Nazwa = "Robot paletyzujący",
                DataUruchomienia = new DateTime(2024, 12, 8, 7, 5, 0),
                HalaId = 1,
                Opis = "Robot do układania kartonów i produktów na paletach."
            }

    ];
}
