namespace NominaEmpleados;

// Clase base para todos los empleados

public abstract class Empleado
{
    public string PrimerNombre { get; set; }
    public string ApellidoPaterno { get; set; }
    public string NumeroSeguroSocial { get; set; }

    // Constructor básico
    public Empleado(string primerNombre, string apellidoPaterno, string numeroSeguroSocial)
    {
        PrimerNombre = primerNombre;
        ApellidoPaterno = apellidoPaterno;
        NumeroSeguroSocial = numeroSeguroSocial;
    }

    // Esto permite que cada empleado calcule su pago de manera diferente

    public abstract decimal CalcularPago();

    // Método para obtener el nombre completo

    public string NombreCompleto()
    {
        return $"{PrimerNombre} {ApellidoPaterno}";
    }

    // Muestra los datos básicos del empleado

    public virtual string ObtenerInformacion()
    {
        return $"Nombre: {NombreCompleto()}\nNumero Seguro Social: {NumeroSeguroSocial}";
    }
}