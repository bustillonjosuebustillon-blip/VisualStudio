using System;

namespace EjercicioInterfaces
{
    public interface IDispositivoElectronico
    {
        void Encender();

        void Apagar();

        void MostrarEstado();
    }
}