using IkeaWeb.Models;

namespace IkeaWeb.Data;

public static class StoreInitializer
{
    public static void Initialize(ApplicationContext context)
    {
        const string image = "/images/placeholder.svg";

        var existingCodes = context.Stores
            .Select(s => s.Code)
            .ToHashSet();

        void AddStore(
            string code,
            string name,
            string city)
        {
            if (existingCodes.Contains(code))
                return;

            var store = new Store
            {
                Code = code,
                Name = name,
                City = city,
                Address = null,
                PostalCode = null,
                ImageUrl = image,
                OpeningTime = new TimeOnly(9, 0),
                ClosingTime = null,
                IsActive = true
            };

            context.Stores.Add(store);

            existingCodes.Add(code);
        }

        AddStore(
            "KYIV-01",
            "IKEA Web — Київ",
            "Київ"
        );

        AddStore(
            "ODESA-01",
            "IKEA Web — Одеса",
            "Одеса"
        );

        AddStore(
            "LVIV-01",
            "IKEA Web — Львів",
            "Львів"
        );

        AddStore(
            "KROP-01",
            "IKEA Web — Кропивницький",
            "Кропивницький"
        );

        context.SaveChanges();
    }
}