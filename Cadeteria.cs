using System.Text.Json.Serialization;
public class Cadeteria
{
    [JsonInclude]//json include se usa cuando tenes parametros private
    private string nombre;
    [JsonInclude]
    private int telefono;
    [JsonInclude]
    private List<Cadete> listado;
    [JsonInclude]
    private List<Pedido> listaPedidos;

    public List<Cadete> Listado => listado;
    public List<Pedido> ListadoPedidos => listaPedidos;

    public void SetListaCadetes(List<Cadete> Listado)
    {
        listado = Listado;
    }

    //constructor
    public Cadeteria(string nom, int tel, List<Cadete> lista)
    {
        nombre = nom;
        telefono = tel;
        listado = lista;
        listaPedidos = new List<Pedido>();
    }

    public Cadeteria()//constructor vacion obligatorio para leer Json
    {
        listado = new List<Cadete>();//inicializo las listas ya que el archivo no brinda la lista
        listaPedidos = new List<Pedido>();
    }

    //TP2

    public float JornalACobrar(int idCadete)
    {
        float cobroCadete = 0;
        const float MONTO_POR_ENVIO = 500;
        foreach (var pedido in listaPedidos)
        {
            if (pedido.Cadete.Id == idCadete && pedido.Estado == EstadoPedido.Entregado)
            {
                cobroCadete += MONTO_POR_ENVIO;
            }
        }
        return cobroCadete;
    }

    public void AsignarCadeteAPedido(int idCadete, int idPedido)
    {
        var cadeteAAsignar = listado.FirstOrDefault(c => c.Id == idCadete);
        foreach (var pedido in listaPedidos)
        {
            if (pedido.Nro == idPedido)
            {
                pedido.SetCadete(cadeteAAsignar);
            }
        }
    }

    //TP2

    public string GenerarInforme()
    {
        string informe = "";
        float montoTotal = 0, montoPorCadete;
        int TotalEnvios = 0, cantCadetes = listado.Count;
        foreach (var cadete in listado)
        {
            int envioPorCadete = 0;
            montoPorCadete = JornalACobrar(cadete.Id);
            foreach (var pedido in listaPedidos)
            {
                if (pedido.Cadete.Id == cadete.Id && pedido.Estado == EstadoPedido.Entregado)
                {
                    envioPorCadete++;
                    TotalEnvios++;
                }
            }
            montoTotal += montoPorCadete;
            //tp3
            
            informe += $"Total de envios del cadete {cadete.Nombre}: {envioPorCadete}, paga de ${montoPorCadete}";
        }
        float promedio = (float)TotalEnvios / cantCadetes;

        informe += $"El promedio de envios de cadetes es: {promedio}";
        informe += $"El total de envios: {TotalEnvios} con un total de {montoTotal}";
        return informe;
    }
    
    public void ReasignarPedido(int numeroPedido, int idCadeteNuevo)
    {

        var pedidoBuscado = listaPedidos.FirstOrDefault(p => p.Nro == numeroPedido);//busco el pedido
        if (pedidoBuscado == null) return;//si no encuentro hago return
        var cadeteBuscado = listado.FirstOrDefault(c => c.Id == idCadeteNuevo);//busco cadete
        if (cadeteBuscado == null) return;

        pedidoBuscado.SetCadete(cadeteBuscado);//del pedido uso la funcion setcadete para asignarle el nuevo cadete

        
    }
//tp3
    public string MostrarCadetes()
    {
        string Cadetes = "Listado de nombre e Id de los cadetes";
        foreach (var cadete in listado)
        {
            Cadetes += $"Nombre: {cadete.Nombre} ID {cadete.Id}";
        }
        return Cadetes;
    }
}