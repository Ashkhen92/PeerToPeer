using System.Net.Sockets;

namespace P2PSystemDemo
{
    public interface ITransport
    {
        void Send(string data, TcpClient client);
        string Receive(TcpClient client);
    }
}