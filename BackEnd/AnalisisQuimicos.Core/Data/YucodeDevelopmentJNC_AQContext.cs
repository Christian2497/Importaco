using System;
using System.Reflection;
using AnalisisQuimicos.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace AnalisisQuimicos.Core.Data
{
    public partial class YucodeDevelopmentJNC_AQContext : DbContext
    {
        public YucodeDevelopmentJNC_AQContext()
        {
        }

        public YucodeDevelopmentJNC_AQContext(DbContextOptions<YucodeDevelopmentJNC_AQContext> options)
            : base(options)
        {
        }
        public virtual DbSet<Clientes> Clientes { get; set; }
        public virtual DbSet<ClientesHistorico> ClientesHistorico { get; set; }
        public virtual DbSet<ClientesContactos> ClientesContactos { get; set; }
        public virtual DbSet<ClientesContactosHistorico> ClientesContactosHistorico { get; set; }
        public virtual DbSet<Perfiles> Perfiles { get; set; }
        public virtual DbSet<Usuarios> Usuarios { get; set; }
        public virtual DbSet<UsuariosHistorico> UsuariosHistorico { get; set; }
        public virtual DbSet<VistaClienteHistoricoInfoCompleta> VistaClienteHistoricoInfoCompleta{ get; set; }
    	public virtual DbSet<Logsbbdds> Logsbbdds { get; set; }
        public virtual DbSet<Products> Products { get; set; }
        public virtual DbSet<PrintedProducts> PrintedProducts { get; set; }
        public virtual DbSet<LineDescriptions> LineDescriptions { get; set; }


        public virtual DbSet<UsuariosSesionesHistorico> UsuariosSesionesHistorico { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);

        //AMF INI PRUEBAS TRABAJAR CON BBDD
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //optionsBuilder.UseSqlServer("Server=ALBERTO-YUCODE\\SQLEXPRESS2019;Database=YC.Development.JNC_AQ;User Id=sa;Password=tu8-thuf");
            base.OnConfiguring(optionsBuilder);
        }
    }
}
