namespace SistemaEmpleados;

class Program
{
    static void Main(string[] args)
    {
        // Lista de empleados (polimorfismo: todos son Empleado)
        List<Empleado> empleados = new List<Empleado>
        {
            new EmpleadoFijo("Ana García",        "EMP-001", 1500),
            new EmpleadoPorHoras("Luis Pérez",    "EMP-002", 120, 8.5m),
            new EmpleadoConComision("María López", "EMP-003", 800, 5000, 10),
        };

        Console.WriteLine("=== Sistema de Empleados ===\n");

        // El mismo método MostrarInfo() funciona para cualquier tipo de empleado
        foreach (Empleado emp in empleados)
        {
            emp.MostrarInfo();
        }

        // Calculamos el total de salarios con LINQ
        decimal totalNomina = empleados.Sum(e => e.CalcularSalario());
        Console.WriteLine($"\nTotal nómina del mes: ${totalNomina:N2}");
    }
}
