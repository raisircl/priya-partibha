var builder = WebApplication.CreateBuilder(args);

// REQUIRED: Register controller services so MapControllers() works
builder.Services.AddControllers();

var app = builder.Build();

app.UseStaticFiles();

app.UseRouting();

app.UseEndpoints(endpoints =>
{
    endpoints.MapControllers();
});


app.Map("/admin", adminapp => 
{   
    
    adminapp.Run(async context =>
    {
        await context.Response.WriteAsync("Hello Admin!");
    });
});
app.Map("/client", async context =>
{
    await context.Response.WriteAsync("Hello Client!");

});

app.Use(async (context, next) =>
{
    // Do something before the next middleware
    await context.Response.WriteAsync("Before next middleware. ");
    Console.WriteLine("1st middleware: Before next middleware.");
    System.Diagnostics.Debug.WriteLine("1st middleware: Before next middleware..................");  
    // Call the next middleware in the pipeline
    await next();
    
    // Do something after the next middleware
    await context.Response.WriteAsync(" After next middleware.");
    Console.WriteLine("1st middleware: After next middleware.");
});
app.Run(async context=> 
        await context.Response.WriteAsync("Hello World!")
       );
app.Run();
