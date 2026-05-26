using SistemaNomina;

namespace NominaEmpleados 
{
    // Empleado que gana salario fijo semanal y hereda de Empleado
    public class EmpleadoAsalariado : Empleado
    {
        public decimal SalarioSemanal { get; set; }

        //constructor que recibe los datos básicos del empleado y su salario semanal
        public EmpleadoAsalariado(string primerNombre, string apellidoPaterno,
            string numeroSeguroSocial, decimal salarioSemanal)
            : base(primerNombre, apellidoPaterno, numeroSeguroSocial)
        {
            SalarioSemanal = salarioSemanal;
        }

        // Para empleados asalariados, el pago es simplemente su salario semanal

        public override decimal CalcularPago()
        {
            return SalarioSemanal;
        }

        // Este metodo muestra la información del empleado, incluyendo su tipo y salario semanal
        public override string ObtenerInformacion()
        {
            return base.ObtenerInformacion() +
                   $"\nTipo: Asalariado" +
                   $"\nSalario Semanal: ${SalarioSemanal:N2}";
        }
    }
}