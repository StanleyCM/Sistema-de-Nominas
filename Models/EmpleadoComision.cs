using System;
using NominaEmpleados;

namespace SistemaNomina
{
    // Empleado que gana basado en sus ventas
    // Cobra un porcentaje de las ventas brutas
    public class EmpleadoPorComision : Empleado
    {
        public decimal VentasBrutas { get; set; }
        public decimal TarifaComision { get; set; }

        public EmpleadoPorComision(string primerNombre, string apellidoPaterno,
            string numeroSeguroSocial, decimal ventasBrutas, decimal tarifaComision)
            : base(primerNombre, apellidoPaterno, numeroSeguroSocial)
        {
            VentasBrutas = ventasBrutas;
            TarifaComision = tarifaComision;
        }

        // El pago es de las ventas multiplicadas por la comisión
        public override decimal CalcularPago()
        {
            return VentasBrutas * TarifaComision;
        }

        public override string ObtenerInformacion()
        {
            return base.ObtenerInformacion() +
                   $"\nTipo: Por Comisión" +
                   $"\nVentas Brutas: ${VentasBrutas:N2}" +
                   $"\nTarifa Comisión: {TarifaComision * 100}%";
        }
    }
}