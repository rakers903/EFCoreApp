using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Settings
{
    public record class DatabaseSettings
    {
        public string ConnectionString { get; init; }
    }
}
