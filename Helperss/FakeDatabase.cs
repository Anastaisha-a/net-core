namespace Project1.Helpers
{
    static public class FakeDatabase
    {
        static public List<Product> _products = new List<Product>() {
            new Product{
                Id = 1,
                Name = "Курица",
                Price = 364,
                Quantity = 5

            },
            new Product{
                Id = 2,
                Name = "Ручка",
                Price = 450,
                Quantity = 47

            },
            new Product{
                Id = 3,
                Name = "Ноутбук",
                Price = 67233,
                Quantity = 3

            },
            new Product{
                Id = 4,
                Name = "Толстовка",
                Price = 1380,
                Quantity = 15

            }
        };
    }
}
