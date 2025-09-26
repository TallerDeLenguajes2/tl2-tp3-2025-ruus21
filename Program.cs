gitignore// See https://aka.ms/new-console-template for more information
IAccesoADatos, accesoADatos = null;//inicio accesoADatos clase interfaz
bool bandera;
int op = 0, numPedido = 0;
string entrada;
Console.WriteLine("Ingrese 0 para leer csv o 1 para leer json.");
if (int.TryParse(Console.ReadLine(), out op))
{
    if (op == 0)
    {
        accesoADatos = new AccesoADatosCSV(); //solicito opcion
    }
    else
    {
        accesoADatos = new AccesoADatosJason();
    }
}
if (accesoADatos == null)
{
    Console.WriteLine("Opción inválida.");//por si no llegara crearse hago un return
    return;
}

Console.WriteLine("Ingrese la direccion del archivo de texto de cadeteria.");
entrada = Console.ReadLine();
var cadeteria = accesoADatos.CargarCadeteria(entrada);//cargo con la clase los datos
Console.WriteLine("Ingrese la direccion del archivo de texto de cadetes.");
entrada = Console.ReadLine();
var cadetes = accesoADatos.CargarCadetes(entrada);

cadeteria.SetListaCadetes(cadetes);//coloco la lista de los cadetes obtenidos del archivo a la cadeteria que se inicio con la lista vacia


do
{
    Console.WriteLine("Ingrese un numero para hacer una de las siguientes operaciones:");
    Console.WriteLine("1 - Dar de alta pedidos");
    Console.WriteLine("2 - Asignar pedido a un cadete");
    Console.WriteLine("3 - Cambiar el estado de un pedido");
    Console.WriteLine("4 - Reasignar el pedido a otro cadete");
    Console.WriteLine("Presione 0 para finalizar");
    entrada = Console.ReadLine();
    if (int.TryParse(entrada, out op))
    {
        switch (op)
        {

            case 1:
                {
                    numPedido++;
                    Console.WriteLine("Ingrese el nombre del cliente");
                    string nombreCliente = Console.ReadLine();
                    Console.WriteLine("Ingrese Direccion del cliente");
                    string direccionCliente = Console.ReadLine();
                    int telefonoCliente;
                    while (true) //iteracion para repetir por si pone mal numero
                    {
                        Console.WriteLine("Ingrese el telefono del cliente");
                        entrada = Console.ReadLine();
                        if (int.TryParse(entrada, out telefonoCliente)) break;//break por si diera verdadero el tryparse
                        Console.WriteLine("Número inválido. Intente nuevamente.");
                    }

                    Console.WriteLine("Ingrese datos de referencia de la direccion");
                    string refDireccionCliente = Console.ReadLine();
                    Console.WriteLine("Ingrese observacion del pedido");
                    string obsPedido = Console.ReadLine();

                    Cliente cli = new Cliente(nombreCliente, direccionCliente, telefonoCliente, refDireccionCliente);
                    Pedido ped = new Pedido(numPedido, obsPedido, cli);//armo la clase pedido                 
                    cadeteria.ListadoPedidos.Add(ped);//agrego el pedido armado a la lista de pedidos de la clase cadeteria, la lista guarda referencia del objeto creado, no hace duplicado o copia
                    break;
                }

            case 2:
                {
                    bandera = false;
                    cadeteria.MostrarCadetes();
                    Console.WriteLine("Ingrese el Id del cadete que desea asignarle el pedido");
                    //verifico que exista en la lista
                    if (!int.TryParse(Console.ReadLine(), out int idCadete) || !cadeteria.Listado.Any(c => c.Id == idCadete))
                    {
                        Console.WriteLine("Cadete no encontrado.");
                        break;
                    }
                    Console.WriteLine("Lista de pedidos pendientes sin asignar");
                    foreach (var pedidos in cadeteria.ListadoPedidos)
                    {
                        if (pedidos.Estado == EstadoPedido.Pendiente && pedidos.Cadete == null)//me aseguro que este pendiente y que no tenga un cadete ya asignado
                        {
                            Console.WriteLine($"Pedido Nro: {pedidos.Nro}, obs: {pedidos.Obs}");
                            bandera = true;
                        }
                    }
                    if (!bandera)//bandera por si la lista estuviera vacia corta todo el prceso
                    {
                        Console.WriteLine("No hay pedidos para asignar");
                        break;
                    }
                    Console.WriteLine("Ingrese el numero del pedido que desee asignar");//me aseguro que el numero coincida, que este en estado pendiente y que no tenga un cadete asignado
                    //verifico que exista el pedido en la lista
                    if (!int.TryParse(Console.ReadLine(), out int nroPedidoBuscado) || !cadeteria.ListadoPedidos.Any(p => p.Nro == nroPedidoBuscado && p.Estado == EstadoPedido.Pendiente && p.Cadete == null))
                    {
                        Console.WriteLine("Pedido no encontrado o ya asignado.");
                        break;
                    }
                    
                    cadeteria.AsignarCadeteAPedido(idCadete, nroPedidoBuscado);
                    break;
                }
            case 3:
                {
                    bandera = false;
                    Console.WriteLine("Lista de pedidos pendientes asignados");
                    foreach (var pedido in cadeteria.ListadoPedidos)
                    {
                        if (pedido.Estado == EstadoPedido.Pendiente && pedido.Cadete != null)//aseguro que el estado sea pendiente y que tenga un cadete asignado
                            {
                                Console.WriteLine($"Pedido Nro: {pedido.Nro}, obs: {pedido.Obs}, estado:{pedido.Estado}");
                                bandera = true;
                            }
                    }

                    if (!bandera)//bandera para cortar el proceso
                    {
                        Console.WriteLine("No hay pedidos para asignar");
                        break;
                    }

                    Console.WriteLine("Ingrese el numero del pedido");//me aseguro que coincida el numero, que el pedido tenga cadete y que este pendiente
                    if (!int.TryParse(Console.ReadLine(), out int nroPedido) || !cadeteria.ListadoPedidos.Any(p => p.Nro == nroPedido && p.Cadete != null && p.Estado == EstadoPedido.Pendiente))
                    {
                        Console.WriteLine("Número inválido.");
                        break;
                    }
                    //busco el pedido en la lista de cadeteria
                    Pedido pedidoBuscado = cadeteria.ListadoPedidos.FirstOrDefault(p => p.Nro == nroPedido);
                    pedidoBuscado.CambiarEstado();
                    Console.WriteLine($"El pedido nro: {pedidoBuscado.Nro} su estado fue cambiado a {pedidoBuscado.Estado}");
                    break;
                }
            case 4:
                {
                    bandera = false;
                    Console.WriteLine("Lista de pedidos pendientes asignados");
                    
                    foreach (var pedido in cadeteria.ListadoPedidos)
                    {
                        if (pedido.Estado == EstadoPedido.Pendiente && pedido.Cadete != null)//me aseguro que el pedido este pendiente y con un cadete
                        {
                            Console.WriteLine($"Pedido Nro: {pedido.Nro}, obs: {pedido.Obs}, estado: {pedido.Estado}");
                            bandera = true;
                        }
                    }

                    if (!bandera)//bandera para cortar el proceso
                    {
                        Console.WriteLine("No hay pedidos para asignar");
                        break;
                    }

                    Console.WriteLine("Ingrese el numero del pedido");//vertifico que el pedido pertenezca al listado y que verifique  que este pendiente para no elegir uno completado
                    if (!int.TryParse(Console.ReadLine(), out int nroPedido) || !cadeteria.ListadoPedidos.Any(p => p.Nro == nroPedido && p.Estado == EstadoPedido.Pendiente && p.Cadete != null))
                    {
                        Console.WriteLine("Número inválido.");
                        break;
                    }

                    //busco el id del cadete que tiene el pedido actualmente
                    var idCadeteActual = cadeteria.ListadoPedidos.FirstOrDefault(p => p.Nro == nroPedido)?.Cadete?.Id;//busco directamente el id del cadete actual en el listado donde el pedido cumpla con el numero, el ? es para devolver null por si no llegara existir el cadete y si id no existiera

                    cadeteria.MostrarCadetes();
                    Console.WriteLine("Ingrese el ID del cadete");
                    if (!int.TryParse(Console.ReadLine(), out int idCadete) || !cadeteria.Listado.Any(c => c.Id == idCadete))
                    { //para asegurarme que sea valido
                        Console.WriteLine("Número inválido.");
                        break;
                    }

                    //validacion de que no reasigne al mismo cadete
                    if (idCadeteActual ==idCadete)
                    {
                        Console.WriteLine("No se puede reasignar el pedido al mismo cadete.");
                        break;
                    }

                    cadeteria.ReasignarPedido(nroPedido, idCadete);
                    break;
                }
        }
    }

} while (op != 0);

cadeteria.GenerarInforme();