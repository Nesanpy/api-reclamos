Imports Microsoft.AspNetCore.Builder
Imports Microsoft.EntityFrameworkCore
Imports Microsoft.Extensions.Configuration
Imports Microsoft.Extensions.DependencyInjection

Module Program

    Sub Main(args As String())
        Dim builder = WebApplication.CreateBuilder(args)

        builder.Services.AddControllers()
        builder.Services.AddEndpointsApiExplorer()
        builder.Services.AddSwaggerGen()

        builder.Services.AddDbContext(Of AppDbContext)(
            Sub(options)
                options.UseSqlServer(builder.Configuration.GetConnectionString("ConexionBD"))
            End Sub)

        builder.Services.AddScoped(Of ICategoriaRepository, CategoriaRepository)()
        builder.Services.AddScoped(Of IEstadoRepository, EstadoRepository)()
        builder.Services.AddScoped(Of IReclamoRepository, ReclamoRepository)()
        builder.Services.AddScoped(Of ICategoriaService, CategoriaService)()
        builder.Services.AddScoped(Of IEstadoService, EstadoService)()
        builder.Services.AddScoped(Of IReclamoService, ReclamoService)()

        Dim app = builder.Build()

        Using scope = app.Services.CreateScope()
            Dim db = scope.ServiceProvider.GetRequiredService(Of AppDbContext)()
            db.Database.EnsureCreated()
        End Using

        app.UseMiddleware(Of ExceptionHandlingMiddleware)()
        app.UseSwagger()
        app.UseSwaggerUI()
        app.MapControllers()

        app.Run()
    End Sub

End Module
