using InTheHand.Net.Sockets;
using InTheHand.Net.Bluetooth;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.Devices.Bluetooth;
using System.Net.Sockets;
using System.Net;

namespace Mediote {
    public class Communications {

        BluetoothAdapter adapter;
        
        BluetoothListener listener;
        BluetoothClient client;
        Control control;
        public bool deviceConnected;

        public Communications(Control ctrl) {
            
            new Task(() => {
                listenBT();
            }).Start();

            new Task(() => {
                listenWifi();
            }).Start();

            control = ctrl;

        }

        void startThreads() {
            Thread thread = new Thread(receive);
            thread.Start();

            Thread thread2 = new Thread(checkConnection);
            thread2.Start();
        }

        void checkConnection() {
            lastResponse = getCurrentTime();
            while(!stop) {

                if(stop) break;

                send("COMMTEST");

                if(getCurrentTime() - lastResponse > 2000) {
                    Console.WriteLine("timed out");
                    disconnect();
                }
                Thread.Sleep(1000);
            }
        }

        public event EventHandler connected, disconnected;
        bool btWaiting;

        public async void listenBT() {

            if(adapter == null) {
                var adapterTask = BluetoothAdapter.GetDefaultAsync();
                adapterTask.Wait();
                adapter = adapterTask.GetResults();
            }

            if(adapter == null) {
                Console.WriteLine("Bluetooth adapter not found");
                return;
            }

            Guid guid = new Guid("00001101-0000-1000-8000-00805F9B34FB");
            listener = new BluetoothListener(guid);

            try {
                listener.Start();
                btWaiting = true;
                var accept = listener.AcceptBluetoothClientAsync();
                var waiter = accept.GetAwaiter();

                waiter.OnCompleted(() => {
                    btWaiting = false;
                    
                    listener.Stop();

                    client = accept.Result;
                    stream = client.GetStream();

                    if(client != null) {
                        Console.WriteLine(client.RemoteMachineName + " connected");
                        connected?.Invoke(client.RemoteMachineName, EventArgs.Empty);
                        connectedDevice = client.RemoteMachineName;
                        deviceConnected = true;
                        control.getInfo();
                        control.updateSessions();
                        stop = false;
                        startThreads();
                    }
                });
                
               
            } catch(InvalidOperationException e) {
                Console.WriteLine(e.Message);
                Console.WriteLine(e.StackTrace);
            }

            

            
            
        }

        int port = 6381;
        UdpClient udpClient;
        IPEndPoint endPoint;
        void listenWifi() {
            if(udpClient == null) {
                udpClient = new UdpClient(AddressFamily.InterNetwork);
                udpClient.EnableBroadcast = true;
                udpClient.MulticastLoopback = false;
                IPAddress address = IPAddress.Parse("235.235.235.230");
                endPoint = new IPEndPoint(address, port);
                udpClient.Client.Bind(new IPEndPoint(IPAddress.Any, port));
                udpClient.JoinMulticastGroup(address);
            }

            byte[] msg = Encoding.Default.GetBytes(Environment.MachineName);

            Task task = new Task(() => {
                while(true) {
                    udpClient.Send(msg, msg.Length, endPoint);
                    Console.WriteLine("PINGING");
                    Thread.Sleep(100);
                    if(deviceConnected)
                        break;
                }
            });

            task.Start();
            

            var re = udpClient.ReceiveAsync();
            re.Wait();
            byte[] response = re.Result.Buffer;
            IPEndPoint device = re.Result.RemoteEndPoint;
            string reply = Encoding.UTF8.GetString(response);
            
            Console.WriteLine(reply);

            if(reply.Contains("Mediote") && reply.Contains(localAddress().ToString())) {
                Console.WriteLine("waiting for " + device.Address);
                TcpListener tcpListener = new TcpListener(localAddress(), port);
                tcpListener.Start();
                var accept = tcpListener.AcceptSocketAsync();
                var waiter = accept.GetAwaiter();

                waiter.OnCompleted(() => {
                    socket = accept.Result;

                    if(socket != null) {

                            tcpListener.Stop();

                            
                            stream = new NetworkStream(socket);

                            Console.WriteLine(connectedDevice + " connected");

                            deviceConnected = true;
                            control.getInfo();
                            control.updateSessions();
                            stop = false;
                            startThreads();
                        }
                    });
               
            }

            
        }

        NetworkStream stream;
        bool stop;
        Socket socket;

        public static IPAddress localAddress() {
            var host = Dns.GetHostEntry(Dns.GetHostName());
            foreach(var ip in host.AddressList) {
                if(ip.AddressFamily == AddressFamily.InterNetwork) {
                    return ip;
                }
            }
            throw new Exception("No network adapters with an IPv4 address in the system!");
        }


        void receive() {
            while(!stop) {

                if(stop) break;

                try {
                    if(stream != null) {

                        if(stream.Socket.Available > 4) {
                            byte[] len = new byte[4];
                            stream.Read(len);

                            int length = BitConverter.ToInt32(len, 0);

                            if(length < 1000 * 1024) {

                                byte[] msg = new byte[length];
                                int l = stream.Read(msg);
                                //Console.WriteLine(l + " " + msg.Length);
                                string message = Encoding.UTF8.GetString(msg);

                                //Console.WriteLine(message);

                                run(message);
                            }
                            else {
                                byte[] buffer = new byte[stream.Socket.Available];
                                stream.Read(buffer);

                                Console.WriteLine(Encoding.UTF8.GetString(buffer));
                            }
                        }

                    }
                } catch (IOException e){

                }
            }
        }

        long lastResponse;

        void run(string msg) {

            switch(msg) {
                case "play": control.playpause(); break;
                case "next": control.next(); break;
                case "previous": control.previous(); break;
                case "COMMTESTRE": lastResponse = getCurrentTime(); break;
            }

            if(msg.Contains("SESSION: ")) {
                string s = msg.Replace("SESSION: ", "");
                control.changeApp(s);
            }

            if(msg.Contains("NAME: ")) {
                connectedDevice = msg.Replace("NAME: ", "");
                connected?.Invoke(connectedDevice, EventArgs.Empty);
            }

        }

        long getCurrentTime() {
            return DateTime.Now.Ticks / TimeSpan.TicksPerMillisecond;
        }

        public void sendMediaInfo(string artist, string title) {
            send("ARTIST: " + artist);
            send("TITLE: " + title);
        }

        public void sendSession(string name) {
            send("SESSION: " + name);
        }

        void send(string msg) {
            if(stream != null) {
                byte[] message = Encoding.UTF8.GetBytes(msg);

                int length = message.Length;
                byte[] len = BitConverter.GetBytes(length);

                byte[] data = new byte[message.Length + 4];

                Array.Copy(len, data, 4);
                Array.Copy(message, 0, data, 4, message.Length);

                try {
                    stream.WriteAsync(data);
                }
                catch(Exception e) {
                    Console.WriteLine(e.StackTrace);
                    disconnect();
                }
            }
        }
        string connectedDevice;
        public void disconnect() {

            stop = true;

            if(connectedDevice != null)
                Console.WriteLine(connectedDevice + " disconnected");

           
            stream.Dispose();
            disconnected?.Invoke(this, EventArgs.Empty);
            deviceConnected = false;
            if(!btWaiting)
                listenBT();
            listenWifi();
        }

    }
}
