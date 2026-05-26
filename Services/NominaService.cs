using System;
using System.Collections.Generic;
using System.Linq;
using NominaEmpleados;

namespace SistemaNomina
{
    // Esta clase se encarga de administrar todos los empleados
    public class GestorNomina
    {
        // Lista en memoria para almacenar todos los empleados
        private List<Empleado> empleados;

        public GestorNomina()
        {
            empleados = new List<Empleado>();
        }

        // Agrega un nuevo empleado a la lista
        public void AgregarEmpleado(Empleado empleado)
        {
            empleados.Add(empleado);
            Console.WriteLine($"\nEmpleado {empleado.NombreCompleto()} agregado exitosamente.");
        }

        // Busca un empleado por su número de seguro social
        public Empleado BuscarEmpleado(string nss)
        {
            return empleados.FirstOrDefault(e => e.NumeroSeguroSocial == nss);
        }

        // Actualiza la información de un empleado existente
        public bool ActualizarEmpleado(string nss, Empleado empleadoActualizado)
        {
            var empleado = BuscarEmpleado(nss);
            if (empleado != null)
            {
                // Buscamos el índice del empleado en la lista
                int indice = empleados.IndexOf(empleado);

                // Lo reemplazamos con la información actualizada
                empleados[indice] = empleadoActualizado;

                Console.WriteLine($"\nEmpleado {empleadoActualizado.NombreCompleto()} actualizado correctamente.");
                return true;
            }

            Console.WriteLine("\nEmpleado no encontrado.");
            return false;
        }

        // Genera un reporte completo de todos los empleados y sus pagos
        public void GenerarReporteSemanal()
        {
            Console.WriteLine("\n" + new string('-', 65));
            Console.WriteLine("REPORTE SEMANAL DE NÓMINA");
            Console.WriteLine(new string('-', 65));
            Console.WriteLine($"Fecha: {DateTime.Now:dd/MM/yyyy}");
            Console.WriteLine($"Total de Empleados: {empleados.Count}");
            Console.WriteLine(new string('-', 65));

            decimal totalNomina = 0;

            foreach (var empleado in empleados)
            {
                decimal pago = empleado.CalcularPago();
                totalNomina += pago;

                Console.WriteLine($"\n{empleado.ObtenerInformacion()}");
                Console.WriteLine($"Pago Semanal: ${pago:N2}");
                Console.WriteLine(new string('-', 70));
            }

            Console.WriteLine($"\nTOTAL NÓMINA SEMANAL: ${totalNomina:N2}");
            Console.WriteLine(new string('=', 70));
        }

        // Muestra todos los empleados registrados
        public void MostrarTodosLosEmpleados()
        {
            if (empleados.Count == 0)
            {
                Console.WriteLine("\nNo hay empleados registrados.");
                return;
            }

            Console.WriteLine("\n" + new string('-', 70));
            Console.WriteLine("LISTA DE EMPLEADOS");
            Console.WriteLine(new string('-', 70));

            for (int i = 0; i < empleados.Count; i++)
            {
                Console.WriteLine($"\nEmpleado #{i + 1}:");
                Console.WriteLine(empleados[i].ObtenerInformacion());
                Console.WriteLine(new string('-', 70));
            }
        }

        // Devuelve la cantidad de empleados registrados
        public int ContarEmpleados()
        {
            return empleados.Count;
        }
    }
}