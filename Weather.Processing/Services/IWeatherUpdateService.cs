using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Weather.Processing.Services
{
    public interface IWeatherUpdateService
    {
        Task UpdateAllCities(CancellationToken token);
    }
}
