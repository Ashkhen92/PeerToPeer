using P2PSystemDemo;

class Program
{
    static async Task Main(string[] args)
    {
        Console.Write("Enter Port for this node: ");
        if (!int.TryParse(Console.ReadLine(), out int port)) port = 8001;

        Node myNode = new Node(port);

        AppDomain.CurrentDomain.ProcessExit += (s, e) =>
        {
            BootstrapServer.Unregister(port);
        };

           Console.CancelKeyPress += (s, e) =>
        {
            BootstrapServer.Unregister(port);
            Environment.Exit(0);
        };

        await myNode.StartAsync();

        Console.WriteLine("--- System Online (Press Ctrl+C to exit) ---");
        while (true)
        {
            string input = Console.ReadLine()!;
            myNode.SendGossip(input);
        }
    }
}