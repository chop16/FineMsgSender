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
using System.Net.Sockets;
using System.Configuration;
using System.Net;

namespace FineMsgSender
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
    }

    public class Client
    {
        NetworkStream stream;
        public Client(int port, string unparsedIP)
        {
            
            TcpClient tcpClient = new TcpClient(unparsedIP, port);

            NetworkStream networkStream = tcpClient.GetStream();
            stream = networkStream;

        }
        private string recive()
        {
            byte[] buff = new byte[256];
            Int32 bytes = this.stream.Read(buff, 0, buff.Length);
            return Encoding.ASCII.GetString(buff);
        }

        private void send(string msg) 
        {
            byte[] buff = Encoding.ASCII.GetBytes(msg);
            this.stream.Write(buff, 0, buff.Length);

        }
    }

    public class Listener
    {
        NetworkStream stream;
        public Listener(int port)
        {
            TcpListener tcpListener = new TcpListener(getLocalIp(), port);

            NetworkStream networkStream = tcpListener.GetStream();
            stream = networkStream;
        }

        private IPAddress getLocalIp()
        {
            var host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (var ip in host.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                {
                    return ip;
                }
            }
            throw new Exception("failstate no ip :(");
        }
    }
}