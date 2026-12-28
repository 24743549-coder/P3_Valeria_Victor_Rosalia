using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedBibliotecasCirculacion_VRV.Repositorio
{
    public class RepositorioSedes
    {
        private readonly List<string> _sedes = new List<string>();

        public IReadOnlyList<string> Sedes => _sedes;

        public void Agregar(string nombreSede)
        {
            if (string.IsNullOrWhiteSpace(nombreSede))
                throw new ArgumentException("El nombre de la sede es obligatorio.", nameof(nombreSede));

            string limpia = nombreSede.Trim();
            for (int i = 0; i < _sedes.Count; i++)
            {
                if (string.Equals(_sedes[i], limpia, StringComparison.OrdinalIgnoreCase))
                    return;
            }

            _sedes.Add(limpia);
        }
    }
}
