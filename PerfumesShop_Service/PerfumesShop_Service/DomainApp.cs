using PerfumesShop.Domain.Entities;
using PerfumesShop.ValueObject;
using PerfumesShop.Domain.Enums;

namespace PerfumesShop.DomainApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Демонстрация работы домена PerfumesShop ===\n");

            //  ПОДГОТОВКА ТЕСТОВЫХ ДАННЫХ 
            Console.WriteLine("--- Подготовка тестовых данных ---\n");

            // Создание брендов (семейств)
            var chanel = new FragranceFamily(
                new BrandName("Chanel"),
                new LogoUrl("https://example.com/chanel.png"),
                new Description("Французский люксовый бренд")
            );

            var dior = new FragranceFamily(
                new BrandName("Dior"),
                new LogoUrl("https://example.com/dior.png"),
                new Description("Легендарные ароматы")
            );

            var creed = new FragranceFamily(
                new BrandName("Creed"),
                new LogoUrl("https://example.com/creed.png"),
                new Description("Нишевая парфюмерия")
            );

            // Создание парфюмов
            var bleuChanel = new Perfume(
                chanel.Id,
                chanel.Id,
                new PerfumeName("Bleu de Chanel"),
                new Description("Древесно-ароматический унисекс аромат"),
                new TopNotes("Грейпфрут, Бергамот, Лимон"),
                new HeartNotes("Имбирь, Ладан, Жасмин"),
                new BaseNotes("Сандал, Кедр, Ветивер"),
                Longevity.Long,
                new MainImageUrl("https://example.com/bleu.jpg")
            );

            var sauvage = new Perfume(
                dior.Id,
                dior.Id,
                new PerfumeName("Sauvage"),
                new Description("Свежий и дерзкий аромат"),
                new TopNotes("Бергамот, Калабрийский бергамот"),
                new HeartNotes("Перец Сичуань, Лаванда"),
                new BaseNotes("Амбра, Кедр"),
                Longevity.VeryLong,
                new MainImageUrl("https://example.com/sauvage.jpg")
            );

            var aventus = new Perfume(
                creed.Id,
                creed.Id,
                new PerfumeName("Aventus"),
                new Description("Аромат успеха и силы"),
                new TopNotes("Ананас, Черная смородина, Яблоко"),
                new HeartNotes("Береза, Роза, Жасмин"),
                new BaseNotes("Дубовый мох, Мускус, Ваниль"),
                Longevity.VeryLong,
                new MainImageUrl("https://example.com/aventus.jpg")
            );

            var cocoMademoiselle = new Perfume(
                chanel.Id,
                chanel.Id,
                new PerfumeName("Coco Mademoiselle"),
                new Description("Женственный и элегантный аромат"),
                new TopNotes("Апельсин, Бергамот, Грейпфрут"),
                new HeartNotes("Жасмин, Роза, Личи"),
                new BaseNotes("Пачули, Ветивер, Ваниль"),
                Longevity.Long,
                new MainImageUrl("https://example.com/coco.jpg")
            );

            // Добавление вариантов (объемы) - SKU теперь разной длины
            var bleu30ml = new PerfumeVariant(bleuChanel.Id, 30, 4500m, 10, new Sku("BLEU30"));
            var bleu50ml = new PerfumeVariant(bleuChanel.Id, 50, 6500m, 15, new Sku("BLEU50"));
            var bleu100ml = new PerfumeVariant(bleuChanel.Id, 100, 9500m, 5, new Sku("BLEU100"));
            bleuChanel.AddVariant(bleu30ml);
            bleuChanel.AddVariant(bleu50ml);
            bleuChanel.AddVariant(bleu100ml);

            var sauvage30ml = new PerfumeVariant(sauvage.Id, 30, 5000m, 8, new Sku("SAUV30"));
            var sauvage60ml = new PerfumeVariant(sauvage.Id, 60, 7500m, 12, new Sku("SAUV60"));
            var sauvage100ml = new PerfumeVariant(sauvage.Id, 100, 10500m, 3, new Sku("SAUV100"));
            sauvage.AddVariant(sauvage30ml);
            sauvage.AddVariant(sauvage60ml);
            sauvage.AddVariant(sauvage100ml);

            var aventus50ml = new PerfumeVariant(aventus.Id, 50, 12000m, 5, new Sku("AVNT50"));
            var aventus100ml = new PerfumeVariant(aventus.Id, 100, 18000m, 2, new Sku("AVNT100"));
            aventus.AddVariant(aventus50ml);
            aventus.AddVariant(aventus100ml);

            var coco35ml = new PerfumeVariant(cocoMademoiselle.Id, 35, 5500m, 10, new Sku("COCO35"));
            var coco50ml = new PerfumeVariant(cocoMademoiselle.Id, 50, 7500m, 8, new Sku("COCO50"));
            cocoMademoiselle.AddVariant(coco35ml);
            cocoMademoiselle.AddVariant(coco50ml);

            // Добавление парфюмов в семейства
            chanel.AddPerfume(bleuChanel);
            chanel.AddPerfume(cocoMademoiselle);
            dior.AddPerfume(sauvage);
            creed.AddPerfume(aventus);

            // Создание каталога
            var catalog = new PerfumeCatalog();
            catalog.AddPerfume(bleuChanel);
            catalog.AddPerfume(sauvage);
            catalog.AddPerfume(aventus);
            catalog.AddPerfume(cocoMademoiselle);

            // Создание пользователя
            var user = new User(new Nickname("ParfumLover"));
            user.CreateCart();
            user.CreateWishlist();

            //  1. ПРОСМОТР ВСЕХ ДУХОВ 
            Console.WriteLine("1. Просмотр всех духов:");
            foreach (var perfume in catalog.GetAllPerfumes())
            {
                string brandName = "";
                if (perfume.FamilyId == chanel.Id)
                    brandName = chanel.Name.Value;
                else if (perfume.FamilyId == dior.Id)
                    brandName = dior.Name.Value;
                else if (perfume.FamilyId == creed.Id)
                    brandName = creed.Name.Value;

                Console.WriteLine($"- {perfume.Name.Value} | {brandName} | {perfume.Longevity}");
            }
            Console.WriteLine();

            //  2. ФИЛЬТРАЦИЯ ПО БРЕНДУ 
            Console.WriteLine("2. Фильтрация по бренду (Chanel):");
            var chanelPerfumes = catalog.FilterByBrand(chanel.Id);
            foreach (var perfume in chanelPerfumes)
            {
                Console.WriteLine($"- {perfume.Name.Value} | {perfume.BaseNotes.Value}");
            }
            Console.WriteLine();

            //  3. ФИЛЬТРАЦИЯ ПО СЕМЕЙСТВУ АРОМАТОВ 
            Console.WriteLine("3. Фильтрация по семейству (Creed):");
            var creedPerfumes = catalog.FilterByFamily(creed.Id);
            foreach (var perfume in creedPerfumes)
            {
                Console.WriteLine($"- {perfume.Name.Value} | {perfume.TopNotes.Value}");
            }
            Console.WriteLine();

            //  4. ФИЛЬТРАЦИЯ ПО ЦЕНОВОМУ ДИАПАЗОНУ 
            Console.WriteLine("4. Фильтрация по цене (5000 - 10000 руб.):");
            var priceFiltered = catalog.FilterByPriceRange(5000, 10000);
            foreach (var perfume in priceFiltered)
            {
                var prices = string.Join(", ", perfume.Variants.Select(v => $"{v.VolumeMl}мл - {v.Price}₽"));
                Console.WriteLine($"- {perfume.Name.Value}: {prices}");
            }
            Console.WriteLine();

            //  5. ФИЛЬТРАЦИЯ ПО ОБЪЕМУ 
            Console.WriteLine("5. Фильтрация по объему (100мл):");
            var volumeFiltered = catalog.FilterByVolume(100);
            foreach (var perfume in volumeFiltered)
            {
                var variant = perfume.GetVariantByVolume(100);
                Console.WriteLine($"- {perfume.Name.Value} | Цена за 100мл: {variant?.Price}₽");
            }
            Console.WriteLine();

            //  6. ПРОСМОТР ДЕТАЛЬНОЙ КАРТОЧКИ 
            Console.WriteLine("6. Детальная карточка товара (Bleu de Chanel):");
            var detailPerfume = catalog.GetPerfumeById(bleuChanel.Id);
            if (detailPerfume != null)
            {
                string brandName = "";
                if (detailPerfume.FamilyId == chanel.Id)
                    brandName = chanel.Name.Value;
                else if (detailPerfume.FamilyId == dior.Id)
                    brandName = dior.Name.Value;
                else if (detailPerfume.FamilyId == creed.Id)
                    brandName = creed.Name.Value;

                Console.WriteLine($"Название: {detailPerfume.Name.Value}");
                Console.WriteLine($"Бренд: {brandName}");
                Console.WriteLine($"Описание: {detailPerfume.Description.Value}");
                Console.WriteLine($"Верхние ноты: {detailPerfume.TopNotes.Value}");
                Console.WriteLine($"Средние ноты: {detailPerfume.HeartNotes.Value}");
                Console.WriteLine($"Базовые ноты: {detailPerfume.BaseNotes.Value}");
                Console.WriteLine($"Стойкость: {detailPerfume.Longevity}");
                Console.WriteLine($"Главное фото: {detailPerfume.MainImageUrl.Value}");
                Console.WriteLine("Доступные объемы:");
                foreach (var variant in detailPerfume.Variants)
                {
                    Console.WriteLine($"  - {variant.VolumeMl}мл | {variant.Price}₽ | В наличии: {variant.QuantityInStock} шт.");
                }
            }
            Console.WriteLine();

            //  7. ДОБАВЛЕНИЕ ДУХОВ В КОРЗИНУ (С ВЫБОРОМ ОБЪЕМА) 
            Console.WriteLine("7. Добавление в корзину (Bleu de Chanel, 50мл, 2 шт.):");
            var selectedVariant = detailPerfume?.GetVariantByVolume(50);
            if (selectedVariant != null && selectedVariant.IsInStock())
            {
                var cartItem = new CartItem(
                    user.Cart.Id,
                    detailPerfume.Id,
                    selectedVariant.Id,
                    detailPerfume.Name,
                    selectedVariant.VolumeMl,
                    selectedVariant.Price,
                    2
                );
                user.Cart.AddItem(cartItem);
                Console.WriteLine($"Добавлено: {cartItem.Name.Value} ({cartItem.VolumeMl}мл) x{cartItem.Quantity} = {cartItem.GetTotalPrice()}₽");
            }
            Console.WriteLine();

            //  8. ПРОСМОТР КОРЗИНЫ 
            Console.WriteLine("8. Просмотр корзины:");
            if (user.Cart.Items.Any())
            {
                foreach (var item in user.Cart.Items)
                {
                    Console.WriteLine($"- {item.Name.Value} | {item.VolumeMl}мл | {item.Quantity} шт. | {item.GetTotalPrice()}₽");
                }
                Console.WriteLine($"Общая сумма: {user.Cart.TotalPrice}₽");
            }
            else
            {
                Console.WriteLine("Корзина пуста");
            }
            Console.WriteLine();

            //  9. ДОБАВЛЕНИЕ ДУХОВ В ВИШЛИСТ 
            Console.WriteLine("9. Добавление в вишлист (Sauvage, 60мл):");
            var sauvageDetail = catalog.GetPerfumeById(sauvage.Id);
            var sauvageVariant = sauvageDetail?.GetVariantByVolume(60);
            if (sauvageVariant != null)
            {
                var wishlistItem = new WishlistItem(
                    user.Wishlist.Id,
                    sauvage.Id,
                    sauvageVariant.Id,
                    sauvageVariant.VolumeMl,
                    sauvageVariant.Price
                );
                user.Wishlist.AddItem(wishlistItem);
                Console.WriteLine($"Добавлен в вишлист: {sauvageDetail.Name.Value} ({sauvageVariant.VolumeMl}мл)");
            }
            Console.WriteLine();

            //  10. ПРОСМОТР ВИШЛИСТА 
            Console.WriteLine("10. Просмотр вишлиста:");
            if (user.Wishlist.Items.Any())
            {
                foreach (var item in user.Wishlist.Items)
                {
                    var perfume = catalog.GetPerfumeById(item.PerfumeId);
                    string brandName = "";
                    if (perfume.FamilyId == chanel.Id)
                        brandName = chanel.Name.Value;
                    else if (perfume.FamilyId == dior.Id)
                        brandName = dior.Name.Value;
                    else if (perfume.FamilyId == creed.Id)
                        brandName = creed.Name.Value;

                    Console.WriteLine($"- {perfume?.Name.Value ?? "Товар"} | {brandName} | {item.VolumeMl}мл | {item.PriceAtAdd}₽");
                }
            }
            else
            {
                Console.WriteLine("Вишлист пуст");
            }
            Console.WriteLine();

            //  11. УДАЛЕНИЕ ПОЗИЦИЙ ИЗ КОРЗИНЫ 
            Console.WriteLine("11. Удаление позиции из корзины:");
            var itemToRemove = user.Cart.Items.FirstOrDefault();
            if (itemToRemove != null)
            {
                user.Cart.RemoveItem(itemToRemove.Id);
                Console.WriteLine($"Удален: {itemToRemove.Name.Value}");
            }
            Console.WriteLine($"Товаров в корзине после удаления: {user.Cart.Items.Count}");
            Console.WriteLine();

            //  12. УДАЛЕНИЕ ПОЗИЦИЙ ИЗ ВИШЛИСТА 
            Console.WriteLine("12. Удаление позиции из вишлиста:");
            var wishlistItemToRemove = user.Wishlist.Items.FirstOrDefault();
            if (wishlistItemToRemove != null)
            {
                user.Wishlist.RemoveItem(wishlistItemToRemove.Id);
            }
            Console.WriteLine($"Товаров в вишлисте после удаления: {user.Wishlist.Count}");
            Console.WriteLine();

            //  13. ОЧИСТКА КОРЗИНЫ 
            Console.WriteLine("13. Очистка корзины:");
            user.Cart.Clear();
            Console.WriteLine($"Корзина пуста: {user.Cart.Items.Count == 0}");
            Console.WriteLine();

            //  14. ОЧИСТКА ВИШЛИСТА 
            Console.WriteLine("14. Очистка вишлиста:");
            user.Wishlist.Clear();
            Console.WriteLine($"Вишлист пуст: {user.Wishlist.Count == 0}");
            Console.WriteLine();

            //  15. ДЕМОНСТРАЦИЯ ToString() 
            Console.WriteLine("15. Демонстрация ToString():");
            Console.WriteLine($"Семейство: {chanel}");
            Console.WriteLine($"Парфюм: {bleuChanel}");
            Console.WriteLine($"Вариант: {bleu50ml}");
            Console.WriteLine($"Пользователь: {user}");
            Console.WriteLine($"Корзина: {user.Cart}");
            Console.WriteLine($"Вишлист: {user.Wishlist}");
            Console.WriteLine();

            //  16. ДЕМОНСТРАЦИЯ ИСКЛЮЧЕНИЙ 
            Console.WriteLine("16. Демонстрация исключений:");

            Console.WriteLine("16.1. Попытка создать бренд с названием 'A':");
            try { var _ = new BrandName("A"); }
            catch (Exception ex) { Console.WriteLine($"  Ошибка: {ex.Message}"); }

            Console.WriteLine("\n16.2. Попытка создать некорректный URL логотипа:");
            try { var _ = new LogoUrl("not-a-url"); }
            catch (Exception ex) { Console.WriteLine($"  Ошибка: {ex.Message}"); }

            Console.WriteLine("\n16.3. Попытка создать SKU короче 4 символов:");
            try { var _ = new Sku("AB"); }
            catch (Exception ex) { Console.WriteLine($"  Ошибка: {ex.Message}"); }

            Console.WriteLine("\n16.4. Попытка установить отрицательную цену на вариант:");
            try { bleu50ml.SetPrice(-1000); }
            catch (Exception ex) { Console.WriteLine($"  Ошибка: {ex.Message}"); }

            Console.WriteLine("\n16.5. Попытка списать 1000 единиц (в наличии 15):");
            try { bleu50ml.DecreaseStock(1000); }
            catch (Exception ex) { Console.WriteLine($"  Ошибка: {ex.Message}"); }

            Console.WriteLine("\n16.6. Попытка добавить в корзину с отрицательным количеством:");
            try
            {
                var _ = new CartItem(
                    user.Cart.Id,
                    bleuChanel.Id,
                    bleu50ml.Id,
                    bleuChanel.Name,
                    bleu50ml.VolumeMl,
                    bleu50ml.Price,
                    -5
                );
            }
            catch (Exception ex) { Console.WriteLine($"  Ошибка: {ex.Message}"); }

            Console.WriteLine("\n16.7. Попытка создать парфюм с пустым названием:");
            try { var _ = new PerfumeName(""); }
            catch (Exception ex) { Console.WriteLine($"  Ошибка: {ex.Message}"); }

            Console.WriteLine("\n16.8. Попытка добавить дубликат в вишлист:");
            var testItem = new WishlistItem(
                user.Wishlist.Id,
                sauvage.Id,
                sauvage60ml.Id,
                sauvage60ml.VolumeMl,
                sauvage60ml.Price
            );
            try
            {
                user.Wishlist.AddItem(testItem);
                user.Wishlist.AddItem(testItem);
            }
            catch (Exception ex) { Console.WriteLine($"  Ошибка: {ex.Message}"); }

            Console.WriteLine("\n16.9. Попытка создать пользователя с пустым никнеймом:");
            try { var _ = new Nickname(""); }
            catch (Exception ex) { Console.WriteLine($"  Ошибка: {ex.Message}"); }

            Console.WriteLine("\n16.10. Попытка создать вариант с нулевым объемом:");
            try { var _ = new PerfumeVariant(bleuChanel.Id, 0, 1000, 10, new Sku("TEST00")); }
            catch (Exception ex) { Console.WriteLine($"  Ошибка: {ex.Message}"); }

            Console.WriteLine("\n16.11. Попытка создать описание длиннее 2000 символов:");
            try
            {
                var longDescription = new string('A', 2001);
                var _ = new Description(longDescription);
            }
            catch (Exception ex) { Console.WriteLine($"  Ошибка: {ex.Message}"); }

            Console.WriteLine("\n16.12. Попытка добавить null в корзину:");
            try { user.Cart.AddItem(null); }
            catch (Exception ex) { Console.WriteLine($"  Ошибка: {ex.Message}"); }

            Console.WriteLine("\n16.13. Попытка добавить null в вишлист:");
            try { user.Wishlist.AddItem(null); }
            catch (Exception ex) { Console.WriteLine($"  Ошибка: {ex.Message}"); }
        }
    }
}