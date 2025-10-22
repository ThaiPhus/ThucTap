using MediatR;
using Microsoft.EntityFrameworkCore;
using StudentManager.Application.Interfaces;
using StudentManager.Application.Students.Commands; // Using CQRS
using StudentManager.Application.Students.Queries;  // Using CQRS
using StudentManager.Infrastructure.Persistence; // Using Infrastructure

var builder = WebApplication.CreateBuilder(args);

// --- 1. ĐĂNG KÝ DỊCH VỤ (Dependency Injection) ---

// Đăng ký EF Core và DbContext
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Quan trọng: Đăng ký interface và implementation
// Khi Application cần IAppDbContext, nó sẽ được cung cấp AppDbContext
builder.Services.AddScoped<IAppDbContext, AppDbContext>();

// Đăng ký MediatR
// Nó sẽ tự động quét tất cả các Handler trong project Application
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(GetStudentsQuery).Assembly));

// Đăng ký Swagger, CORS (giữ nguyên như cũ)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options => { /* ... cấu hình CORS ... */ });

// --- KẾT THÚC ĐĂNG KÝ DỊCH VỤ ---

var app = builder.Build();

// --- 2. CẤU HÌNH PIPELINE (giữ nguyên) ---
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();
app.UseCors(/*...*/);

// --- ĐIỀU HƯỚNG ENDPOINTS 
app.MapGet("/api/students", async (IMediator mediator) =>
{
    // Gửi Query đến Handler tương ứng
    var students = await mediator.Send(new GetStudentsQuery());
    return Results.Ok(students);
});

app.MapPost("/api/students", async (CreateStudentCommand command, IMediator mediator) =>
{
    // Gửi Command đến Handler
    // Model binding sẽ tự động map JSON body vào object 'command'
    var studentId = await mediator.Send(command);
    return Results.Created($"/api/students/{studentId}", studentId);
});

app.MapDelete("/api/students/{id:int}", async (int id, IMediator mediator) =>
{
    var command = new DeleteStudentCommand { Id = id };
    await mediator.Send(command);
    return Results.NoContent();
});
app.MapGet("/api/students/{id:int}", async (int id, IMediator mediator) =>
{
    var query = new GetStudentByIdQuery { Id = id };
    var student = await mediator.Send(query);

    return student is not null ? Results.Ok(student) : Results.NotFound();
});

// Endpoint cho Update (PUT)
app.MapPut("/api/students/{id:int}",
    async (int id, UpdateStudentCommand command, IMediator mediator) =>
    {
        // Đảm bảo ID từ route khớp với ID trong body
        if (id != command.Id)
        {
            return Results.BadRequest("ID không khớp.");
        }

        await mediator.Send(command);
        return Results.NoContent(); // HTTP 204 No Content là chuẩn cho PUT/Update
    });
// --- KẾT THÚC ENDPOINTS ---

app.Run();