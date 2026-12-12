public sealed class ForgeInterfaceCopy
{
    private readonly IConfigurationRoot copy;

    public ForgeInterfaceCopy(string webRoot)
    {
        copy = new ConfigurationBuilder().SetBasePath(webRoot)
            .AddJsonFile("content/interface.json", optional: false, reloadOnChange: true).Build();
    }

    public string Label(string key) => copy[key] ?? key;
}

