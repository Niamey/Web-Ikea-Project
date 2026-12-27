using IkeaWeb.Models;

namespace IkeaWeb.Data;

public static class BannerInitializer
{
    public static void Initialize(ApplicationContext context)
    {
        const string image = "/images/placeholder.svg";

        var existingCodes = context.Banners
            .Select(b => b.Code)
            .ToHashSet();

        void AddBanner(
            string code,
            string title,
            string description,
            string buttonText,
            string linkUrl,
            int sortOrder)
        {
            if (existingCodes.Contains(code))
                return;

            var banner = new Banner
            {
                Code = code,
                Title = title,
                Description = description,
                ImageUrl = image,
                ButtonText = buttonText,
                LinkUrl = linkUrl,
                SortOrder = sortOrder,
                IsActive = true
            };

            context.Banners.Add(banner);

            existingCodes.Add(code);
        }

        AddBanner(
            "main-banner",
            "Все для дому",
            "Меблі та декор для вашого дому.",
            "Переглянути каталог",
            "/Catalog",
            1
        );

        AddBanner(
            "new-products",
            "Новинки в асортименті",
            "Знайдіть нові товари для створення затишку.",
            "Переглянути новинки",
            "/Catalog?sortBy=newest",
            2
        );

        AddBanner(
            "collections",
            "Наші найкращі набори",
            "Тематичні колекції для кожної кімнати.",
            "Переглянути колекції",
            "/Collections",
            3
        );

        context.SaveChanges();
    }
}