using RedBibliotecasCirculacion_VRV.Dominio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedBibliotecasCirculacion_VRV.Repositorio
{
    public class RepositorioMateriales
    {
        private readonly List<MaterialBibliografico> _materiales = new List<MaterialBibliografico>();

        public IReadOnlyList<MaterialBibliografico> Materiales => _materiales;

        public void Agregar(MaterialBibliografico material)
        {
            if (material == null)
                throw new ArgumentNullException(nameof(material));

            _materiales.Add(material);
        }

        public MaterialBibliografico BuscarPorCodigo(string codigo)
        {
            if (string.IsNullOrWhiteSpace(codigo))
                return null;

            string buscado = codigo.Trim();
            for (int i = 0; i < _materiales.Count; i++)
            {
                if (string.Equals(_materiales[i].Codigo, buscado, StringComparison.OrdinalIgnoreCase))
                    return _materiales[i];
            }

            return null;
        }
    }
}