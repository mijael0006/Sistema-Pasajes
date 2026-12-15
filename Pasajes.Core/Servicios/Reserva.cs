namespace Pasajes.Core;
public static class Reserva
{
    public static int[] Disponibles(int capacidad, IEnumerable<int> ocupados)
    {
        ValidarCapacidad(capacidad);
        var usados = ocupados as int[] ?? ocupados.ToArray();
        ValidarAsientosOcupados(usados, capacidad);
        return Enumerable.Range(1, capacidad).Where(a => !usados.Contains(a)).ToArray();
    }
    private static void ValidarCapacidad(int capacidad)
    {
        if (capacidad < 1 || capacidad > 80) throw new ArgumentException("Capacidad inválida.");
    }
    private static void ValidarAsientosOcupados(int[] ocupados, int capacidad)
    {
        if (ocupados.Any(a => a < 1 || a > capacidad)) throw new ArgumentException("Asiento ocupado inválido.");
    }
}
