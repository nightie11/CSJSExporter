using Newtonsoft.Json;
namespace CSJSExporter;

public class JSONStrategy : IExportStrategy
{
    public void Export(IEnumerable<object> objects)
    {
        string name = $"../../../ExportedJSON{DateTime.Now:yyyy-MM-dd(HHmmss)}.json";
        File.Create(name).Close();
        string json = Newtonsoft.Json.JsonConvert.SerializeObject(objects);
        File.WriteAllText(name,json);
        Console.WriteLine(File.ReadAllText(name));
    }
}