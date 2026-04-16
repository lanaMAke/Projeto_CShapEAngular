using BoschPizza.Models;
using BoschPizza.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using BCrypt.Net; //usado populamente 
using BoschPizza.Data;
using Microsoft.EntityFrameworkCore;

namespace BoschPizza.Controllers;

[ApiController]

[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _configuration;
    private readonly TokenService _tokenService;
    private readonly AppDbContext _context; //adicionado

    // Metodo construtor
    public AuthController(IConfiguration configuration, TokenService tokenService, AppDbContext context)
    {

        _configuration = configuration;
        _tokenService = tokenService;
        _context = context;
    }

    //Busca de requisição adicionada
    //cadastro
    [HttpPost("register")]
    public async Task<IActionResult> Register(User user)
    {
        //Verificação do usuário (verifica se tem algum "dado" errado ou faltando e retornar avisando q tá inválido)
        if(string.IsNullOrEmpty(user.Username) || string.IsNullOrEmpty(user.Password))
        {
          return BadRequest("Dados inválidos.");
        }

        //Verificando ( existe usuário )
        var userExists = await _context.Users.AnyAsync(p => p.Username == user.Username);
        if(userExists) return BadRequest("Usuário já possui cadastro!");
        //transformação da senha "pura" para criptografada

        //user.Password = PasswordHasher(user.Password); > pelo uso de duas libraries.
        user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password, 12); //quanto maior, mais lento 

        //Passagem para salvar no DB
        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        //Retorna falando que foi cadastrado
        return Ok(new{ message = "Usuário cadastrado com sucesso!"});

    }



    [HttpPost("login")]

    public async Task<IActionResult> Login(UserLogin login)
    {
        var user = await _context.Users.FirstOrDefaultAsync(p => p.Username == login.Username);
        
        if (user == null)
        {
            return Unauthorized(new { message = "Usuário ou senha inválidos"});
        }
        

        bool isPasswordValid = BCrypt.Net.BCrypt.Verify(login.Password, user.Password);
        
        if(!isPasswordValid)
        {
            return Unauthorized(new{ message = "Usuário ou senha inválidos"});
        }

        var key = _configuration["Jwt:Key"]!;
        var issuer = _configuration["Jwt:Issuer"]!;
        var audience = _configuration["Jwt:Audience"]!;

        var token = _tokenService.GenerateToken(login.Username, key, issuer, audience);

        return Ok(new { token });
    }
}

