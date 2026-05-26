using NominaEmpleados;
using System;

namespace SistemaNomina.Services
{
    public class Consola
    {
        static GestorNomina gestor = new GestorNomina();

        public void Ejecutar()
        {
            Console.Title = "Sistema de Gestión de Nómina";

            bool continuar = true;

            while (continuar)
            {
                MostrarMenu();
                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        RegistrarEmpleado();
                        break;
                    case "2":
                        ActualizarEmpleado();
                        break;
                    case "3":
                        gestor.MostrarTodosLosEmpleados();
                        break;
                    case "4":
                        gestor.GenerarReporteSemanal();
                        break;
                    case "5":
                        CargarDatosDePrueba();
                        break;
                    case "6":
                        continuar = false;
                        Console.WriteLine("\nGracias por usar el sistema!");
                        break;
                    default:
                        Console.WriteLine("\nOpcion no valida. Intente nuevamente.");
                        break;
                }

                if (continuar)
                {
                    Console.WriteLine("\nPresione cualquier tecla para continuar..");
                    Console.ReadKey();
                }
            }
        }

        static void MostrarMenu()
        {
            Console.Clear();
            Console.WriteLine("----------------------------------------------------------");
            Console.WriteLine("         SISTEMA DE GESTIÓN DE NÓMINA DE EMPLEADOS        ");
            Console.WriteLine("----------------------------------------------------------");
            Console.WriteLine();
            Console.WriteLine("  1. Añadir nuevo empleado");
            Console.WriteLine("  2. Actualizar información de empleado");
            Console.WriteLine("  3. Ver todos los empleados");
            Console.WriteLine("  4. Generar reporte semanal");
            Console.WriteLine("  5. Cargar datos de prueba");
            Console.WriteLine("  6. Salir");
            Console.WriteLine();
            Console.Write("Seleccione una opción: ");
        }

        static void RegistrarEmpleado()
        {
            Console.Clear();
            Console.WriteLine("--- REGISTRO DE NUEVO EMPLEADO ---\n");
            Console.WriteLine("Tipos de empleado:");
            Console.WriteLine("1. Asalariado");
            Console.WriteLine("2. Por Horas");
            Console.WriteLine("3. Por Comisión");
            Console.WriteLine("4. Asalariado por Comisión");
            Console.Write("\nSeleccione el tipo: ");

            string tipo = Console.ReadLine();

            try
            {
                switch (tipo)
                {
                    case "1":
                        RegistrarAsalariado();
                        break;
                    case "2":
                        RegistrarPorHoras();
                        break;
                    case "3":
                        RegistrarPorComision();
                        break;
                    case "4":
                        RegistrarAsalariadoPorComision();
                        break;
                    default:
                        Console.WriteLine("\nTipo no válido.");
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\nError al registrar empleado: {ex.Message}");
            }
        }

        static void RegistrarAsalariado()
        {
            Console.WriteLine("\n--- Empleado Asalariado ---");

            Console.Write("Primer nombre: ");
            string nombre = Console.ReadLine();

            Console.Write("Apellido paterno: ");
            string apellido = Console.ReadLine();

            Console.Write("Número de seguro social: ");
            string nss = Console.ReadLine();

            Console.Write("Salario semanal: $");
            decimal salario = decimal.Parse(Console.ReadLine());

            var empleado = new EmpleadoAsalariado(nombre, apellido, nss, salario);
            gestor.AgregarEmpleado(empleado);
        }

        static void RegistrarPorHoras()
        {
            Console.WriteLine("\n--- Empleado Por Horas ---");

            Console.Write("Primer nombre: ");
            string nombre = Console.ReadLine();

            Console.Write("Apellido paterno: ");
            string apellido = Console.ReadLine();

            Console.Write("Número de seguro social: ");
            string nss = Console.ReadLine();

            Console.Write("Sueldo por hora: $");
            decimal sueldoHora = decimal.Parse(Console.ReadLine());

            Console.Write("Horas trabajadas esta semana: ");
            decimal horas = decimal.Parse(Console.ReadLine());

            var empleado = new EmpleadoPorHoras(nombre, apellido, nss, sueldoHora, horas);
            gestor.AgregarEmpleado(empleado);
        }

        static void RegistrarPorComision()
        {
            Console.WriteLine("\n--- Empleado Por Comisión ---");

            Console.Write("Primer nombre: ");
            string nombre = Console.ReadLine();

            Console.Write("Apellido paterno: ");
            string apellido = Console.ReadLine();

            Console.Write("Número de seguro social: ");
            string nss = Console.ReadLine();

            Console.Write("Ventas brutas: $");
            decimal ventas = decimal.Parse(Console.ReadLine());

            Console.Write("Tarifa de comisión (ejemplo: 0.10 para 10%): ");
            decimal tarifa = decimal.Parse(Console.ReadLine());

            var empleado = new EmpleadoPorComision(nombre, apellido, nss, ventas, tarifa);
            gestor.AgregarEmpleado(empleado);
        }

        static void RegistrarAsalariadoPorComision()
        {
            Console.WriteLine("\n--- Empleado Asalariado por Comisión ---");

            Console.Write("Primer nombre: ");
            string nombre = Console.ReadLine();

            Console.Write("Apellido paterno: ");
            string apellido = Console.ReadLine();

            Console.Write("Número de seguro social: ");
            string nss = Console.ReadLine();

            Console.Write("Ventas brutas: $");
            decimal ventas = decimal.Parse(Console.ReadLine());

            Console.Write("Tarifa de comisión (ejemplo: 0.06 para 6%): ");
            decimal tarifa = decimal.Parse(Console.ReadLine());

            Console.Write("Salario base: $");
            decimal salarioBase = decimal.Parse(Console.ReadLine());

            var empleado = new EmpleadoAsalariadoPorComision(nombre, apellido, nss,
                ventas, tarifa, salarioBase);
            gestor.AgregarEmpleado(empleado);
        }

        static void ActualizarEmpleado()
        {
            Console.Clear();
            Console.WriteLine("=== ACTUALIZAR EMPLEADO ===\n");

            Console.Write("Ingrese el número de seguro social del empleado: ");
            string nss = Console.ReadLine();

            var empleadoExistente = gestor.BuscarEmpleado(nss);

            if (empleadoExistente == null)
            {
                Console.WriteLine("\nEmpleado no encontrado.");
                return;
            }

            Console.WriteLine("\nEmpleado encontrado:");
            Console.WriteLine(empleadoExistente.ObtenerInformacion());
            Console.WriteLine("\nIngrese los nuevos datos:");

            // Determinamos el tipo y pedimos los datos correspondientes
            if (empleadoExistente is EmpleadoAsalariadoPorComision)
            {
                RegistrarAsalariadoPorComision();
            }
            else if (empleadoExistente is EmpleadoPorComision)
            {
                RegistrarPorComision();
            }
            else if (empleadoExistente is EmpleadoPorHoras)
            {
                RegistrarPorHoras();
            }
            else if (empleadoExistente is EmpleadoAsalariado)
            {
                RegistrarAsalariado();
            }
        }

        // Esta función agrega algunos empleados de ejemplo para probar el sistema
        static void CargarDatosDePrueba()
        {
            Console.Clear();
            Console.WriteLine("Cargando datos de prueba...\n");

            // Empleado asalariado
            var emp1 = new EmpleadoAsalariado("Ilia", "Ortega", "123", 900m);
            gestor.AgregarEmpleado(emp1);

            // Empleado por horas (sin horas extras)
            var emp2 = new EmpleadoPorHoras("Francis", "Ramirez", "456", 15m, 35m);
            gestor.AgregarEmpleado(emp2);

            // Empleado por horas (con horas extras)
            var emp3 = new EmpleadoPorHoras("Carlos", "Gomez", "789", 30m, 45m);
            gestor.AgregarEmpleado(emp3);

            // Empleado por comisión
            var emp4 = new EmpleadoPorComision("Michael", "Robles", "012", 500m, 0.08m);
            gestor.AgregarEmpleado(emp4);

            // Empleado asalariado por comisión
            var emp5 = new EmpleadoAsalariadoPorComision("Fred", "Castillo", "345",
                7000m, 0.06m, 500m);
            gestor.AgregarEmpleado(emp5);

            Console.WriteLine("\n¡Datos de prueba cargados exitosamente!");
            Console.WriteLine($"Total de empleados: {gestor.ContarEmpleados()}");
        }
    }
}
