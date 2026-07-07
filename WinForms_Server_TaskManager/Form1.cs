using ClassLibrarySerialization;
using CLibraryMyCommand;
using CLibraryMyProcess;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace WinForms_Server_TaskManager
{
    public partial class Form1 : Form
    {
        Socket sock;
        public Form1()
        {
            InitializeComponent();
        }

        private async void Connect()
        {
            await Task.Run(() =>
            {
                try
                {
                    IPAddress ipAddr = IPAddress.Parse(textBox1.Text);
                    IPEndPoint ipEndPoint = new IPEndPoint(ipAddr, 49152);

                    sock = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

                    sock.Connect(ipEndPoint);

                    CMyCommand cmd = new CMyCommand();
                    cmd.NameOfCommand = "Connect";
                    cmd.Path = Dns.GetHostName();

                    Serialization_Deserialization sd = new Serialization_Deserialization();
                    sock.Send(sd.SerializeObject(cmd));
                
                    MessageBox.Show("Клієнт " + Dns.GetHostName() + " встановив з'єднання з " + sock.RemoteEndPoint.ToString());
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Клієнт: " + ex.Message);
                }
            });
        }

        private async void Exchange()
        {
            await Task.Run(() =>
            {
                try
                {
                    CMyCommand cmd = new CMyCommand();
                    cmd.NameOfCommand = "ListProcess";

                    Serialization_Deserialization sd = new Serialization_Deserialization();
                    byte[] msg = sd.SerializeObject(cmd);

                    sock.Send(msg);

                    byte[] bytes = new byte[65536];
                    int bytesRec = sock.Receive(bytes);

                    List<CMyProcess> list = sd.DeserializeObject<List<CMyProcess>>(bytes, bytesRec);

                    Invoke(() =>
                    {
                        listBox1.Items.Clear();

                        foreach (var p in list)
                            listBox1.Items.Add(p);
                    });

                 
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Клієнт: " + ex.Message);
                }
            });
        }



        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem == null)
                return;

            CMyProcess proc = (CMyProcess)listBox1.SelectedItem;

            CMyCommand cmd = new CMyCommand();
            cmd.NameOfCommand = "KillProcess";
            cmd.IDProcess = proc.ProcessId;

            Serialization_Deserialization sd = new Serialization_Deserialization();

            sock.Send(sd.SerializeObject(cmd));
           
        }


        private void button2_Click(object sender, EventArgs e)
        {
           

            Exchange();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            CMyCommand cmd = new CMyCommand();

            cmd.NameOfCommand = "CreateProcess";
            cmd.Path = textBox2.Text;

            Serialization_Deserialization sd = new Serialization_Deserialization();

            sock.Send(sd.SerializeObject(cmd));
            
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            try
            {
                if (sock != null)
                {
                    sock.Shutdown(SocketShutdown.Both);
                    sock.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Клієнт: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Connect();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

