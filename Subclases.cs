namespace SistemaEmpleados;

// Empleado con salario fijo mensual
public class EmpleadoFijo : Empleado
{
    private decimal salarioBase;

    public EmpleadoFijo(string nombre, string legajo, decimal salarioBase)
        : base(nombre, legajo)
    {
        this.salarioBase = salarioBase;
    }

    public override decimal CalcularSalario()
    {
        return salarioBase;
    }
}

// Empleado por horas trabajadas
public class EmpleadoPorHoras : Empleado
{
    private int     horasTrabajadas;
    private decimal valorHora;

    public EmpleadoPorHoras(string nombre, string legajo, int horas, decimal valorHora)
        : base(nombre, legajo)
    {
        this.horasTrabajadas = horas;
        this.valorHora       = valorHora;
    }

    public override decimal CalcularSalario()
    {
        return horasTrabajadas * valorHora;
    }
}

// Empleado con salario base más comisión por ventas
public class EmpleadoConComision : Empleado
{
    private decimal salarioBase;
    private decimal totalVentas;
    private decimal porcentajeComision;

    public EmpleadoConComision(string nombre, string legajo,
        decimal salarioBase, decimal ventas, decimal comision)
        : base(nombre, legajo)
    {
        this.salarioBase        = salarioBase;
        this.totalVentas        = ventas;
        this.porcentajeComision = comision;
    }

    public override decimal CalcularSalario()
    {
        return salarioBase + (totalVentas * porcentajeComision / 100);
    }
}
