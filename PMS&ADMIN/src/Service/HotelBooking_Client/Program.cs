using HotelBooking_Client.ServiceExtension;

var builder = WebApplication.CreateBuilder(args);
builder.Services.ConfigureServices(builder.Configuration);

var app = builder.Build();
app.ConfigureBuilder(app.Environment);

app.Run();
