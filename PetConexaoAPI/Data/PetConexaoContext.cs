using Microsoft.EntityFrameworkCore;
using PetConexaoAPI.Models;
using PetConexaoAPI.Services;

namespace PetConexaoAPI.Data
{
    public class PetConexaoContext : DbContext
    {
        public PetConexaoContext(DbContextOptions<PetConexaoContext> options) : base(options) { }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Cuidador> Cuidadores { get; set; }
        public DbSet<Agendamento> Agendamentos { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<LibrasVideo> LibrasVideos { get; set; } // NOVO: Vídeos em LIBRAS para acessibilidade
        public DbSet<RefreshToken> RefreshTokens { get; set; } // NOVO FASE 2: Refresh tokens com revogação
        public DbSet<UserConsent> UserConsents { get; set; } // NOVO FASE 3: Gestão de consentimento LGPD/GDPR
        public DbSet<DataDeletionRequest> DataDeletionRequests { get; set; } // NOVO FASE 3: Direito ao esquecimento LGPD/GDPR

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configurar entidades
            modelBuilder.Entity<Usuario>(entity =>
            {
                entity.HasKey(e => e.Id);
<<<<<<< HEAD
                entity.Ignore(e => e.Senha); // Propriedade em memória para validação, não mapeada no banco de dados
=======
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
                entity.Property(e => e.Nome).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.Property(e => e.SenhaHash).IsRequired();
                entity.Property(e => e.Telefone).HasMaxLength(20);
                entity.Property(e => e.CriadoEm).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.HasIndex(e => e.Email).IsUnique();
            });

            modelBuilder.Entity<Cuidador>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nome).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Cidade).IsRequired().HasMaxLength(100);
<<<<<<< HEAD
                entity.Property(e => e.Cep).HasMaxLength(10);
=======
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
                entity.Property(e => e.Preco).HasPrecision(10, 2);
                entity.Property(e => e.Avaliacao).HasPrecision(3, 1).HasDefaultValue(0);
                entity.Property(e => e.CriadoEm).HasDefaultValueSql("CURRENT_TIMESTAMP");
                entity.HasIndex(e => e.Cidade);
<<<<<<< HEAD

                // Relacionamento com Usuario (Login)
                entity.HasOne<Usuario>()
                    .WithMany()
                    .HasForeignKey(e => e.UsuarioId)
                    .OnDelete(DeleteBehavior.SetNull);
=======
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
            });

            modelBuilder.Entity<Agendamento>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Status).HasMaxLength(50).HasDefaultValue("pendente");
<<<<<<< HEAD
                entity.Property(e => e.PetNome).IsRequired().HasMaxLength(100);
                entity.Property(e => e.PetTipo).IsRequired().HasMaxLength(50);
                entity.Property(e => e.PetPorte).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Servico).IsRequired().HasMaxLength(200);
                entity.Property(e => e.CheckIn).IsRequired();
                entity.Property(e => e.Total).HasPrecision(10, 2);
=======
>>>>>>> 78e3ffd5947e12966c6304ca525b7bba28f57eab
                entity.Property(e => e.CriadoEm).HasDefaultValueSql("CURRENT_TIMESTAMP");
                
                // Foreign Keys
                entity.HasOne<Usuario>()
                    .WithMany()
                    .HasForeignKey(e => e.UsuarioId)
                    .OnDelete(DeleteBehavior.Cascade);
                
                entity.HasOne<Cuidador>()
                    .WithMany()
                    .HasForeignKey(e => e.CuidadorId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Índices
                entity.HasIndex(e => e.UsuarioId);
                entity.HasIndex(e => e.CuidadorId);
                entity.HasIndex(e => e.Data);
                entity.HasIndex(e => new { e.UsuarioId, e.Data });
            });

            // Configure AuditLog
            modelBuilder.Entity<AuditLog>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.EntityName).IsRequired();
                entity.Property(e => e.Action).IsRequired();
                entity.Property(e => e.Timestamp).HasDefaultValueSql("CURRENT_TIMESTAMP");
                
                // Índices para queries de auditoria
                entity.HasIndex(e => e.EntityName);
                entity.HasIndex(e => e.UsuarioId);
                entity.HasIndex(e => e.Timestamp);
                entity.HasIndex(e => new { e.EntityName, e.Timestamp });
                entity.HasIndex(e => e.CorrelationId);
            });

            // Configure LibrasVideo (NEW: Accessibility LIBRAS content)
            modelBuilder.Entity<LibrasVideo>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Pagina).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Titulo).IsRequired().HasMaxLength(200);
                entity.Property(e => e.CaminhoVideo).IsRequired().HasMaxLength(500);
                entity.Property(e => e.Descricao).HasMaxLength(1000);
                entity.Property(e => e.Ativo).HasDefaultValue(true);
                entity.Property(e => e.CriadoEm).HasDefaultValueSql("CURRENT_TIMESTAMP");
                
                // Índices para performance
                entity.HasIndex(e => e.Pagina);
                entity.HasIndex(e => new { e.Pagina, e.Ativo, e.Ordem });
            });

            // Configure UserConsent (NOVO FASE 3: LGPD/GDPR Compliance)
            modelBuilder.Entity<UserConsent>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Type).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Granted).IsRequired();
                entity.Property(e => e.GrantedAt).IsRequired();
                entity.Property(e => e.IpAddress).HasMaxLength(45);
                entity.Property(e => e.UserAgent).HasMaxLength(500);
                entity.Property(e => e.PolicyVersion).HasMaxLength(255);
                entity.Property(e => e.IsActive).HasDefaultValue(true);
                
                // Foreign Key
                entity.HasOne(e => e.Usuario)
                    .WithMany()
                    .HasForeignKey(e => e.UsuarioId)
                    .OnDelete(DeleteBehavior.Cascade);
                
                // Índices
                entity.HasIndex(e => e.UsuarioId);
                entity.HasIndex(e => new { e.UsuarioId, e.Type });
                entity.HasIndex(e => new { e.UsuarioId, e.IsActive });
                entity.HasIndex(e => e.GrantedAt);
            });

            // Configure DataDeletionRequest (NOVO FASE 3: Right to be Forgotten)
            modelBuilder.Entity<DataDeletionRequest>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.UsuarioId).IsRequired();
                entity.Property(e => e.RequestedAt).IsRequired();
                entity.Property(e => e.ScheduledForDeletion).IsRequired();
                entity.Property(e => e.Reason).HasMaxLength(500);
                entity.Property(e => e.IpAddress).HasMaxLength(45);
                entity.Property(e => e.Status).IsRequired().HasMaxLength(20).HasDefaultValue("PENDING");
                entity.Property(e => e.ConfirmedViaEmail).HasDefaultValue(false);
                
                // Foreign Key
                entity.HasOne(e => e.Usuario)
                    .WithMany()
                    .HasForeignKey(e => e.UsuarioId)
                    .OnDelete(DeleteBehavior.Cascade);
                
                // Índices
                entity.HasIndex(e => e.UsuarioId);
                entity.HasIndex(e => e.Status);
                entity.HasIndex(e => e.ScheduledForDeletion);
                entity.HasIndex(e => new { e.UsuarioId, e.Status });
            });
        }
    }
}
