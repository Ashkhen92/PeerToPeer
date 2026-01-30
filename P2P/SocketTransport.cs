using System.Net.Sockets;
using System.Text;

namespace P2PSystemDemo
{
    public class SocketTransport : ITransport
    {
        // ուղղարկում է տվյալներ
        public void Send(string data, TcpClient client)
        {
            try
            {
                string encrypted = CryptoHelper.Encrypt(data);
                byte[] bytes = Encoding.UTF8.GetBytes(encrypted + "<EOF>");
                client.GetStream().Write(bytes, 0, bytes.Length);
            }
            catch { /*  հետագայում ավելացնել */ }
        }

        // ստանում է տվյալներ
        public string Receive(TcpClient client)
        {
            byte[] buffer = new byte[2048];
            int read = client.GetStream().Read(buffer, 0, buffer.Length);

            string encrypted = Encoding.UTF8
                .GetString(buffer, 0, read)
                .Replace("<EOF>", "");

            return CryptoHelper.Decrypt(encrypted);
        }
    }
}