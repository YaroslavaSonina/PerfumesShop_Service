using PerfumesShop.Domain.Entities;
using PerfumesShop.Domain.Enums;
using PerfumesShop.ValueObject;

namespace PerfumesShop.DomainApp;

class Program
{
    static void Main(string[] args)
    {
        // ===== ПОДГОТОВКА ТЕСТОВЫХ ДАННЫХ =====
        Console.WriteLine("--- Подготовка тестовых данных ---\n");

        // Создание пользователя
        var user = new User(Guid.NewGuid(), "PerfumeLover");
        Console.WriteLine($"Создан пользователь: {user}\n");

        // Создание вишлиста и корзины
        var wishlist = new Wishlist(Guid.NewGuid(), user);
        var cart = new Cart(Guid.NewGuid(), user);
        user.SetWishlistId(wishlist.Id);
        user.SetCartId(cart.Id);
        Console.WriteLine($"Создан вишлист: {wishlist}");
        Console.WriteLine($"Создана корзина: {cart}\n");

        // Создание бренда
        var brand = new Brand(
            Guid.NewGuid(),
            new BrandName("Chanel"),
            new LogoUrl("https://example.com/chanel-logo.png"),
            new DescriptionText("Французский дом моды, основанный Коко Шанель"));
        Console.WriteLine($"Создан бренд: {brand}\n");

        // Создание семейства ароматов
        var family = new FragranceFamily(
            Guid.NewGuid(),
            new PerfumeName("Цветочные"));
        Console.WriteLine($"Создано семейство ароматов: {family}\n");

        // Создание нот
        var note1 = new Note(Guid.NewGuid(), new PerfumeName("Бергамот"), NoteType.Top);
        var note2 = new Note(Guid.NewGuid(), new PerfumeName("Жасмин"), NoteType.Heart);
        var note3 = new Note(Guid.NewGuid(), new PerfumeName("Ваниль"), NoteType.Base);
        Console.WriteLine("Созданы ноты:");
        Console.WriteLine($"  {note1}");
        Console.WriteLine($"  {note2}");
        Console.WriteLine($"  {note3}\n");

        // Создание парфюма
        var perfume = new Perfume(
            Guid.NewGuid(),
            brand.Id,
            family.Id,
            new PerfumeName("Chanel No. 5"),
            new DescriptionText("Легендарный аромат, созданный в 1921 году"),
            Longevity.Long,
            new LogoUrl("https://example.com/chanel-no5.jpg"));
        Console.WriteLine($"Создан парфюм: {perfume}\n");

        // Добавление нот к парфюму
        perfume.AddNote(note1);
        perfume.AddNote(note2);
        perfume.AddNote(note3);
        Console.WriteLine($"Ноты добавлены к парфюму. Всего нот: {perfume.Notes.Count}\n");

        // Добавление вариантов
        var variant1 = new PerfumeVariant(Guid.NewGuid(), perfume.Id, new Volume(30), new Price(8999.99m), new Sku("CH-N5-30"), 10);
        var variant2 = new PerfumeVariant(Guid.NewGuid(), perfume.Id, new Volume(50), new Price(12999.99m), new Sku("CH-N5-50"), 5);
        var variant3 = new PerfumeVariant(Guid.NewGuid(), perfume.Id, new Volume(100), new Price(18999.99m), new Sku("CH-N5-100"), 3);
        perfume.AddVariant(variant1);
        perfume.AddVariant(variant2);
        perfume.AddVariant(variant3);
        Console.WriteLine("Добавлены варианты парфюма:");
        Console.WriteLine($"  {variant1}");
        Console.WriteLine($"  {variant2}");
        Console.WriteLine($"  {variant3}\n");

        // ===== 1. ДОБАВЛЕНИЕ ТОВАРА В КОРЗИНУ =====
        Console.WriteLine("--- 1. Добавление товара в корзину ---");
        var cartItem1 = cart.AddItem(perfume, variant2, 2);
        Console.WriteLine($"Добавлен товар: {cartItem1}");
        Console.WriteLine($"Товаров в корзине: {cart.Items.Count}\n");

        // ===== 2. ДОБАВЛЕНИЕ ДРУГОГО ТОВАРА =====
        Console.WriteLine("--- 2. Добавление другого товара в корзину ---");
        var cartItem2 = cart.AddItem(perfume, variant1, 1);
        Console.WriteLine($"Добавлен товар: {cartItem2}");
        Console.WriteLine($"Товаров в корзине: {cart.Items.Count}\n");

        // ===== 3. ИЗМЕНЕНИЕ КОЛИЧЕСТВА =====
        Console.WriteLine("--- 3. Изменение количества в корзине ---");
        cart.UpdateItemQuantity(cartItem1.Id, 3);
        Console.WriteLine($"Количество изменено на: {cartItem1.Quantity}\n");

        // ===== 4. УДАЛЕНИЕ ТОВАРА ИЗ КОРЗИНЫ =====
        Console.WriteLine("--- 4. Удаление товара из корзины ---");
        cart.RemoveItem(cartItem2.Id);
        Console.WriteLine($"Товаров в корзине после удаления: {cart.Items.Count}\n");

        // ===== 5. ОЧИСТКА КОРЗИНЫ =====
        Console.WriteLine("--- 5. Очистка корзины ---");
        cart.Clear();
        Console.WriteLine($"Товаров в корзине после очистки: {cart.Items.Count}\n");

        // ===== 6. ДОБАВЛЕНИЕ В ВИШЛИСТ =====
        Console.WriteLine("--- 6. Добавление в вишлист ---");
        var wishlistItem1 = wishlist.AddItem(perfume, variant3);
        Console.WriteLine($"Добавлен товар в вишлист: {wishlistItem1}\n");

        // ===== 7. ДОБАВЛЕНИЕ ЕЩЁ ОДНОГО В ВИШЛИСТ =====
        Console.WriteLine("--- 7. Добавление ещё одного товара в вишлист ---");
        var wishlistItem2 = wishlist.AddItem(perfume, variant1);
        Console.WriteLine($"Добавлен товар в вишлист: {wishlistItem2}");
        Console.WriteLine($"Товаров в вишлисте: {wishlist.Items.Count}\n");

        // ===== 8. УДАЛЕНИЕ ИЗ ВИШЛИСТА =====
        Console.WriteLine("--- 8. Удаление из вишлиста ---");
        wishlist.RemoveItem(wishlistItem2.Id);
        Console.WriteLine($"Товаров в вишлисте после удаления: {wishlist.Items.Count}\n");

        // ===== 9. ОЧИСТКА ВИШЛИСТА =====
        Console.WriteLine("--- 9. Очистка вишлиста ---");
        wishlist.Clear();
        Console.WriteLine($"Товаров в вишлисте после очистки: {wishlist.Items.Count}\n");

        // ===== 10. ПРОСМОТР ВАРИАНТОВ ПАРФЮМА =====
        Console.WriteLine("--- 10. Просмотр вариантов парфюма ---");
        Console.WriteLine($"Парфюм: {perfume.Name.Value}");
        Console.WriteLine($"Вариантов: {perfume.Variants.Count}");
        foreach (var v in perfume.Variants)
        {
            Console.WriteLine($"  {v}");
        }
        Console.WriteLine();

        // ===== 11. ПРОСМОТР НОТ ПАРФЮМА =====
        Console.WriteLine("--- 11. Просмотр нот парфюма ---");
        Console.WriteLine($"Парфюм: {perfume.Name.Value}");
        Console.WriteLine($"Нот: {perfume.Notes.Count}");
        foreach (var n in perfume.Notes)
        {
            Console.WriteLine($"  {n}");
        }
        Console.WriteLine();

        // ===== 12. УДАЛЕНИЕ НОТЫ ИЗ ПАРФЮМА =====
        Console.WriteLine("--- 12. Удаление ноты из парфюма ---");
        Console.WriteLine($"Нот до удаления: {perfume.Notes.Count}");
        perfume.RemoveNote(note3.Id);
        Console.WriteLine($"Нот после удаления: {perfume.Notes.Count}\n");

        // ===== 13. УДАЛЕНИЕ ВАРИАНТА ИЗ ПАРФЮМА =====
        Console.WriteLine("--- 13. Удаление варианта из парфюма ---");
        Console.WriteLine($"Вариантов до удаления: {perfume.Variants.Count}");
        perfume.RemoveVariant(variant3.Id);
        Console.WriteLine($"Вариантов после удаления: {perfume.Variants.Count}\n");

        // ===== 14. ИЗМЕНЕНИЕ ЦЕНЫ ВАРИАНТА =====
        Console.WriteLine("--- 14. Изменение цены варианта ---");
        Console.WriteLine($"Старая цена: {variant1.Price.Value}");
        variant1.SetPrice(new Price(9999.99m));
        Console.WriteLine($"Новая цена: {variant1.Price.Value}\n");

        // ===== 15. ИЗМЕНЕНИЕ SKU =====
        Console.WriteLine("--- 15. Изменение SKU ---");
        Console.WriteLine($"Старый SKU: {variant1.Sku.Value}");
        variant1.SetSku(new Sku("CH-N5-30-NEW"));
        Console.WriteLine($"Новый SKU: {variant1.Sku.Value}\n");

        // ===== 16. УПРАВЛЕНИЕ СКЛАДОМ =====
        Console.WriteLine("--- 16. Управление складом ---");
        Console.WriteLine($"На складе: {variant1.QuantityInStock}");
        variant1.DecreaseStock(3);
        Console.WriteLine($"После бронирования 3 шт: {variant1.QuantityInStock}");
        variant1.IncreaseStock(5);
        Console.WriteLine($"После поставки 5 шт: {variant1.QuantityInStock}");
        variant1.SetQuantityInStock(20);
        Console.WriteLine($"После инвентаризации: {variant1.QuantityInStock}\n");

        // ===== 17. АКТИВАЦИЯ/ДЕАКТИВАЦИЯ ПАРФЮМА =====
        Console.WriteLine("--- 17. Активация/деактивация парфюма ---");
        Console.WriteLine($"Активен: {perfume.IsActive}");
        perfume.SetActive(false);
        Console.WriteLine($"После деактивации: {perfume.IsActive}");
        perfume.SetActive(true);
        Console.WriteLine($"После активации: {perfume.IsActive}\n");

        // ===== 18. СМЕНА ИМЕНИ ПОЛЬЗОВАТЕЛЯ =====
        Console.WriteLine("--- 18. Смена имени пользователя ---");
        Console.WriteLine($"Старое имя: {user.Username}");
        user.ChangeUsername("FragranceMaster");
        Console.WriteLine($"Новое имя: {user.Username}\n");

        // ===== 19. ДЕМОНСТРАЦИЯ ИСКЛЮЧЕНИЙ =====
        Console.WriteLine("--- 19. Демонстрация исключений ---\n");

        Console.WriteLine("19.1. BrandName с пустой строкой:");
        try { var _ = new BrandName(""); }
        catch (Exception ex) { Console.WriteLine($"  {ex.GetType().Name}: {ex.Message}\n"); }

        Console.WriteLine("19.2. BrandName длиннее 100 символов:");
        try { var _ = new BrandName(new string('a', 101)); }
        catch (Exception ex) { Console.WriteLine($"  {ex.GetType().Name}: {ex.Message}\n"); }

        Console.WriteLine("19.3. PerfumeName с пустой строкой:");
        try { var _ = new PerfumeName(""); }
        catch (Exception ex) { Console.WriteLine($"  {ex.GetType().Name}: {ex.Message}\n"); }

        Console.WriteLine("19.4. PerfumeName длиннее 100 символов:");
        try { var _ = new PerfumeName(new string('a', 101)); }
        catch (Exception ex) { Console.WriteLine($"  {ex.GetType().Name}: {ex.Message}\n"); }

        Console.WriteLine("19.5. Price = 0:");
        try { var _ = new Price(0); }
        catch (Exception ex) { Console.WriteLine($"  {ex.GetType().Name}: {ex.Message}\n"); }

        Console.WriteLine("19.6. Price = -500:");
        try { var _ = new Price(-500); }
        catch (Exception ex) { Console.WriteLine($"  {ex.GetType().Name}: {ex.Message}\n"); }

        Console.WriteLine("19.7. Volume = 0:");
        try { var _ = new Volume(0); }
        catch (Exception ex) { Console.WriteLine($"  {ex.GetType().Name}: {ex.Message}\n"); }

        Console.WriteLine("19.8. Sku с пустой строкой:");
        try { var _ = new Sku(""); }
        catch (Exception ex) { Console.WriteLine($"  {ex.GetType().Name}: {ex.Message}\n"); }

        Console.WriteLine("19.9. Sku длиннее 50 символов:");
        try { var _ = new Sku(new string('X', 51)); }
        catch (Exception ex) { Console.WriteLine($"  {ex.GetType().Name}: {ex.Message}\n"); }

        Console.WriteLine("19.10. Дубликат варианта в Perfume:");
        try { perfume.AddVariant(new PerfumeVariant(Guid.NewGuid(), perfume.Id, new Volume(30), new Price(5000), new Sku("TST-30"), 5)); }
        catch (Exception ex) { Console.WriteLine($"  {ex.GetType().Name}: {ex.Message}\n"); }

        Console.WriteLine("19.11. Дубликат ноты в Perfume:");
        try { perfume.AddNote(note1); }
        catch (Exception ex) { Console.WriteLine($"  {ex.GetType().Name}: {ex.Message}\n"); }

        Console.WriteLine("19.12. Отрицательное количество в корзину:");
        try { cart.AddItem(perfume, variant1, -5); }
        catch (Exception ex) { Console.WriteLine($"  {ex.GetType().Name}: {ex.Message}\n"); }

        Console.WriteLine("19.13. Количество 0 в корзину:");
        try { cart.AddItem(perfume, variant1, 0); }
        catch (Exception ex) { Console.WriteLine($"  {ex.GetType().Name}: {ex.Message}\n"); }

        Console.WriteLine("19.14. Превышение остатка на складе:");
        try { cart.AddItem(perfume, variant1, 1000); }
        catch (Exception ex) { Console.WriteLine($"  {ex.GetType().Name}: {ex.Message}\n"); }

        Console.WriteLine("19.15. Неактивный парфюм в корзину:");
        perfume.SetActive(false);
        try { cart.AddItem(perfume, variant1, 1); }
        catch (Exception ex) { Console.WriteLine($"  {ex.GetType().Name}: {ex.Message}\n"); }
        perfume.SetActive(true);

        Console.WriteLine("19.16. Неактивный парфюм в вишлист:");
        perfume.SetActive(false);
        try { wishlist.AddItem(perfume, variant1); }
        catch (Exception ex) { Console.WriteLine($"  {ex.GetType().Name}: {ex.Message}\n"); }
        perfume.SetActive(true);

        Console.WriteLine("19.17. Дубликат в корзине:");
        cart.AddItem(perfume, variant1, 1);
        try { cart.AddItem(perfume, variant1, 1); }
        catch (Exception ex) { Console.WriteLine($"  {ex.GetType().Name}: {ex.Message}\n"); }
        cart.Clear();

        Console.WriteLine("19.18. Дубликат в вишлисте:");
        wishlist.AddItem(perfume, variant1);
        try { wishlist.AddItem(perfume, variant1); }
        catch (Exception ex) { Console.WriteLine($"  {ex.GetType().Name}: {ex.Message}\n"); }
        wishlist.Clear();

        Console.WriteLine("19.19. Удаление несуществующего товара из корзины:");
        try { cart.RemoveItem(Guid.NewGuid()); }
        catch (Exception ex) { Console.WriteLine($"  {ex.GetType().Name}: {ex.Message}\n"); }

        Console.WriteLine("19.20. Удаление несуществующего товара из вишлиста:");
        try { wishlist.RemoveItem(Guid.NewGuid()); }
        catch (Exception ex) { Console.WriteLine($"  {ex.GetType().Name}: {ex.Message}\n"); }

        Console.WriteLine("19.21. Обновление количества несуществующего товара:");
        try { cart.UpdateItemQuantity(Guid.NewGuid(), 5); }
        catch (Exception ex) { Console.WriteLine($"  {ex.GetType().Name}: {ex.Message}\n"); }

        Console.WriteLine("19.22. Обновление количества на 0:");
        var tempItem = cart.AddItem(perfume, variant1, 1);
        try { cart.UpdateItemQuantity(tempItem.Id, 0); }
        catch (Exception ex) { Console.WriteLine($"  {ex.GetType().Name}: {ex.Message}\n"); }
        cart.Clear();

        Console.WriteLine("19.23. Отрицательное списание со склада:");
        try { variant1.DecreaseStock(-5); }
        catch (Exception ex) { Console.WriteLine($"  {ex.GetType().Name}: {ex.Message}\n"); }

        Console.WriteLine("19.24. Списание больше остатка:");
        try { variant1.DecreaseStock(1000); }
        catch (Exception ex) { Console.WriteLine($"  {ex.GetType().Name}: {ex.Message}\n"); }

        Console.WriteLine("19.25. Отрицательное количество на складе:");
        try { variant1.SetQuantityInStock(-10); }
        catch (Exception ex) { Console.WriteLine($"  {ex.GetType().Name}: {ex.Message}\n"); }

        Console.WriteLine("19.26. User с null username:");
        try { var _ = new User(Guid.NewGuid(), null!); }
        catch (Exception ex) { Console.WriteLine($"  {ex.GetType().Name}: {ex.Message}\n"); }

        Console.WriteLine("19.27. Brand с null BrandName:");
        try { var _ = new Brand(Guid.NewGuid(), null!, new LogoUrl("logo.png"), new DescriptionText("desc")); }
        catch (Exception ex) { Console.WriteLine($"  {ex.GetType().Name}: {ex.Message}\n"); }

        Console.WriteLine("19.28. Perfume с null PerfumeName:");
        try { var _ = new Perfume(Guid.NewGuid(), brand.Id, family.Id, null!, new DescriptionText("desc"), Longevity.Medium, new LogoUrl("img.jpg")); }
        catch (Exception ex) { Console.WriteLine($"  {ex.GetType().Name}: {ex.Message}\n"); }

        Console.WriteLine("19.29. CartItem с количеством 0:");
        try { var _ = new CartItem(Guid.NewGuid(), cart.Id, perfume.Id, variant1.Id, new PerfumeName("Test"), new Volume(50), new Price(100), 0); }
        catch (Exception ex) { Console.WriteLine($"  {ex.GetType().Name}: {ex.Message}\n"); }

        Console.WriteLine("19.30. ChangeUsername на пустую строку:");
        try { user.ChangeUsername(""); }
        catch (Exception ex) { Console.WriteLine($"  {ex.GetType().Name}: {ex.Message}\n"); }

        // ===== 20. ДЕМОНСТРАЦИЯ TOSTRING() =====
        Console.WriteLine("--- 20. Демонстрация ToString() ---");
        Console.WriteLine($"User:             {user}");
        Console.WriteLine($"Brand:            {brand}");
        Console.WriteLine($"FragranceFamily:  {family}");
        Console.WriteLine($"Note1:            {note1}");
        Console.WriteLine($"Note2:            {note2}");
        Console.WriteLine($"Note3:            {note3}");
        Console.WriteLine($"Perfume:          {perfume}");
        Console.WriteLine($"PerfumeVariant1:  {variant1}");
        Console.WriteLine($"PerfumeVariant2:  {variant2}");
        Console.WriteLine($"Cart:             {cart}");
        Console.WriteLine($"CartItem1:        {cartItem1}");
        Console.WriteLine($"Wishlist:         {wishlist}");
        Console.WriteLine($"WishlistItem1:    {wishlistItem1}");
    }
}