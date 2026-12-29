using RedBibliotecasCirculacion_VRV.Dominio;
using RedBibliotecasCirculacion_VRV.Estructuras;
using RedBibliotecasCirculacion_VRV.Repositorio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedBibliotecasCirculacion_VRV.Servicios
{
    public class ServicioCirculacion
    {
        private readonly RepositorioMateriales _repoMateriales;
        private readonly RepositorioSedes _repoSedes;
        private MatrizCirculacion _matriz;

        public IReadOnlyList<MaterialBibliografico> Materiales => _repoMateriales.Materiales;
        public IReadOnlyList<string> Sedes => _repoSedes.Sedes;

        public ServicioCirculacion(RepositorioMateriales repoMateriales, RepositorioSedes repoSedes)
        {
            _repoMateriales = repoMateriales ?? throw new ArgumentNullException(nameof(repoMateriales));
            _repoSedes = repoSedes ?? throw new ArgumentNullException(nameof(repoSedes));
            PrepararMatriz();
        }

        public void RegistrarMaterial(MaterialBibliografico material)
        {
            _repoMateriales.Agregar(material);
            PrepararMatriz();
        }

        public void RegistrarSede(string sede)
        {
            _repoSedes.Agregar(sede);
            PrepararMatriz();
        }

        public void RegistrarPrestamo(string codigo, string sede, int cantidad = 1)
        {
            int m = IndiceMaterial(codigo);
            int s = IndiceSede(sede);
            if (m < 0 || s < 0)
                throw new InvalidOperationException("Material o sede no encontrados.");

            _matriz?.RegistrarPrestamo(m, s, cantidad);
        }

        public int ObtenerPrestamos(string codigo, string sede)
        {
            int m = IndiceMaterial(codigo);
            int s = IndiceSede(sede);
            return (m < 0 || s < 0 || _matriz == null) ? 0 : _matriz.Obtener(m, s);
        }

        public int TotalPrestamosMaterial(string codigo)
        {
            int m = IndiceMaterial(codigo);
            if (m < 0 || _matriz == null) return 0;

            return Enumerable.Range(0, _matriz.CantidadSedes)
                             .Sum(s => _matriz.Obtener(m, s));
        }

        private void PrepararMatriz()
        {
            int m = _repoMateriales.Materiales.Count;
            int s = _repoSedes.Sedes.Count;
            _matriz = (m > 0 && s > 0) ? new MatrizCirculacion(m, s) : null;
        }

        private int IndiceMaterial(string codigo) =>
            Materiales.ToList().FindIndex(x => string.Equals(x.Codigo, codigo?.Trim(), StringComparison.OrdinalIgnoreCase));

        private int IndiceSede(string sede) =>
            Sedes.ToList().FindIndex(x => string.Equals(x, sede?.Trim(), StringComparison.OrdinalIgnoreCase));
    }
}
