public class Funcionario{
    private string? nome;
    private int idade;
    private string? cargo;
    private string? departamento;

    public string GetNome(){
        return nome;
    }

    public void SetNome(string nome){
        this.nome = nome;
    }

    public int GetIdade(){
        return idade;
    }

    public void SetIdade(int idade){
        this.idade = idade;
    }

    public string GetCargo(){
        return cargo;
    }

    public string GetDepartamento(){
        return departamento;
    }

    public void SetDepartamento(string departamento){
        this.departamento = departamento;
    }


//Começo da API
    var builder = WebApplication.CreateBuilder(args);

    builder.WebHost.UseUrls("http://0.0.0.0:8000");

    var app = vuilder.Build();

    //Vetor e variavel auxiliar de controle
    Funcionario[] funcionarios = new Funcionario[100];
    int totalFuncionarios = 0;

    app.Mapget("/", () => "API de funcionários da SkyMoon S.A. em execução.");

    app.MapPost("/funcionarios/{nome}/{idade}/{cargo}/{departamento}",
        (string nome, int idade, string cargo, string departamento) => {
            if (totalFuncionarios >= funcionarios.Length){
                return Results.BadRequest("Limite de funcionários atingido.");
            }
        })
}