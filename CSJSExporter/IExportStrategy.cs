namespace CSJSExporter;

public interface IExportStrategy
{
    public void Export(IEnumerable<object> objects);
}