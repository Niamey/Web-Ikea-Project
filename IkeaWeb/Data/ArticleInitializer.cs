using IkeaWeb.Models;

namespace IkeaWeb.Data;

public static class ArticleInitializer
{
    public static void Initialize(ApplicationContext context)
    {
        const string image = "/images/placeholder.svg";

        var categories = context.ArticleCategories
            .ToDictionary(c => c.Slug);

        var existingSlugs = context.Articles
            .Select(a => a.Slug)
            .ToHashSet();

        var now = DateTime.UtcNow;


        ArticleCategory AddCategory(
            string name,
            string slug,
            string description)
        {
            if (categories.TryGetValue(slug, out var existing))
            {
                return existing;
            }

            var category = new ArticleCategory
            {
                Name = name,
                Slug = slug,
                Description = description
            };

            context.ArticleCategories.Add(category);

            categories.Add(slug, category);

            return category;
        }

        var ideas = AddCategory(
            "Ідеї для оформлення",
            "ideas",
            "Ідеї для створення затишного дому."
        );

        var design = AddCategory(
            "Дизайн",
            "design",
            "Поради щодо дизайну та планування інтер'єру."
        );

        var news = AddCategory(
            "Новинки",
            "news",
            "Нові товари та колекції."
        );

        var information = AddCategory(
            "Корисна інформація",
            "information",
            "Практичні поради для повсякденного життя."
        );


        void AddArticle(
            string title,
            string slug,
            string summary,
            string body,
            ArticleCategory category,
            int daysAgo)
        {
            if (existingSlugs.Contains(slug))
                return;

            var article = new Article
            {
                Title = title,
                Slug = slug,
                Summary = summary,
                Body = body,
                ArticleCategory = category,
                ImageUrl = image,
                IsPublished = true,
                PublishedAt = now.AddDays(-daysAgo)
            };

            context.Articles.Add(article);

            existingSlugs.Add(slug);
        }


        AddArticle(
            "Як створити затишну спальню",
            "cozy-bedroom",
            "Прості ідеї для комфортного відпочинку.",
            "Обирайте спокійні кольори та натуральні матеріали.\n\n" +
            "Додайте м'які подушки, теплу ковдру та зручне ліжко.\n\n" +
            "Використовуйте декілька джерел м'якого освітлення.",
            ideas,
            5
        );

        AddArticle(
            "Організація маленької вітальні",
            "small-living-room",
            "Як ефективно використовувати невеликий простір.",
            "Обирайте компактні та багатофункціональні меблі.\n\n" +
            "Використовуйте вертикальні системи зберігання.\n\n" +
            "Світлі кольори допоможуть візуально збільшити кімнату.",
            ideas,
            8
        );


        AddArticle(
            "Як обрати стиль інтер'єру",
            "choose-interior-style",
            "Знайдіть стиль, який відповідає вашому способу життя.",
            "Почніть із вибору основної кольорової палітри.\n\n" +
            "Поєднуйте меблі, текстиль та декор у спільному стилі.\n\n" +
            "Додавайте особисті деталі, які створюють атмосферу дому.",
            design,
            3
        );

        AddArticle(
            "Планування простору",
            "space-planning",
            "Практичні рекомендації щодо розміщення меблів.",
            "Виміряйте розміри кімнати перед покупкою меблів.\n\n" +
            "Продумайте основні зони та залиште місце для проходів.\n\n" +
            "Розташовуйте меблі відповідно до потреб вашої родини.",
            design,
            10
        );


        AddArticle(
            "Новинки в асортименті IKEA",
            "new-products",
            "Знайомтеся з новими ідеями для вашого дому.",
            "Переглядайте нові товари в нашому каталозі.\n\n" +
            "Звертайте увагу на тематичні колекції та сучасні рішення.\n\n" +
            "Використовуйте сортування за новинками, щоб знайти останні надходження.",
            news,
            1
        );


        AddArticle(
            "Поради для екологічного життя",
            "sustainable-living",
            "Невеликі зміни для більш відповідального життя.",
            "Обирайте довговічні товари та багаторазові аксесуари.\n\n" +
            "Використовуйте енергоефективне освітлення.\n\n" +
            "Організуйте сортування відходів та відповідальне споживання.",
            information,
            4
        );

        AddArticle(
            "Гід по шопінгу",
            "shopping-guide",
            "Як зручно знаходити та обирати товари.",
            "Скористайтеся каталогом та пошуком за назвою товару.\n\n" +
            "Застосовуйте фільтри за ціною, кольором та матеріалом.\n\n" +
            "Перевіряйте розміри, характеристики та наявність товару.",
            information,
            7
        );

        AddArticle(
            "Доступні аксесуари для повсякденного життя",
            "everyday-accessories",
            "Корисні дрібниці для комфорту та організації дому.",
            "Кошики та органайзери допомагають підтримувати порядок.\n\n" +
            "Текстиль дозволяє швидко оновити інтер'єр.\n\n" +
            "Вази, рамки та невеликі декоративні предмети додають затишку.",
            information,
            6
        );

        context.SaveChanges();
    }
}