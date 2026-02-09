using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Yedidim_2BL
{
    public class GeocodingService
    {
        public async Task<(bool IsValid, double lat, double lon)> GetCoordinatesAsync(string address)
        {
            return (true, 32.0853, 34.7818);
        }
    }
}
