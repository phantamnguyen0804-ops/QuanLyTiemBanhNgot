using DTO_QuanLyTiemBanhNgot;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GUI_QuanLyTiemBanhNgot
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;
            TiemBanhNgotGUI qltbn = new TiemBanhNgotGUI();
            qltbn.Menu();
        }
    }
}
