using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EditorDesk.Application.Utils
{
    public static class TextHelper
    {
        public static string NormalizeNewLines(string? input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return string.Empty;

            // Tüm varyasyonları tek tipe indir: \n
            var t = input.Replace("\r\n", "\n").Replace("\r", "\n");

            // İstersen gereksiz fazla boş satırları da sadeleştir:
            while (t.Contains("\n\n\n"))
                t = t.Replace("\n\n\n", "\n\n");

            // Son olarak Windows formatına çevir
            return t.Replace("\n", "\r\n");
        }
    }
}
