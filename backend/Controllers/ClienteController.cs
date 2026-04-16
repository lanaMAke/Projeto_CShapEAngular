//Requisições e rotas
 
using BoschPizza.Data;
using BoschPizza.Models;
using BoschPizza.Services;

//usings importantes para o dev e "Chamamentos" que irei utilizar durante o código. 
using Microsoft.AspNetCore.Mvc; //Model-viem-controller
using Microsoft.AspNetCore.Authorization; //Autorização e acessos
using Microsoft.EntityFrameworkCore;//Acesso ao DB -  ORM

namespace BoschPizza.Controllers;

[ApiController] //indicando o que é essa classe 

//Definição de rotas 

//Rota base
[Route("[controller]")]
[Authorize]

public class ClienteController : ControllerBase
{
    private readonly AppDbContext _context; //utilização do 'readonly' - fica imutavel o context durante o uso.

    //condensando tudo do meu clienteController para a variavel context
    public ClienteController(AppDbContext context)
    {
        _context = context;
    } 

    // São methods criados para receber requisições HTTP

    //Map das requisições em HTTP - Get ( puxar | trazer as informações)
    [HttpGet]

    public async Task<ActionResult<List<Cliente>>> GetAll()
    {
        return await _context.Clientes.ToListAsync();
    }

    // Requsição vinda por Id
    [HttpGet("{id}")]
    
    public async Task<ActionResult<Cliente>> Get(int id)
    {
        var cliente = await _context.Clientes.FindAsync(id);

        if(cliente is null) return NotFound();

        return cliente;
    }

     //Map das requisições em HTTP - Post ( Colocar | criar as "informações")
    [HttpPost]
    
    public async Task<IActionResult> Create(Cliente cliente)
    {
        _context.Clientes.Add(cliente);
        await _context.SaveChangesAsync();

        //para confirmar que deu boa - retornar status - 201 ( Created)
        return CreatedAtAction(nameof(Get), new {id=cliente.Id}, cliente);
    }

    //Map das requisições em HTTP - Put ( Editar | Modificar as "informações") - "/pizza/{id}"
    [HttpPut("{id}")]

    public async Task<IActionResult> Update(int id, Cliente cliente)
    {
         //Verifica se o id da URL é diferente do Id enviado no corpo
        if (id != cliente.Id) return BadRequest();

        //verificar se o cliente existe na lista
        var existe = await _context.Clientes.FindAsync(id);

        //Se nao existir, retorna 404 Not Found
        if (existe is null) return NotFound();

        //Atualiza o cliente
        existe.Nome = cliente.Nome;
        existe.Endereco = cliente.Endereco;
        existe.Telefone = cliente.Telefone;

        await _context.SaveChangesAsync();

        //Retorna 204 NoContent, indicando qe a atualizacao foi realizada
        return NoContent();
    }

     //Map das requisições em HTTP - Delete (Apagar dado/informação - pelo Id)

     [HttpDelete("{id}")]

     public async Task<IActionResult> Delete(int id)
     {
        var cliente = await _context.Clientes.FindAsync(id);

        if(cliente is null) return NotFound();

        _context.Clientes.Remove(cliente);
        await _context.SaveChangesAsync();

        return NoContent();


     }
    



}