using IkeaWeb.Models;

namespace IkeaWeb.Data;

public static class DbInitializer
{
    public static void Initialize(ApplicationContext context)
    {
        if (context.Products.Any())
            return;

        if (context.Categories.Any() ||
            context.Colors.Any() ||
            context.Materials.Any() ||
            context.Rooms.Any())
        {
            Console.WriteLine("Catalog already contains data.");
            return;
        }

        const string image = "/images/placeholder.svg";


        var furniture = new Category { Name = "Меблі" };
        var textiles = new Category { Name = "Текстиль" };
        var kitchen = new Category { Name = "Кухонні товари" };
        var lighting = new Category { Name = "Освітлення" };
        var storage = new Category { Name = "Зберігання" };
        var decor = new Category { Name = "Декор" };
        var bathroom = new Category { Name = "Ванна кімната" };
        var garden = new Category { Name = "Сад та балкон" };

        context.Categories.AddRange(
            furniture, textiles, kitchen, lighting,
            storage, decor, bathroom, garden
        );


        Category AddCategory(string name, Category parent)
        {
            var category = new Category
            {
                Name = name,
                Parent = parent,
                ImageUrl = image
            };

            context.Categories.Add(category);

            return category;
        }

        var beds = AddCategory("Ліжка", furniture);
        var tables = AddCategory("Столи", furniture);

        var pillows = AddCategory("Подушки", textiles);
        var blankets = AddCategory("Ковдри", textiles);

        var dishes = AddCategory("Посуд", kitchen);
        var cookware = AddCategory("Кухонне приладдя", kitchen);

        var floorLamps = AddCategory("Торшери", lighting);
        var tableLamps = AddCategory("Настільні лампи", lighting);

        var shelves = AddCategory("Стелажі", storage);
        var baskets = AddCategory("Кошики", storage);

        var vases = AddCategory("Вази", decor);
        var frames = AddCategory("Рамки", decor);

        var towels = AddCategory("Рушники", bathroom);
        var accessories = AddCategory("Аксесуари", bathroom);

        var gardenChairs = AddCategory("Садові стільці", garden);
        var planters = AddCategory("Горщики", garden);


        var bedroom = new Room { Name = "Спальня" };
        var livingRoom = new Room { Name = "Вітальня" };
        var kitchenRoom = new Room { Name = "Кухня" };
        var diningRoom = new Room { Name = "Їдальня" };
        var bathroomRoom = new Room { Name = "Ванна кімната" };
        var office = new Room { Name = "Кабінет" };
        var hallway = new Room { Name = "Передпокій" };
        var balcony = new Room { Name = "Балкон" };

        context.Rooms.AddRange(
            bedroom, livingRoom, kitchenRoom, diningRoom,
            bathroomRoom, office, hallway, balcony
        );


        var white = new Color
        {
            Name = "Білий",
            HexCode = "#FFFFFF"
        };

        var black = new Color
        {
            Name = "Чорний",
            HexCode = "#000000"
        };

        var gray = new Color
        {
            Name = "Сірий",
            HexCode = "#808080"
        };

        var beige = new Color
        {
            Name = "Бежевий",
            HexCode = "#F5F5DC"
        };

        var brown = new Color
        {
            Name = "Коричневий",
            HexCode = "#795548"
        };

        var green = new Color
        {
            Name = "Зелений",
            HexCode = "#4CAF50"
        };

        var blue = new Color
        {
            Name = "Синій",
            HexCode = "#2196F3"
        };

        var pink = new Color
        {
            Name = "Рожевий",
            HexCode = "#FFC0CB"
        };

        var yellow = new Color
        {
            Name = "Жовтий",
            HexCode = "#FFEB3B"
        };

        var natural = new Color
        {
            Name = "Натуральний",
            HexCode = "#D2B48C"
        };

        context.Colors.AddRange(
            white, black, gray, beige, brown,
            green, blue, pink, yellow, natural
        );


        var wood = new Material { Name = "Дерево" };
        var metal = new Material { Name = "Метал" };
        var glass = new Material { Name = "Скло" };
        var cotton = new Material { Name = "Бавовна" };
        var polyester = new Material { Name = "Поліестер" };
        var ceramic = new Material { Name = "Кераміка" };
        var plastic = new Material { Name = "Пластик" };
        var bamboo = new Material { Name = "Бамбук" };
        var rattan = new Material { Name = "Ротанг" };
        var linen = new Material { Name = "Льон" };

        context.Materials.AddRange(
            wood, metal, glass, cotton, polyester,
            ceramic, plastic, bamboo, rattan, linen
        );


        void AddProduct(
            string articleNumber,
            string name,
            string description,
            decimal price,
            decimal? oldPrice,
            string dimensions,
            int stockQuantity,
            int popularity,
            bool isFeatured,
            int daysAgo,
            Category category,
            Color color,
            Material material,
            params Room[] rooms)
        {
            var product = new Product
            {
                ArticleNumber = articleNumber,
                Name = name,
                Description = description,
                Price = price,
                OldPrice = oldPrice,
                Dimensions = dimensions,
                StockQuantity = stockQuantity,
                Popularity = popularity,
                IsFeatured = isFeatured,
                IsActive = true,
                CreatedAt = DateTime.UtcNow.AddDays(-daysAgo),
                Category = category,
                Color = color,
                Material = material
            };

            product.Images.Add(new ProductImage
            {
                ImageUrl = image,
                AltText = name,
                IsMain = true,
                SortOrder = 0
            });

            foreach (var room in rooms)
            {
                product.ProductRooms.Add(new ProductRoom
                {
                    Room = room
                });
            }

            context.Products.Add(product);
        }


        AddProduct(
            "IW-0001",
            "Двоспальне ліжко",
            "Зручне дерев'яне ліжко для спальні.",
            414m, 499m, "160 x 200 см",
            12, 150, true, 30,
            beds, beige, wood, bedroom
        );

        AddProduct(
            "IW-0002",
            "Обідній стіл",
            "Дерев'яний стіл для сімейних обідів.",
            149m, null, "120 x 75 см",
            8, 95, false, 15,
            tables, brown, wood, kitchenRoom, diningRoom
        );


        AddProduct(
            "IW-0003",
            "Декоративна подушка",
            "М'яка подушка для комфортного відпочинку.",
            12m, null, "50 x 50 см",
            45, 180, true, 5,
            pillows, white, cotton, bedroom, livingRoom
        );

        AddProduct(
            "IW-0004",
            "Тепла ковдра",
            "Легка та тепла ковдра для щоденного використання.",
            30m, 39m, "150 x 200 см",
            20, 130, true, 12,
            blankets, gray, polyester, bedroom
        );


        AddProduct(
            "IW-0005",
            "Набір керамічних тарілок",
            "Набір тарілок для щоденного використання.",
            24m, null, "26 см",
            35, 75, false, 25,
            dishes, white, ceramic, kitchenRoom, diningRoom
        );

        AddProduct(
            "IW-0006",
            "Сковорода",
            "Металева сковорода для приготування їжі.",
            29m, 35m, "28 см",
            16, 110, false, 10,
            cookware, black, metal, kitchenRoom
        );


        AddProduct(
            "IW-0007",
            "Підлоговий торшер",
            "Сучасний торшер для затишного освітлення.",
            69m, null, "150 см",
            6, 65, false, 4,
            floorLamps, black, metal, livingRoom, bedroom
        );

        AddProduct(
            "IW-0008",
            "Настільна лампа",
            "Компактна лампа для робочого столу.",
            35m, 45m, "35 см",
            14, 88, true, 2,
            tableLamps, yellow, glass, office, bedroom
        );


        AddProduct(
            "IW-0009",
            "Дерев'яний стелаж",
            "Стелаж для книг та домашніх речей.",
            89m, null, "80 x 180 см",
            10, 102, false, 40,
            shelves, natural, wood, office, livingRoom
        );

        AddProduct(
            "IW-0010",
            "Кошик для зберігання",
            "Зручний плетений кошик для організації речей.",
            19m, null, "30 x 30 см",
            25, 80, false, 18,
            baskets, natural, bamboo, bathroomRoom, hallway
        );


        AddProduct(
            "IW-0011",
            "Декоративна ваза",
            "Скляна ваза для квітів та оформлення інтер'єру.",
            16m, null, "25 см",
            0, 90, false, 8,
            vases, green, glass, livingRoom, diningRoom
        );

        AddProduct(
            "IW-0012",
            "Рамка для фотографій",
            "Декоративна рамка для сімейних фотографій.",
            8m, null, "20 x 30 см",
            40, 55, false, 20,
            frames, pink, plastic, bedroom, livingRoom
        );


        AddProduct(
            "IW-0013",
            "Банний рушник",
            "М'який рушник для ванної кімнати.",
            15m, 20m, "70 x 140 см",
            30, 120, true, 3,
            towels, blue, linen, bathroomRoom
        );

        AddProduct(
            "IW-0014",
            "Органайзер для ванної",
            "Компактний органайзер для засобів гігієни.",
            11m, null, "25 x 15 см",
            18, 45, false, 14,
            accessories, gray, plastic, bathroomRoom
        );


        AddProduct(
            "IW-0015",
            "Садовий стілець",
            "Плетений стілець для балкона або тераси.",
            59m, 79m, "55 x 60 см",
            0, 100, false, 35,
            gardenChairs, brown, rattan, balcony
        );

        AddProduct(
            "IW-0016",
            "Горщик для рослин",
            "Декоративний керамічний горщик.",
            9m, null, "18 см",
            50, 70, true, 1,
            planters, green, ceramic, balcony, livingRoom
        );

        context.SaveChanges();
    }
}