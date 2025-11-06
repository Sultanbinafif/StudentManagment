using Microsoft.EntityFrameworkCore;
using StudentManagment.Application.Services;
using StudentManagment.Domain.InterFaces;
using StudentManagment.Infrastructure.Data;
using StudentManagment.Infrastructure.Repository; // صححنا الاسم
using StudentManagment.Infrastructure.Repostriy;
using System;

var builder = WebApplication.CreateBuilder(args);

// 1️⃣ إعداد قاعدة البيانات
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 2️⃣ ربط Repositories
builder.Services.AddScoped<IStudent, StudentRepository>();
builder.Services.AddScoped<IClassService, ClassRepository>();
builder.Services.AddScoped<IAttendanceService, AttendanceRepository>();
builder.Services.AddScoped<IGradeService, GradeRepository>();
builder.Services.AddScoped<ISubjectService, SubjectRepository>();
builder.Services.AddScoped<ITeacherService, TeacherRepository>();

/*
builder.Services.AddScoped<IGradeService, GradeRepository>();
builder.Services.AddScoped<ISubjectService, SubjectService>();

builder.Services.AddScoped<ITeacherService , TeacherRepository>();
*/

// 3️⃣ ربط Services
builder.Services.AddScoped<StudentServices>();
builder.Services.AddScoped<ClassRepository>();

builder.Services.AddScoped<AttendanceRepository>();
builder.Services.AddScoped<GradeRepository>();
builder.Services.AddScoped< SubjectService>();

builder.Services.AddScoped<TeacherRepository>();

// 4️⃣ إعداد CORS للسماح لتطبيق React
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

// 5️⃣ إضافة Controllers و Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 6️⃣ بناء التطبيق
var app = builder.Build();

// 7️⃣ Middleware
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowReactApp");
app.UseHttpsRedirection();
app.UseAuthorization();

app.MapControllers();

app.Run();
