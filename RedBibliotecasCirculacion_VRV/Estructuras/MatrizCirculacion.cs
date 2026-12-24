using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RedBibliotecasCirculacion_VRV.Estructuras
{
    public class MatrizCirculacion
    {
        private readonly int[,] _conteos;

        public int CantidadMateriales => _conteos.GetLength(0);
        public int CantidadSedes => _conteos.GetLength(1);

        public MatrizCirculacion(int cantidadMateriales, int cantidadSedes)
        {
            if (cantidadMateriales <= 0)
                throw new ArgumentOutOfRangeException(nameof(cantidadMateriales));

            if (cantidadSedes <= 0)
                throw new ArgumentOutOfRangeException(nameof(cantidadSedes));

            _conteos = new int[cantidadMateriales, cantidadSedes];
        }

        public int Obtener(int indiceMaterial, int indiceSede)
        {
            ValidarIndices(indiceMaterial, indiceSede);
            return _conteos[indiceMaterial, indiceSede];
        }

        public void RegistrarPrestamo(int indiceMaterial, int indiceSede, int cantidad = 1)
        {
            ValidarIndices(indiceMaterial, indiceSede);

            if (cantidad <= 0)
                throw new ArgumentOutOfRangeException(nameof(cantidad));

            _conteos[indiceMaterial, indiceSede] += cantidad;
        }

        private void ValidarIndices(int indiceMaterial, int indiceSede)
        {
            if (indiceMaterial < 0 || indiceMaterial >= CantidadMateriales)
                throw new ArgumentOutOfRangeException(nameof(indiceMaterial));

            if (indiceSede < 0 || indiceSede >= CantidadSedes)
                throw new ArgumentOutOfRangeException(nameof(indiceSede));
        }
    }
}
