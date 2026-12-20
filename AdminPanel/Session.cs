using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VehicleServiceCenter
{
    public static class Session
    {
        public static string UserId;
        public static string Username;
        public static string Role;
        public static void Clear() { UserId = null; Username = null; Role = null; }
    }
}
