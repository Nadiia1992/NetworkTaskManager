using ClassLibrarySerialization;
using CLibraryMyCommand;
using CLibraryMyProcess;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text;


namespace WinForms_Server_TaskManagerage
{
    class Program
    {
        public static void Main()
        {

            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Socket s = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            IPAddress ip = IPAddress.Any;
            IPEndPoint ep = new IPEndPoint(ip, 49152);
            s.Bind(ep);
            s.Listen(10);

            try
            {
                Console.WriteLine("Сервер розпочав роботу");
                while (true)
                {
                    Console.WriteLine("Очікує на клієнта");
                    Socket ns = s.Accept();
                    Console.WriteLine("Клієнт підключився");
                    while (ns.Connected)
                    {
                        try
                        {

                            byte[] buffer = new byte[65535];
                            int bytesRec = ns.Receive(buffer);
                            Serialization_Deserialization sd = new Serialization_Deserialization();
                            if (bytesRec == 0)
                            {
                                Console.WriteLine("Клієнт відключився.");
                                break;
                            }

                            CMyCommand cmd = sd.DeserializeObject<CMyCommand>(buffer, bytesRec);


                            switch (cmd.NameOfCommand)
                            {
                                case "Connect":
                                    {
                                        Console.WriteLine($"Клієнт {cmd.Path}  авторизований.");
                                        break;
                                    }
                                case "ListProcess":
                                    {
                                        List<CMyProcess> processList = new List<CMyProcess>();

                                        foreach (Process p in Process.GetProcesses())
                                        {
                                            processList.Add(new CMyProcess
                                            {
                                                ProcessId = p.Id,
                                                Name = p.ProcessName
                                            });
                                        }
                                        ns.Send(sd.SerializeObject(processList));
                                        break;
                                    }
                                case "CreateProcess":
                                    {
                                        Process.Start(cmd.Path);
                                        break;
                                    }

                                case "KillProcess":
                                    {
                                        Process.GetProcessById(cmd.IDProcess).Kill();
                                        break;
                                    }
                                default:
                                    Console.WriteLine("Невідома команда");
                                    break;
                            }
                        }

                        catch (SocketException ex)
                        {
                            Console.WriteLine(ex.Message);

                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.Message);
                        }
                    }
                    ns.Close();
                    Console.WriteLine("З'єднання з клієнтом закрито.");
                }
            }
            catch (SocketException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}

            