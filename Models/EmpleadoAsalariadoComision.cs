namespace SistemaNomina
{
    // Empleado que tiene salario base + comisión por ventas
    // Además recibe un bono del 10% sobre el salario base
    public class EmpleadoAsalariadoPorComision : EmpleadoPorComision
    {
        public decimal SalarioBase { get; set; }

        public EmpleadoAsalariadoPorComision(string primerNombre, string apellidoPaterno,
            string numeroSeguroSocial, decimal ventasBrutas, decimal tarifaComision,
            decimal salarioBase)
            : base(primerNombre, apellidoPaterno, numeroSeguroSocial, ventasBrutas, tarifaComision)
        {
            SalarioBase = salarioBase;
        }

        // Calcula: comisión + salario base + 10% de bono
        public override decimal CalcularPago()
        {
            // Primero obtiene la comisión de la clase padre
            decimal comision = base.CalcularPago();

            // Calcula el bono del 10% sobre el salario base
            decimal bono = SalarioBase * 0.10m;

            // Suma todo: comisión + salario base + bono
            return comision + SalarioBase + bono;
        }

        public override string ObtenerInformacion()
        {
            return base.ObtenerInformacion() +
                   $"\nSalario Base: ${SalarioBase:N2}" +
                   $"\nBono (10%): ${SalarioBase * 0.10m:N2}";
        }
    }
}