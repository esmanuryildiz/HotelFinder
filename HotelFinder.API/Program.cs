var builder = WebApplication.CreateBuilder(args);

// Controller'larý servis olarak ekleyin
builder.Services.AddControllers();

//Swaggerý ekleme
builder.Services.AddSwaggerDocument(config => {
config.PostProcess = (doc =>
{
    doc.Info.Title = "All Hotels API";
    doc.Info.Version = "1.0.13";
});
});

var app = builder.Build();

// Yönlendirme servisini aktif edin (Gelen isteði doðru route'a yönlendirmek için)
app.UseRouting();


//swaggerý ekleme2
app.UseOpenApi();
app.UseSwaggerUi();


// Controller'larý haritaya ekleyin ve yönlendirmeyi baðlayýn
app.MapControllers();



// Uygulamayý çalýþtýrýn
app.Run();