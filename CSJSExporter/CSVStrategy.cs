using System.Reflection;
using System.Text;

namespace CSJSExporter;

public class CSVStrategy : IExportStrategy
{
    public void Export(IEnumerable<object> objects)
    {
        if (objects is System.Collections.IList)
        {
            StringBuilder sb = new StringBuilder();
            List<object> lobj = objects.ToList();
            string name = $"../../../ExportedCSV{DateTime.Now:yyyy-MM-dd(HHmmss)}.csv";
            
            File.Create(name).Close();
            PropertyInfo[] properties = GetProperies(lobj).Item2;
            sb.AppendLine(GetProperies(lobj).Item1);
            
            foreach (var obj in objects)
            {
                List<string> objProperties = new List<string>();
                foreach (var prop in properties)
                {
                    objProperties.Add(prop.GetValue(obj).ToString());
                }
                string objPropertiesStr = String.Join(",", objProperties);
                sb.AppendLine(objPropertiesStr);
            }
        
            File.WriteAllText(name, sb.ToString());
            Console.WriteLine(File.ReadAllText(name));
        }
        else
        {
            Console.WriteLine("[CSVStrategy] ERROR: Поддерживаются только List<>");
        }
    }

    public (string, PropertyInfo[]) GetProperies(List<object> list)
    {
        PropertyInfo[] properties = list[0].GetType().GetProperties();
        string propertiesRet = String.Join(",", properties.Select(p => p.Name));
        return (propertiesRet, properties);
    }
}