namespace Pasajes.Core;
public interface ICatalogo
{
    List<Bus> Buses();
    List<Ruta> Rutas();
    void GuardarBus(Bus bus);
    void GuardarRuta(Ruta ruta);
    void EliminarBus(int id);
    void EliminarRuta(int id);
}
public class Catalogo(ICatalogo datos)
{
    private static readonly System.Text.RegularExpressions.Regex FormatoPlaca = new(@"^[A-Z]{3}-\d{3}$", System.Text.RegularExpressions.RegexOptions.Compiled);
    public List<Bus> Buses() => datos.Buses();
    public List<Ruta> Rutas() => datos.Rutas();
    public void GuardarBus(Bus bus)
    {
        var placa = bus.Placa?.Trim().ToUpperInvariant() ?? "";
        if (!FormatoPlaca.IsMatch(placa) || bus.Capacidad < 1 || bus.Capacidad > 80)
            throw new ArgumentException("Ingrese placa con formato ABC-123 y capacidad entre 1 y 80.");
        datos.GuardarBus(bus with { Placa = placa });
    }
    public void GuardarRuta(Ruta ruta)
    {
        if (string.IsNullOrWhiteSpace(ruta.Origen) || string.IsNullOrWhiteSpace(ruta.Destino) ||
            string.Equals(ruta.Origen.Trim(), ruta.Destino.Trim(), StringComparison.OrdinalIgnoreCase) || ruta.Precio <= 0 || ruta.Precio > 10000 || decimal.Round(ruta.Precio,2) != ruta.Precio)
            throw new ArgumentException("Ingrese ciudades diferentes y un precio válido de hasta dos decimales.");
        datos.GuardarRuta(ruta with { Origen = ruta.Origen.Trim(), Destino = ruta.Destino.Trim() });
    }
    public void EliminarBus(int id) => datos.EliminarBus(id);
    public void EliminarRuta(int id) => datos.EliminarRuta(id);
}
