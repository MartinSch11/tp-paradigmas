namespace SistemaEmpleados;

public abstract class Empleado
{
    public string Nombre { get; private set; }
    public string Legajo  { get; private set; }

    public Empleado(string nombre, string legajo)
    {
        Nombre = nombre;
        Legajo = legajo;
    }

    // Método abstracto: cada subclase define su propio cálculo
    public abstract decimal CalcularSalario();

    // Método común a todos los empleados
    public void MostrarInfo()
    {
        Console.WriteLine($"Legajo: {Legajo} | Nombre: {Nombre}");
        Console.WriteLine($"Salario: ${CalcularSalario():N2}");
        Console.WriteLine(new string('-', 40));
    }
}
