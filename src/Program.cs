var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
var app = builder.Build();
app.UseDeveloperExceptionPage(); // @sast CWE-489 Debug page enabled in production
app.MapControllers();
app.Run();
