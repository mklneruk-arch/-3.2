using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace лаб_3_2
{
    public interface IConnectable
    {
        void Connect(Computer target);
        void Disconnect(Computer target);
        void SendData(Computer target, string data);
        void ReceiveData(string data, Computer sender);
    }

    public abstract class Computer
    {
        public string IPAddress { get; set; }
        public int Power { get; set; }
        public string OSType { get; set; }

        public Computer(string ip, int power, string os)
        {
            IPAddress = ip;
            Power = power;
            OSType = os;
        }
    }

    public class Server : Computer, IConnectable
    {
        public int MaxConnections { get; set; }

        public Server(string ip, int power, string os, int maxConn)
            : base(ip, power, os) { MaxConnections = maxConn; }

        public void Connect(Computer target) =>
            Console.WriteLine($"Сервер {IPAddress} прийняв з'єднання від {target.IPAddress}");

        public void Disconnect(Computer target) =>
            Console.WriteLine($"Сервер {IPAddress} розірвав з'єднання з {target.IPAddress}");

        public void SendData(Computer target, string data) =>
            Console.WriteLine($"Сервер {IPAddress} передає дані [{data}] до {target.IPAddress}");

        public void ReceiveData(string data, Computer sender) =>
            Console.WriteLine($"Сервер {IPAddress} отримав дані від {sender.IPAddress}: {data}");
    }

    public class Workstation : Computer, IConnectable
    {
        public string UserName { get; set; }

        public Workstation(string ip, int power, string os, string user)
            : base(ip, power, os) { UserName = user; }

        public void Connect(Computer target) =>
            Console.WriteLine($"Робоча станція {IPAddress} (Користувач: {UserName}) підключилась до {target.IPAddress}");

        public void Disconnect(Computer target) =>
            Console.WriteLine($"Робоча станція {IPAddress} відключилась від {target.IPAddress}");

        public void SendData(Computer target, string data) =>
            Console.WriteLine($"Робоча станція {IPAddress} надсилає запит: {data}");

        public void ReceiveData(string data, Computer sender) =>
            Console.WriteLine($"Робоча станція {IPAddress} отримала відповідь від {sender.IPAddress}: {data}");
    }

    public class Router : Computer, IConnectable
    {
        public int Bandwidth { get; set; }

        public Router(string ip, int power, string os, int bandwidth)
            : base(ip, power, os) { Bandwidth = bandwidth; }

        public void Connect(Computer target) =>
            Console.WriteLine($"Маршрутизатор {IPAddress} зареєстрував пристрій {target.IPAddress}");

        public void Disconnect(Computer target) =>
            Console.WriteLine($"Маршрутизатор {IPAddress} видалив пристрій {target.IPAddress} з таблиці маршрутів");

        public void SendData(Computer target, string data) =>
            Console.WriteLine($"Маршрутизатор {IPAddress} перенаправляє пакет до {target.IPAddress}");

        public void ReceiveData(string data, Computer sender) =>
            Console.WriteLine($"Маршрутизатор {IPAddress} отримав пакет від {sender.IPAddress} для подальшої передачі");
    }

    public class Network
    {
        private List<Computer> devices = new List<Computer>();

        public void AddDevice(Computer device) => devices.Add(device);

        public void SimulateAction()
        {
            if (devices.Count < 2) return;

            var server = devices.OfType<Server>().FirstOrDefault();
            var workstation = devices.OfType<Workstation>().FirstOrDefault();
            var router = devices.OfType<Router>().FirstOrDefault();

            if (workstation != null && router != null && server != null)
            {
                workstation.Connect(router);
                router.Connect(server);
                workstation.SendData(server, "Запит на отримання файлу");
                server.ReceiveData("Запит на отримання файлу", workstation);
                server.SendData(workstation, "Файл передано");
                workstation.ReceiveData("Файл передано", server);
                workstation.Disconnect(router);
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Network myNet = new Network();

            myNet.AddDevice(new Server("192.168.1.1", 5000, "Windows Server", 100));
            myNet.AddDevice(new Workstation("192.168.1.10", 1500, "Windows 11", "Адмін"));
            myNet.AddDevice(new Router("192.168.1.254", 800, "Cisco IOS", 1000));

            myNet.SimulateAction();

            Console.ReadKey();
        }
    }
}