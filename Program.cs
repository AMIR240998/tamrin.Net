using Microsoft.OpenApi;
using tamrin1;
using tamrin1.ActionFilters;
using tamrin1.InterFaces;
using tamrin1.MiddleWares;
using tamrin1.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
// builder.Services.AddSwaggerGen(options =>
// {
//     options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
//     {
//         [new OpenApiSecuritySchemeReference("Token", document)] = []
//     });
//     options.AddSecurityRequirement(new OpenApiSecurityRequirement
//     {
//         {
//             new OpenApiSecurityScheme
//             {
//                 Reference = new OpenApiReference
//                 {
//                     Type = ReferenceType.SecurityScheme,
//                     Id = "Token"
//                 }
//             },
//             Array.Empty<string>()
//         }
//     });
// });
builder.Services.AddRazorPages();

builder.Services.AddControllers(options =>
{
    options.Filters.Add<ValidationFilter>();
});


builder.Services.AddScoped<AuthorizeActionFilter>();
builder.Services.AddControllers(options =>
{
    options.Filters.Add<AuthorizeActionFilter>();
});



builder.Services.AddScoped<IProductService, ProductsServices>();
builder.Services.AddScoped<IAuthService, AuthService>();


// Add services to the container.
builder.Services.AddEndpointsApiExplorer();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.UseHttpsRedirection();

app.UseRouting();
app.UseMiddleware<AuthorizeMiddleware>();
app.UseAuthorization();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
