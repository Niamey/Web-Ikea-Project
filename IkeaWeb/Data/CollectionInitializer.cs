using IkeaWeb.Models;

namespace IkeaWeb.Data;

public static class CollectionInitializer
{
    public static void Initialize(ApplicationContext context)
    {
        var existingSlugs = context.Collections
            .Select(c => c.Slug)
            .ToHashSet();

        var products = context.Products
            .ToDictionary(p => p.ArticleNumber, p => p.Id);

        const string image = "/images/placeholder.svg";

        void AddCollection(
            string name,
            string slug,
            string description,
            bool isFeatured,
            int daysAgo,
            params string[] articleNumbers)
        {
            if (existingSlugs.Contains(slug))
                return;

            if (!articleNumbers.All(products.ContainsKey))
                return;

            var collection = new Collection
            {
                Name = name,
                Slug = slug,
                Description = description,
                ImageUrl = image,
                IsFeatured = isFeatured,
                IsActive = true,
                CreatedAt = DateTime.UtcNow.AddDays(-daysAgo)
            };

            for (int i = 0; i < articleNumbers.Length; i++)
            {
                collection.CollectionProducts.Add(
                    new CollectionProduct
                    {
                        ProductId = products[articleNumbers[i]],
                        SortOrder = i
                    });
            }

            context.Collections.Add(collection);

            existingSlugs.Add(slug);
        }

        AddCollection(
            "Затишна спальня",
            "cozy-bedroom",
            "Усе необхідне для комфортного сну та відпочинку.",
            true,
            10,
            "IW-0001",
            "IW-0003",
            "IW-0004",
            "IW-0008"
        );

        AddCollection(
            "Сучасна кухня",
            "modern-kitchen",
            "Практичні товари для приготування їжі та сімейних обідів.",
            true,
            20,
            "IW-0002",
            "IW-0005",
            "IW-0006"
        );

        AddCollection(
            "Комфортна вітальня",
            "comfortable-living-room",
            "Меблі та декор для затишної атмосфери.",
            true,
            5,
            "IW-0007",
            "IW-0009",
            "IW-0011",
            "IW-0012"
        );

        AddCollection(
            "Затишний балкон",
            "cozy-balcony",
            "Створи власний куточок для відпочинку.",
            false,
            1,
            "IW-0015",
            "IW-0016"
        );

        context.SaveChanges();
    }
}