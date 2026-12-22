using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedBibliotecasCirculacion_VRV.Dominio
{
    public abstract class MaterialBibliografico
    {
        public string Codigo { get; }
        public string Titulo { get; }
        public abstract TipoMaterial Tipo { get; }

        protected MaterialBibliografico(string codigo, string titulo)
        {
            if (string.IsNullOrWhiteSpace(codigo))
                throw new ArgumentException("El código es obligatorio.", nameof(codigo));

            if (string.IsNullOrWhiteSpace(titulo))
                throw new ArgumentException("El título es obligatorio.", nameof(titulo));

            Codigo = codigo.Trim();
            Titulo = titulo.Trim();
        }
    }
}