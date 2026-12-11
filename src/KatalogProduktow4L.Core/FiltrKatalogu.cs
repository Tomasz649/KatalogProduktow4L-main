using System;
using System.Collections.Generic;
using System.Linq;

namespace KatalogProduktow4L.Core
{
    public static class FiltrKatalogu
    {
        public static List<Produkt> PoKategorii(IEnumerable<Produkt> produkty, string? kategoria)
        {
            if (string.IsNullOrWhiteSpace(kategoria) ||
                string.Equals(kategoria, "Wszystkie", StringComparison.OrdinalIgnoreCase))
            {
                return produkty.ToList();
            }

            return produkty
                .Where(p => string.Equals(p.Kategoria, kategoria, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
    }
}
