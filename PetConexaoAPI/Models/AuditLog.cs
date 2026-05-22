using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PetConexaoAPI.Models
{
    [Table("audit_logs")]
    public class AuditLog
    {
        [Key]
        [Column("id")]
        public int Id { get; set; }

        [Column("usuario_id")]
        public int UsuarioId { get; set; }

        [Column("entity_name")]
        [StringLength(50)]
        public string EntityName { get; set; }

        [Column("action")]
        [StringLength(50)]
        public string Action { get; set; }

        [Column("entity_id")]
        [StringLength(50)]
        public string EntityId { get; set; }

        [Column("old_values")]
        public string OldValues { get; set; }

        [Column("new_values")]
        public string NewValues { get; set; }

        [Column("timestamp")]
        public DateTime Timestamp { get; set; }

        [Column("ip_address")]
        [StringLength(45)]
        public string IpAddress { get; set; }

        [Column("user_agent")]
        public string UserAgent { get; set; }

        [Column("correlation_id")]
        [StringLength(50)]
        public string CorrelationId { get; set; }

        public AuditLog()
        {
            Timestamp = DateTime.UtcNow;
        }
    }
}
