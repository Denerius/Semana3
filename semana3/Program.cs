var builder = WebApplication.CreateBuilder(args);
builder.WebHost.UseUrls("http://0.0.0.0:8000");
var app = builder.Build();

app.MapGet("/", () => new {
    mensagem="API funcionando..."
});

app.MapGet("/for", () => {
   for(int i = 0; i < 5; i++){
        Console.WriteLine(i);
    }
    
});

app.MapGet("/while", () => {
    int i = 0;
    while(i < 5){
        Console.WriteLine(i);
        i++;
    }
});

app.MapGet("/objeto", () => {
    
   
});


app.Run();
