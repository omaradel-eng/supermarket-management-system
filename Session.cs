using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp11
{
    public static class Session
    {
        public static int UserId { get; set; }
        public static string UserName { get; set; } = "";
        public static bool IsAdmin { get; set; }
    }
}
