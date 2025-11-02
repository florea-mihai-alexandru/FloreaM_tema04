using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tema4
{

    class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            using(Window3d window = new Window3d())
            {
                window.Run(30.0, 0.0);
            }
        }
    }
}
