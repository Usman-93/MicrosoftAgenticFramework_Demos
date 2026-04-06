using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Samples.Section00_Common
{
    internal class CrendentialManager
    {
        internal string ApiKey { get; private set; }
        internal CrendentialManager()
        {
            IConfigurationRoot config = new ConfigurationBuilder().AddUserSecrets<CrendentialManager>().Build();

            ApiKey = config["apiKey"];
        }

    }
}
