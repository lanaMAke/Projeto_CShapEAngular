using BoschPizza.Models;

namespace BoschPizza.Services;

public static class ClienteService
{
    static List<Cliente> Clientes {get;}
    static int nextId = 1;

    // Pegando minha lista com todos os Cliente. 
    public static List<Cliente> GetAll() => Clientes;
    // Pegando meus Clientes que foi passado, e "separando" para se tornarem Objetos por Id
    public static Cliente? Get(int id) => Clientes.FirstOrDefault(p => p.Id == id);


    //Methods

    //add Cliente
    public static void Add(Cliente cliente)
    {
        //Add Id automático
        cliente.Id = nextId++;
        Clientes.Add(cliente);
    
    }

    //Editas || Atualizar o cadastro
    public static void Update(Cliente cliente)
    {
        //variavel receber a posição do cliente no meio da lista lá de Clientes - buscando pelo Id
        var index = Clientes.FindIndex(p => p.Id == cliente.Id);
        //validação - se não encontrar parar o method
        if(index == -1) return;
        //Substituição do antigo objeto, pelo objeto atualizado agr :) ( pegando o indice e substituindo pelo objeto atualizado)
        Clientes[index] = cliente;

    }

    //Deletar do storico
    public static void Delete(int id)
    {
        //passa a posição do objeto escolhido pela busca do Id;
        var cliente = Get(id);
        //validação - se não encontrar a posição passada, parar o method
        if(cliente is null) return;
        //Deleta
        Clientes.Remove(cliente);
    }

}