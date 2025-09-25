using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace IoSocketDemo
{
    using IoSocketDemo.Models;
    using Newtonsoft.Json.Linq;
    using Quobject.SocketIoClientDotNet.Client;
   
    public class SocketManager
    {
        private Socket socket;

        public void Connect (Action<ParkingMessage> onMessage)
        {
            try
            {
                socket = IO.Socket(Constants.SOCKET_URL_CONST);

                socket.On(Socket.EVENT_CONNECT, () =>
                {
                    Console.WriteLine(" Socket.IO Connected");
                });

                socket.On("chanel name", (data) =>     //enter channel name
                {
                    if (data is JObject json)
                    {
                        var var1 = json.Value<string>("var1");
                        var var2 = json.Value<string>("var2");
                        var var3 = json.Value<string>("var3");

                        Console.WriteLine($" Got message: var1={var1} var2={var2} var3={var3}");

                        MainThread.BeginInvokeOnMainThread(() =>
                        {
                            onMessage(new ParkingMessage(var1, var2, var3));
                        
                     
                        });
                    }
                });

                socket.On(Socket.EVENT_CONNECT_ERROR, (err) =>
                {
                    Console.WriteLine($"Connect Error: {err}");
                });

                socket.On(Socket.EVENT_DISCONNECT, (reason) =>
                {
                    Console.WriteLine($" Disconnected: {reason}");
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex}");
            }
        }

        public void Disconnect()
        {
            socket?.Disconnect();
            socket?.Off();
        }
    }

}
