using System.Security.Cryptography.X509Certificates;

namespace SSNB4_HairSalonAppointmentConsoleApp
{
    internal class Program
    {
        static List<Service> Services= new List<Service>();
        static void Main(string[] args)
        {
            
        Start:
            Console.WriteLine("-----Hair Salon Appointment (Add Service Catalog)-----");
            Console.WriteLine("1. Add Service");
            Console.WriteLine("2. Service Catalog");
            Console.WriteLine("3. Edit Service");
            Console.WriteLine("4. Delete Service");
            Console.WriteLine("5. Exit");

            Console.WriteLine("Please choose an option:");

            int option= Convert.ToInt32(Console.ReadLine());
            switch (option)
            {
                case 1: AddService(); goto Start;
                case 2: GetService(); goto Start;
                case 3: EditService(); goto Start;
                case 4: DeleteService(); goto Start;
                case 5: default:  goto Start;

            }
        }

        private static void DeleteService()
        {
            Console.WriteLine("Please enter Service Id: ");
            var id = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Are you sure to delete this item? Choose (Y/N)");
            string confirm = Console.ReadLine();

            if(confirm.ToUpper() != "Y" )
            {
                return;
            }

            var service = Services.Where(x=>x.Id==id).FirstOrDefault();
            if(service is null)
            {
                Console.WriteLine("No data found!");
                    return;
            }

            Services.Remove(service);
            Console.WriteLine("Product deleted.");

        }

        private static void EditService()
        {
            Console.WriteLine("Please enter Service Id: ");
            var id = Convert.ToInt32(Console.ReadLine());

            var service = Services.Where(x=>x.Id==id).FirstOrDefault();
            if(service is null)
            {
                Console.WriteLine("No data found");
                return;
            }

            Console.WriteLine($"Service Id - {service.Id} / Name - {service.Name} / Category - {service.Category} / Price - {service.Price} / Description - {service.Description} / DurationMinutes - {service.DurationMinutes}");
            Console.WriteLine("______________________________________________________________________________");

            Console.WriteLine("Please enter service name: ");
            string name= Console.ReadLine();
            if(string.IsNullOrEmpty(name))
            {
                name = service.Name;
            }

            Console.WriteLine("Please enter category of service: ");
            string category = Console.ReadLine();
            if (string.IsNullOrEmpty(category))
            {
                category = service.Category;
            }

            Console.WriteLine("Please enter price: ");
            string strP = Console.ReadLine();
            decimal price = 0;
            if (string.IsNullOrEmpty(strP))
            { 
                price = service.Price;
            }
            else
            {
                price=Convert.ToDecimal(strP);
            }

            Console.WriteLine("Please enter description: ");
            string description = Console.ReadLine();
            if (string.IsNullOrEmpty(description))
            {
                description = service.Description;
            }

            Console.WriteLine("Please enter applicable service duration in minutes: ");
            string strd = Console.ReadLine();
            int duraionMinutes = 0;
            if (string.IsNullOrEmpty(strd))
            {
                duraionMinutes = service.DurationMinutes;
            }
            else
            {
                duraionMinutes = Convert.ToInt32(strd);
            }

            int Index = Services.FindIndex(x => x.Id == id);
            Services[Index].Name = name;
            Services[Index].Category = category;
            Services[Index].Price=price;
            Services[Index].Description=description;
            Services[Index].DurationMinutes = duraionMinutes;

            Console.WriteLine("Service updated!");

        }

        private static void GetService()
        {
            Console.WriteLine("Service Catalog");
            foreach (Service service in Services)
            {
                Console.WriteLine($"Service Id - {service.Id} / Name - {service.Name} / Category - {service.Category} / Price - {service.Price} / Description - {service.Description} / DurationMinutes - {service.DurationMinutes}");
                Console.WriteLine("______________________________________________________________________________");
            }
        }

        private static void AddService()
        {
            Console.WriteLine("Please enter service name: ");
            string name= Console.ReadLine();

            Console.WriteLine("Please enter category of service: ");
            string category= Console.ReadLine();

            
            Console.WriteLine("Please enter price: ");
            decimal price= Convert.ToDecimal(Console.ReadLine());

            Console.WriteLine("Please enter description: ");
            string description = Console.ReadLine();


            Console.WriteLine("Please enter applicable service duration in minutes: ");
            int duraionMinutes= Convert.ToInt32(Console.ReadLine());

            int no = Services.Count == 0 ? 1: Services.Max(x => x.Id) + 1;
            Service service = new Service(no, name,category, description, price, duraionMinutes);
            Services.Add(service);
            Console.WriteLine("New service is saved to service catalog!");
        }

        public class Service
        {
            public Service(int id,string name, string category, string description, decimal price, int durationMinutes)
            {
                Id = id;
                Name = name;
                Category = category;
                Description = description;
                Price = price;
                DurationMinutes = durationMinutes;
            }

            public int Id { get; set; }
            public string Name { get; set; }
            public string Category { get; set; }
            public string Description { get; set; }
            public decimal Price { get; set; }
            public int DurationMinutes { get; set; }
        }
    }
}
