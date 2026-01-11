using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oopsexample_calculation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            calculations obj = new calculations();
            int res1 = obj.Addition(10, 5);
            Console.WriteLine("Addition result is:" + res1);
            res1 = obj.subtarction(10, 5);
            Console.WriteLine("subraction result is:" + res1);
            res1 = obj.multiplication(10, 5);
            Console.WriteLine("mul result is:" + res1);
            double res2 = obj.divison(10, 5);
            Console.WriteLine("division result is:" + res2);
            Console.ReadLine();
        }
    }
}
/*output:
Addition result is:15
subraction result is:5
mul result is:50
division result is:2
*/