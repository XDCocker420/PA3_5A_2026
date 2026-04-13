using Network;
using Server;
using System.Net;
using System.Net.Sockets;


class MyServer : Receiver
{
    WorldCitiesDbContext db = new WorldCitiesDbContext();
    List<WorldCity> worldCities;
    TcpListener server;
    List<Transfer<MSG>> clients;

    static void Main(string[] args)
    {
        MyServer server = new MyServer();
    }

    public MyServer()
    {
        

        db.Database.EnsureCreated();
        worldCities = db.WorldCities.ToList();
        server = new TcpListener(IPAddress.Any, 12345);
        clients = new List<Transfer<MSG>>();

        server.Start();

        ThreadPool.QueueUserWorkItem(o =>
        {
            while (true)
            {
                try
                {
                    TcpClient client = server.AcceptTcpClient();
                    Transfer<MSG> t = new Transfer<MSG>(client);
                    lock (clients) { clients.Add(t); }
                    t.OnMessageReceived += (sender, msg) => ReceiveMessage(msg, t);
                    t.OnDisconnected += (sender, e) => TransferDisconnected(t);
                }
                catch { }
            }
        });

        Console.ReadLine();
    }


    public void ReceiveMessage(MSG m, Transfer<MSG> t)
    {
        if (m.type == MSG.Type.SEARCH)
        {
            WorldCity result = worldCities.FirstOrDefault(c => c.City.Contains(m.searchMessage));
            t.Send(new MSG { type = MSG.Type.RESULT, searchMessage = result.City });
        }
    }

    public void TransferDisconnected(Transfer<MSG> t)
    {
        return;
    }

    public void AddDebugInfo(Transfer<MSG> t, String m, bool sent)
    {
        return;
    }
}
