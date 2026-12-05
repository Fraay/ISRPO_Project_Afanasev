public class Product {
    private string _name = "Неизвестный товар";

    public string Name {
        get {
            return _name;
        }

        private set {
            if (string.IsNullOrWhiteSpace(value)) {
                _name = "Неизвестный товар";
                return;
            }

            _name = value.Trim();
        }
    }

    public int Price { get; private set; }
    public int MaxPrice { get; private set; }
    public int Stock { get; private set; }
    public bool IsAvailable { get; private set; }

    public Product(string name, int price, int stock) {
        Name = name;

        MaxPrice = price;
        if (MaxPrice <= 0) {
            MaxPrice = 100;
        }
        if (MaxPrice > 1000) {
            MaxPrice = 1000;
        }

        Price = price;
        if (Price < 0) {
            Price = 0;
        }
        if (Price > MaxPrice) {
            Price = MaxPrice;
        }

        Stock = stock;
        if (Stock < 0) {
            Stock = 0;
        }

        IsAvailable = Stock > 0;
    }

    public void Restock(int amount) {
        if (amount <= 0) {
            return;
        }

        Stock += amount;
        IsAvailable = true;
    }

    public void Sell(int amount) {
        if (amount <= 0) {
            return;
        }
        if (amount > Stock) {
            return;
        }

        Stock -= amount;
        if (Stock == 0) {
            IsAvailable = false;
        }
    }

    public void ChangePrice(int newPrice) {
        if (newPrice < 0) {
            return;
        }
        if (newPrice > MaxPrice) {
            return;
        }

        Price = newPrice;
    }

    public bool IsSoldOut() {
        return Stock == 0;
    }

    public string GetInfo() {
        return $"=== {Name} ===\n" +
               $"Цена: {Price}/{MaxPrice}\n" +
               $"Остаток: {Stock}\n" +
               $"В наличии: {IsAvailable}";
    }
}
