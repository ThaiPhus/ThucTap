using Microsoft.EntityFrameworkCore;
using StudentManager.Api;

var builder = WebApplication.CreateBuilder(args);

// --- 1. Thêm các services vào container ---

// Thêm DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Thêm services cho Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Thêm cấu hình CORS
var MyAllowSpecificOrigins = "_myAllowSpecificOrigins";
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: MyAllowSpecificOrigins,
                      policy =>
                      {
                          // Đảm bảo URL này là đúng của project Web
                          policy.WithOrigins("https://localhost:7250")
                                .AllowAnyHeader()
                                .AllowAnyMethod();
                      });
});

// --- KẾT THÚC PHẦN SERVICES ---

var app = builder.Build();

// --- 2. Cấu hình HTTP request pipeline ---

// Sử dụng Swagger chỉ trong môi trường development
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Sử dụng CORS
app.UseCors(MyAllowSpecificOrigins);

// --- Định nghĩa các API Endpoints ---
app.MapGet("/api/students", async (AppDbContext db) =>
    await db.Student.ToListAsync());

app.MapGet("/api/students/{id:int}", async (int id, AppDbContext db) =>
    await db.Student.FindAsync(id) is Student student
        ? Results.Ok(student)
        : Results.NotFound());

app.MapPost("/api/students", async (Student student, AppDbContext db) =>
{
    db.Student.Add(student);
    await db.SaveChangesAsync();
    return Results.Created($"/api/students/{student.Id}", student);
});

app.MapPut("/api/students/{id:int}", async (int id, Student inputStudent, AppDbContext db) =>
{
    var student = await db.Student.FindAsync(id);
    if (student is null) return Results.NotFound();

    student.FirstName = inputStudent.FirstName;
    student.LastName = inputStudent.LastName;
    student.Email = inputStudent.Email;
    student.DateOfBirth = inputStudent.DateOfBirth;

    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.MapDelete("/api/students/{id:int}", async (int id, AppDbContext db) =>
{
    if (await db.Student.FindAsync(id) is Student student)
    {
        db.Student.Remove(student);
        await db.SaveChangesAsync();
        return Results.Ok(student);
    }
    return Results.NotFound();
});
// --- KẾT THÚC API ENDPOINTS ---

app.Run();