using Network;
using System.Net.Sockets;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Client
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, Receiver
    {
        Transfer<MSG> transfer;

        public MainWindow()
        {
            InitializeComponent();

            TcpClient client = new TcpClient("localhost", 12345);
            transfer = new Transfer<MSG>(client);

            transfer.OnMessageReceived += (sender, msg) => ReceiveMessage(msg, transfer);
            transfer.OnDisconnected += (sender, e) => TransferDisconnected(transfer);
        }

        public void ReceiveMessage(MSG m, Transfer<MSG> t)
        {

        }

        public void TransferDisconnected(Transfer<MSG> t)
        {
            return;
        }

        public void AddDebugInfo(Transfer<MSG> t, String m, bool sent)
        {
            return;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (searchbox.Text != "")
            {
                transfer.Send(new MSG { type = MSG.Type.SEARCH, searchMessage = searchbox.Text });
            }
        }
    }
}