using CSJSExporter.Other_stuff;

namespace CSJSExporter
{
    public class Program
    {
        public static void Main(string[] args)
        {
            List<Product> products = new List<Product>()
            {
                new Product("Ноутбук", 20),
                new Product("Носки", 5),
                new Product("Фигурка", 7)
            };
            DataExporter exporter = new DataExporter("CSV");
            
            Console.WriteLine("--- Експорт в CSV ---");
            exporter.Export(products);
            
            Console.WriteLine("--- Експорт в JSON ---");
            exporter.SetStrategy("JSON");
            exporter.Export(products);
        }
    }
}