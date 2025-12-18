using System.Net.Sockets;

namespace P2PSystemDemo
{
    public class ConnectionManager
    {
        private readonly Dictionary<string, TcpClient> _peers = new();
        public void AddPeer(string id, TcpClient client) => _peers[id] = client;
        public List<TcpClient> GetAll() => _peers.Values.ToList();
    }
}