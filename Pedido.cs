public class Pedido
{
    private int nro;
    private string obs;
    private Cliente client;
    private EstadoPedido estado; //enum para el estado
    private Cadete cadete;

    public EstadoPedido Estado => estado;
    public int Nro => nro;
    public string Obs => obs;
    public Cliente Cliente => client;
    public Cadete Cadete => cadete;

    public void SetCadete(Cadete cadet){//metodo publico para setear el valor privado
        cadete = cadet;
    }

    //constructor
    public Pedido(int n, string observacion, Cliente cli)
    {
        nro = n;
        obs = observacion;
        client = cli;
        estado = EstadoPedido.Pendiente;
        cadete = null;
    }
//tp3
    public string VerDireccionCliente()
    {
        return $"{client.Direccion}";
    }

    public string VerDatosCliente()
    {
        return$"Nombre: {client.Nombre}, Tel: {client.Telefono} y direccion: {client.Direccion}";
    }

    public void CambiarEstado()
    {
        if (estado == EstadoPedido.Pendiente)
        {
            estado = EstadoPedido.Entregado;
        }
        else
        {
            estado = EstadoPedido.Pendiente;
        }
    }

}
public enum EstadoPedido { Pendiente, Entregado }