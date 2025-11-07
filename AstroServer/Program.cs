using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.ServiceModel;

class Program
{
    static void Main()
    {
        var baseAddress = new Uri("net.pipe://localhost/AstroService");

        using (var host = new ServiceHost(typeof(AstroService), baseAddress))
        {
            host.AddServiceEndpoint(typeof(IAstroContract),
                new NetNamedPipeBinding(), "PipeAstro");

            host.Open();
            Console.WriteLine(" AstroServer is running...");
            Console.WriteLine("Press <Enter> to stop the service.");
            Console.ReadLine();
        }
    }
}