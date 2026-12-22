using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedBibliotecasCirculacion_VRV.Dominio
{
    public class RevistaCientifica : MaterialBibliografico
    {
        public override TipoMaterial Tipo => TipoMaterial.RevistaCientifica;
        public int NumeroEdicion { get; }

        public RevistaCientifica(string codigo, string titulo, int numeroEdicion)
            : base(codigo, titulo)
        {
            if (numeroEdicion <= 0)
                throw new ArgumentOutOfRangeException(nameof(numeroEdicion), "La edición debe ser mayor que cero.");

            NumeroEdicion = numeroEdicion;
        }
    }
}
