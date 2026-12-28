using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

namespace SignioWS
{
    static class Program
    {
        /// <summary>
        /// Punto de entrada principal para la aplicación.
        /// </summary>
        static void Main()
        {
//#if DEBUG
//            WindowsAPISignio service = new WindowsAPISignio();
//            service.onDebug();
//#else
            ServiceBase[] ServicesToRun;
            ServicesToRun = new ServiceBase[]
            {
                new WindowsAPISignio()
            };
            ServiceBase.Run(ServicesToRun);
//#endif
        }
    }
}
