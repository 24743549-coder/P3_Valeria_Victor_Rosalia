using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedBibliotecasCirculacion_VRV.Dominio
{
    public class LibroImpreso : MaterialBibliografico
    {
        public override TipoMaterial Tipo => TipoMaterial.LibroImpreso;
        public string Isbn { get; }

        public LibroImpreso(string codigo, string titulo, string isbn)
            : base(codigo, titulo)
        {
            if (string.IsNullOrWhiteSpace(isbn))
                throw new ArgumentException("El ISBN es obligatorio.", nameof(isbn));

            Isbn = isbn.Trim();
        }
    }
}