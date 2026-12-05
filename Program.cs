GroceryStore store = new GroceryStore("   Пятёрочка   ");

Product milk = new Product("   Молоко   ", 90, 12);
Product bread = new Product("Хлеб", 60, 8);
Product empty = new Product("   ", -50, -3);

Console.WriteLine($">>> {store.Name}: товаров {store.Count} <<<");
Console.WriteLine();

Console.WriteLine(store.AddProduct(milk));
Console.WriteLine(store.AddProduct(bread));
Console.WriteLine(store.AddProduct(empty));
Console.WriteLine(store.AddProduct(milk));

Console.WriteLine($"Товаров: {store.Count}");
Console.WriteLine();

milk.Sell(3);
milk.Restock(5);
milk.ChangePrice(100);

bread.Sell(8);

Console.WriteLine($"Молоко: остаток {milk.Stock}, цена {milk.Price}");
Console.WriteLine($"Хлеб распродан полностью: {bread.IsSoldOut()}");
Console.WriteLine($"Закончились товары: {store.CountSoldOut()}");
Console.WriteLine($"Товаров с остатком 5 или меньше: {store.CountLowStock(5)}");
Console.WriteLine($"Общая стоимость товаров: {store.GetTotalStockValue()}");
Console.WriteLine();

Product? found = store.FindByName("  хлеб ");
if (found != null) {
    Console.WriteLine($"Найдено: {found.Name}");
} else {
    Console.WriteLine("Не найдено");
}

Console.WriteLine($"Удалён отсутствующий товар: {store.RemoveByName("Торт")}");
Console.WriteLine($"Товаров после проверок: {store.Count}");
Console.WriteLine();

List<Product> all = store.GetProducts();
foreach (Product product in all) {
    Console.WriteLine(product.GetInfo());
    Console.WriteLine();
}
