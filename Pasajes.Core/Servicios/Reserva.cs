namespace Pasajes.Core;
public static class Reserva
{
    public static int[] Disponibles(int capacidad, IEnumerable<int> ocupados)
    {
        if (capacidad < 1 || capacidad > 80) throw new ArgumentException("Capacidad inválida.");
        if (ocupados.Any(a => a < 1 || a > capacidad)) throw new ArgumentException("Asiento ocupado inválido.");
        var usados = ocupados.ToHashSet();
        return Enumerable.Range(1, capacidad).Where(a => !usados.Contains(a)).ToArray();
    }
}
