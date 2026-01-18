using TechsysLog.Control.Domain.Entities;

namespace TechsysLog.Control.Infrastructure.Configuration;

public static class ModelBuilderExtensions
{
    public static void InsertUsuarioAdmin(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usuario>().HasData(
                new Usuario("Admin TechsysLog", "admin@techsyslog.com", 
                "AQAAAAIAAYagAAAAECO43SdEaNqt8ELa5MZMP1qiy1r7Thceow814jpq64+zwoobaG3yrcbIUggESxf+Ww==", 
                ERoleUsuario.Administrador));
    }
}
