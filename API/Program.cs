using API;
using AutoMapper;
using BL_Interfaces;
using DAL_interfaces;
using Yedidim_2BL;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddScoped<IVolunteerDal, VolunteerDAL>(); ;
builder.Services.AddScoped<IcallDal, CallsDAL>(); ;

builder.Services.AddScoped<IVolunteerBL, VolunteerBL>();
builder.Services.AddScoped<ICallBl, CallBL>();

builder.Services.AddAutoMapper(typeof(MappingProfile));

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
