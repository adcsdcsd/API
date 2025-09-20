using Microsoft.EntityFrameworkCore;
using MultimediaModel;
using UsuarioModel;
using CopropiedadModel;
using reservaCopropiedadModels;

public class RoyalData : DbContext
{
    public RoyalData(DbContextOptions<RoyalData> options)
        : base(options)
    {
    }

    public DbSet<Usuario> Usuarios { get; set; } = default!;
    public DbSet<Multimedia> Multimedias { get; set; } = default!;
    public DbSet<Copropiedad> Copropiedades { get; set; } = default!;
    public DbSet<ReservaCopropiedad> ReservasCopropiedades { get; set; } = default!;



    }
