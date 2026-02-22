namespace CSJSExporter;

public class DataExporter
{
    
    protected IExportStrategy Strategy{get;set;}

    public DataExporter(bool strategy)
    {
        SetStrategy(strategy);
    }
    
    public DataExporter(string strategy)
    {
        SetStrategy(strategy);
    }
    
    public void SetStrategy(bool json)
    {
        if (json)
        {
            Console.WriteLine("[DataExporter] LOG: Стратегия обновлена на JSON");
            Strategy = new JSONStrategy();
        }
        else
        {
            Console.WriteLine("[DataExporter] LOG: Стратегия обновлена на CSV");
            Strategy = new CSVStrategy();
        }
    }

    public void SetStrategy(string strategyName)
    {
        if (strategyName == "JSON")
        {
            Console.WriteLine("[DataExporter] LOG: Стратегия обновлена на JSON");
            Strategy = new JSONStrategy();
        }
        else if (strategyName == "CSV")
        {
            Console.WriteLine("[DataExporter] LOG: Стратегия обновлена на CSV");
            Strategy = new CSVStrategy();
        }
        else
        {
            Console.WriteLine("[DataExporter] ERROR: Неизвестная стратегия");
        }
    }

    public void Export(IEnumerable<object> objects)
    {
        if (Strategy is JSONStrategy)
        {
            JSONStrategy json = new JSONStrategy();
            json.Export(objects);
        }
        else
        {
            CSVStrategy csv = new CSVStrategy();
            csv.Export(objects);
        }
    }
}