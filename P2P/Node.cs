using System.Net;
using System.Net.Sockets;

namespace P2PSystemDemo
{
    public class Node
    {
        private readonly int _port;
        private readonly ConnectionManager _connMgr = new();
        private readonly CommunicatorManager _commMgr;
        private readonly ITransport _transport = new SocketTransport();
        private readonly TcpListener _listener;

        public Node(int port)
        {
            _port = port;
            _commMgr = new CommunicatorManager(_connMgr, _transport);
            _listener = new TcpListener(IPAddress.Any, _port);
        }
        // Միացնում է հանգույցը, գրանցում այն Bootstrap-ում և ավտոմատ կապ հաստատում գոյություն ունեցող մասնակիցների հետ:
        public async Task StartAsync()
        {
            _listener.Start();
            _ = Task.Run(AcceptConnections);
            Console.WriteLine($"[Node] Listening on port {_port}...");

            BootstrapServer.Register(_port);
            var others = BootstrapServer.GetPeers(_port);

            foreach (var peerPort in others)
            {
                try
                {
                    var client = new TcpClient("127.0.0.1", peerPort);
                    _connMgr.AddPeer(peerPort.ToString(), client);
                    Console.WriteLine($"[Node] Auto-connected to peer on {peerPort}");
                    _ = Task.Run(() => HandlePeer(client));
                }
                catch { /* հետագայում ավելացում, եթե peer չլինի */ }
            }
        }

        // մշտապես սպասում է նոր մուտքային միացումների և ավելացնում դրանք ցանցին:
        private async Task AcceptConnections()
        {
            while (true)
            {
                var client = await _listener.AcceptTcpClientAsync();
                _connMgr.AddPeer(Guid.NewGuid().ToString(), client);
                Console.WriteLine("[Node] New incoming peer connected.");
                _ = Task.Run(() => HandlePeer(client));
            }
        }

        // Կառավարում է կոնկրետ node-ի հետ կապը՝ անընդհատ կարդալով ստացվող հաղորդագրությունները:
        private void HandlePeer(TcpClient client)
        {
            while (client.Connected)
            {
                try
                {
                    string raw = _transport.Receive(client);
                    Console.WriteLine($"[Received] {raw}");
                }
                catch { break; }
            }
        }

        // Ուղարկում է հաղորդագրություն բոլոր միացված հանգույցներին միաժամանակ:
        public void SendGossip(string msg) => _commMgr.Broadcast("GOSSIP", msg);
    }
}