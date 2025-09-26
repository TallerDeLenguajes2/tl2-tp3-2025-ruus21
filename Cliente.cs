public class Cliente
{
    private string nombre;
    private string direccion;
    private int telefono;
    private string datosRefDireccion;

    public string Direccion => direccion;//public para obtener los datos de los campos privados
    public string Nombre => nombre;
    public int Telefono => telefono;

    public Cliente(string nombre, string direccion, int telefono, string datosRefDireccion)
    {
        this.nombre = nombre;
        this.direccion = direccion;
        this.telefono = telefono;
        this.datosRefDireccion = datosRefDireccion;
    }
}