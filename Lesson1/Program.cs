
using Lesson1.Models;

namespace Lesson1
{
    public class Program
    {
        public static List<Student> Students = new List<Student>
        {
            new Student
                    {
                        Id=1,
                        Name="Aysel",
                        Age=25
                    },
                    new Student
                    {
                        Id=2,
                        Name="John",
                        Age=40
                    },
                    new Student
                    {
                        Id=3,
                        Name="Tural",
                        Age=18
                    },
        };

        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();

            ///////////////////////////////////////////////////////////
            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            //app.UseHttpsRedirection();

            //app.UseAuthorization();


            //app.MapControllers();


            app.Map("/", () =>
            {
                return "Welcome to ASP.NET Core";
            });

            app.Map("/hello", () =>
            {
                return "Hello Students";
            });

            //route params
            app.Map("/hello/{name}", (string name) =>
            {
                return $"Hello {name}";
            });
            //https://localhost:7184/calc?num1=11&num2=35
            //query params  
            app.Map("/calc", (int num1, int num2) =>
            {
                return num1 + num2;
            });

            app.Map("/student", () =>
            {
                var student = new Student
                {
                    Id = 1,
                    Name = "John",
                    Age = 34
                };

                return student;
            });

            app.MapGet("/students", () =>
            {
                return Students;
            });

            app.MapGet("/students/{id}", (int id) =>
            {
                var student = Students.FirstOrDefault(s => s.Id == id);
                if (student == null)
                {
                    return Results.NotFound("Student not found");
                }
                return Results.Ok(student);
            });

            app.MapPost("/students", (Student obj) =>
            {
                Students.Add(obj);
                return Results.Ok(obj);
            });

            app.MapDelete("/students/{id}", (int id) =>
            {
                var student = Students.FirstOrDefault(s => s.Id == id);
                if (student == null)
                {
                    return Results.NotFound($"Student not found with id : {id}");
                }
                Students.Remove(student);
                return Results.NoContent();
            });



            app.Run();
        }
    }
}
