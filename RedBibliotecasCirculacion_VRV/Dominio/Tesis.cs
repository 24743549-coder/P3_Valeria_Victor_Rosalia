using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedBibliotecasCirculacion_VRV.Dominio
{
    public class Tesis : MaterialBibliografico
    {
        public override TipoMaterial Tipo => TipoMaterial.Tesis;
        public string Autor { get; }

        public Tesis(string codigo, string titulo, string autor)
            : base(codigo, titulo)
        {
            if (string.IsNullOrWhiteSpace(autor))
                throw new ArgumentException("El autor es obligatorio.", nameof(autor));

            Autor = autor.Trim();
        }
    }
}