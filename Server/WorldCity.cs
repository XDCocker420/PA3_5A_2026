using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Server
{
    internal class WorldCity
    {
        public int Ogc_Fid { get; set; }
        public string? Geometry { get; set; }
        public string? City { get; set; }
        //public string? CityAscii { get; set; }
        public float? Lat { get; set; }
        public float? Lng { get; set; }
        public string? Country { get; set; }
        public string? Iso2 { get; set; }
        public string? Iso3 { get; set; }
        //public string? AdminName { get; set; }
        public string? Capital { get; set; }
        public string? Population { get; set; }
        public string? Id { get; set; }
    }
}
