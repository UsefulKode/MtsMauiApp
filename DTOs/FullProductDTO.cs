using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MtsMauiApp.DTOs
{
    internal class FullProductDTO
    {
        public string Description { get; set; }
        // Словарь, куда мы запишем все уникальные поля (процессор, экран и т.д.)
        public Dictionary<string, string> Specs { get; set; } = new();
    }
}
