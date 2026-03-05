using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DI = DependencyInjection;

namespace Model
{
    [DI.Ignore(true)]
    public static class DependencyInjection
    {
        public static void Injection(IServiceCollection services)
        {
            DI.DependencyInjection.Inject(services, System.Reflection.Assembly.GetExecutingAssembly());
        }
    }
}
