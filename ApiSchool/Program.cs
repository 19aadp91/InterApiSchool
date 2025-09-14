
using ApiSchool.Extension;

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Services.ConfiguringControllers();
    builder.Services.ConfiguringCors();
    builder.Services.AddServices();
    builder.Services.AddSwaggerGen();

    var app = builder.Build();

    
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseHttpsRedirection();

    app.UseCors("CorsPolicy");

    app.UseAuthentication();

    app.UseAuthorization();

    app.MapControllers();

    app.Run();

}
catch (Exception ex)
{
    Console.WriteLine(ex.ToString());
}
finally
{
    Console.WriteLine("Shut down complete");
}

