using System;
using NominaEmpleados;

namespace SistemaNomina
{
    // Empleado que cobra por hora trabajada
    // Si trabaja más de 40 horas, las extras se pagan a tiempo y medio
    public class EmpleadoPorHoras : Empleado
    {
        public decimal SueldoPorHora { get; set; }
        public decimal HorasTrabajadas { get; set; }

        public EmpleadoPorHoras(string primerNombre, string apellidoPaterno,
            string numeroSeguroSocial, decimal sueldoPorHora, decimal horasTrabajadas)
            : base(primerNombre, apellidoPaterno, numeroSeguroSocial)
        {
            SueldoPorHora = sueldoPorHora;
            HorasTrabajadas = horasTrabajadas;
        }

        // Calcula el pago considerando horas extras
        public override decimal CalcularPago()
        {
            decimal pago;

            // Si trabajó 40 horas o menos
            if (HorasTrabajadas <= 40)
            {
                pago = SueldoPorHora * HorasTrabajadas;
            }
            else
            {
                // Las primeras 40 horas normales
                decimal pagoNormal = SueldoPorHora * 40;

                // Las horas extras se pagan al 150% (tiempo y medio)
                decimal horasExtras = HorasTrabajadas - 40;
                decimal pagoExtras = SueldoPorHora * 1.5m * horasExtras;

                pago = pagoNormal + pagoExtras;
            }

            return pago;
        }

        public override string ObtenerInformacion()
        {
            return base.ObtenerInformacion() +
                   $"\nTipo: Por Horas" +
                   $"\nSueldo por Hora: ${SueldoPorHora:N2}" +
                   $"\nHoras Trabajadas: {HorasTrabajadas}";
        }
    }
}