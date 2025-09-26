using System.Text.Json.Serialization;
public class Cadete
{
    [JsonInclude] //podria poner public int Id { get; private set; } en cada atributo pero como esta en private utilizo JsonInclude
    private int id;
    [JsonInclude]
    private string nombre;
    [JsonInclude]
    private string direccion;
    [JsonInclude]
    private int telefono;

    public int Id => id;
    public string Nombre => nombre;


    //Constructor

    public Cadete(int id, string nom, string direcc, int tel)
    {
        this.id = id;
        nombre = nom;
        direccion = direcc;
        telefono = tel;
    }

    //constructor obligatorio para JsonSerializer
    public Cadete()//aqui el archivo me proporciona todos los datos y tampoco tengo lista que inicializar
    {
        
    }


    
}
