using BlazorApp1.Components;
using BlazorApp1.Models;
using BlazorApp1.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.AddSingleton<InMemoryStore>();
builder.Services.AddScoped<ObservedStudentsState>();
builder.Services.AddHttpClient<StudentsApiClient>(client =>
    client.BaseAddress = new Uri(builder.Configuration["ApiBaseUrl"]!));

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();
app.UseAntiforgery();

var store = app.Services.GetRequiredService<InMemoryStore>();

app.MapGet("/api/students", () => store.GetStudents());

app.MapGet("/api/students/{id:int}", (int id) =>
{
    var student = store.GetStudent(id);
    return student is not null ? Results.Ok(student) : Results.NotFound();
});

app.MapPost("/api/students", (CreateStudentModel request) =>
{
    var student = store.CreateStudent(request);
    return Results.Created($"/api/students/{student.Id}", student);
});

app.MapGet("/api/courses", () => store.GetCourses());

app.MapPost("/api/students/{id:int}/courses", (int id, AssignCourseRequest request) =>
{
    var (assignment, error) = store.AssignCourse(id, request.CourseId);
    return assignment is not null
        ? Results.Ok(assignment)
        : Results.BadRequest(new { message = error });
});

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
