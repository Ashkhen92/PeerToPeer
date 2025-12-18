
//  այս bootstrapserver class-ը նախատեսված է ֆայլի մեջ գրանցված peer-երի port-երը գրելու,
//  ինչպես նաև գրանցումից դուրս գալը ապահովելու համար
public static class BootstrapServer
{
    private static readonly string RegistryPath = Path.Combine(Path.GetTempPath(), "p2p_nodes.txt");
    private static readonly object _fileLock = new object();

    // ընթացիկ port-Ի գրանցում 
    public static void Register(int port)
    {
        lock (_fileLock)
        {
            File.AppendAllLines(RegistryPath, new[] { port.ToString() });
        }
    }

    // ընթացիկ port-ի գրանցումից հանում 
    public static void Unregister(int port)
    {
        lock (_fileLock)
        {
            if (!File.Exists(RegistryPath)) return;

            // ընթացիկ port-Ի գրանցում այն չպետք է արդեն գրանցված լինի
            var remainingPeers = File.ReadAllLines(RegistryPath)
                                     .Where(line => line != port.ToString())
                                     .ToList();

            File.WriteAllLines(RegistryPath, remainingPeers);
            Console.WriteLine($"[Bootstrap] Port {port} removed from registry.");
        }
    }

    // տրվում են գրանցված բոլոր node-երի port-երը բացառությամբ հարցման port-ի
    public static List<int> GetPeers(int myPort)
    {
        if (!File.Exists(RegistryPath)) return new List<int>();
        return File.ReadAllLines(RegistryPath)
                   .Select(int.Parse)
                   .Where(p => p != myPort)
                   .Distinct()
                   .ToList();
    }
}