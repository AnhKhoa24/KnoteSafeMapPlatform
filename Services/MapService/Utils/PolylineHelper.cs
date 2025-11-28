using MapService.Models;

namespace MapService.Utils
{
    public static class PolylineHelper
    {
        public static List<RoutePoint> Decode(string polyline)
        {
            var chars = polyline.ToCharArray();
            int index = 0;
            int curLat = 0, curLng = 0;

            var list = new List<RoutePoint>();

            while (index < chars.Length)
            {
                int sum = 0, shifter = 0, value;

                // LAT
                do
                {
                    value = chars[index++] - 63;
                    sum |= (value & 31) << shifter;
                    shifter += 5;
                }
                while (value >= 32);

                curLat += ((sum & 1) != 0 ? ~(sum >> 1) : (sum >> 1));

                // LNG
                sum = 0;
                shifter = 0;

                do
                {
                    value = chars[index++] - 63;
                    sum |= (value & 31) << shifter;
                    shifter += 5;
                }
                while (value >= 32);

                curLng += ((sum & 1) != 0 ? ~(sum >> 1) : (sum >> 1));

                list.Add(new RoutePoint
                {
                    lat = curLat / 100000.0,
                    lng = curLng / 100000.0
                });
            }

            return list;
        }
    }
}
