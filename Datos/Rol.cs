using Microsoft.AspNetCore.Identity;

namespace Datos
{
    public class Rol : IdentityRole<int>
    {
        // NO es necesario agregar la colección Usuarios aquí.
        // Identity Framework maneja la relación muchos a muchos a través de la tabla IdentityUserRole<int>
        // que ya está configurada en ApplicationDbContext.

        // Puedes agregar propiedades personalizadas si lo necesitas, pero no la colección de navegación.
        public string Descripcion { get; internal set; } = string.Empty;
    }
}

