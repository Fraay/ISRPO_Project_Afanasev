public class GroceryStore {
    private List<Product> _products = new List<Product>();

    public string Name { get; private set; }

    public int Count {
        get {
            return _products.Count;
        }
    }

    public GroceryStore(string name) {
        if (string.IsNullOrWhiteSpace(name)) {
            Name = "Пятёрочка";
        } else {
            Name = name.Trim();
        }
    }

    public bool AddProduct(Product product) {
        if (product == null) {
            return false;
        }
        if (FindByName(product.Name) != null) {
            return false;
        }

        _products.Add(product);
        return true;
    }

    public Product? FindByName(string name) {
        if (string.IsNullOrWhiteSpace(name)) {
            return null;
        }

        string search = name.Trim().ToLower();

        foreach (Product product in _products) {
            if (product.Name.ToLower() == search) {
                return product;
            }
        }

        return null;
    }

    public bool RemoveByName(string name) {
        Product? product = FindByName(name);
        if (product == null) {
            return false;
        }
        return _products.Remove(product);
    }

    public int CountSoldOut() {
        int count = 0;
        foreach (Product product in _products) {
            if (product.IsSoldOut()) {
                count++;
            }
        }
        return count;
    }

    public List<Product> GetProducts() {
        return new List<Product>(_products);
    }

    public int CountLowStock(int limit) {
        if (limit < 0) {
            return 0;
        }

        int count = 0;
        foreach (Product product in _products) {
            if (product.Stock <= limit && product.Stock > 0) {
                count++;
            }
        }
        return count;
    }

    public int GetTotalStockValue() {
        int total = 0;
        foreach (Product product in _products) {
            total += product.Price * product.Stock;
        }
        return total;
    }
}
