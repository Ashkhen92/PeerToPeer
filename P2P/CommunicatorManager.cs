using P2PSystemDemo;

// Հաղորդակցության կառավարիչ, որը պատասխանատու է հաղորդագրությունների ուղարկման համար:
public class CommunicatorManager
{
    // ում է պետք ուղարկել հաղորդագրությունը
    private readonly ConnectionManager _conn;
    // տվյալների փոխանցում
    private readonly ITransport _trans;

    public CommunicatorManager(ConnectionManager conn, ITransport trans)
    {
        _conn = conn; 
        _trans = trans;
    }
   
    // Համատարած հաղորդագրություն ուղարկելու մեթոդ (Broadcast):
    // Այս մեթոդը հաղորդագրությունն ուղարկում է բոլոր միացված հանգույցներին:   
    public void Broadcast(string type, string msg)
    {
        foreach (var client in _conn.GetAll())
        {           
            _trans.Send($"{type}|{msg}", client);
        }
    }
}