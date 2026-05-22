namespace PetConexaoAPI.Services.Utils
{
    /// <summary>
    /// Estratégia centralizada de chaves de cache
    /// Define padrões de invalidação para diferentes tipos de dados
    /// NOVO FASE 2: Problema 3 - Cache Invalidation
    /// </summary>
    public static class CacheKeyStrategy
    {
        /// <summary>
        /// Chave para usuário específico
        /// Padrão: "usuario:{id}"
        /// </summary>
        public static string UsuarioKey(int usuarioId) => $"usuario:{usuarioId}";

        /// <summary>
        /// Padrão para invalidar todos os usuários
        /// Uso: RemoveByPatternAsync("usuario:*")
        /// </summary>
        public static string UsuarioPattern => "usuario:*";

        /// <summary>
        /// Chave para agendamentos do usuário
        /// Padrão: "agendamentos:usuario:{id}"
        /// </summary>
        public static string AgendamentosUsuarioKey(int usuarioId) => $"agendamentos:usuario:{usuarioId}";

        /// <summary>
        /// Padrão para invalidar todos os agendamentos
        /// Uso: RemoveByPatternAsync("agendamentos:*")
        /// </summary>
        public static string AgendamentosPattern => "agendamentos:*";

        /// <summary>
        /// Chave para agendamento específico
        /// Padrão: "agendamento:{id}"
        /// </summary>
        public static string AgendamentoKey(int agendamentoId) => $"agendamento:{agendamentoId}";

        /// <summary>
        /// Chave para cuidadores disponíveis
        /// Padrão: "cuidadores:disponíveis"
        /// </summary>
        public static string CuidadoresDisponiveisKey => "cuidadores:disponiveis";

        /// <summary>
        /// Chave para cuidador específico
        /// Padrão: "cuidador:{id}"
        /// </summary>
        public static string CuidadorKey(int cuidadorId) => $"cuidador:{cuidadorId}";

        /// <summary>
        /// Padrão para invalidar todos os cuidadores
        /// Uso: RemoveByPatternAsync("cuidador:*")
        /// </summary>
        public static string CuidadorPattern => "cuidador:*";

        /// <summary>
        /// Chave para analytics/dashboard
        /// Padrão: "analytics:{usuarioId}"
        /// </summary>
        public static string AnalyticsKey(int usuarioId) => $"analytics:{usuarioId}";

        /// <summary>
        /// Padrão para invalidar todos os analytics
        /// Uso: RemoveByPatternAsync("analytics:*")
        /// </summary>
        public static string AnalyticsPattern => "analytics:*";

        /// <summary>
        /// Chave para lista de vídeos libras
        /// Padrão: "libras:videos"
        /// </summary>
        public static string LibrasVideosKey => "libras:videos";

        /// <summary>
        /// Chave para health check cache
        /// Padrão: "health:{servico}"
        /// </summary>
        public static string HealthKey(string servico) => $"health:{servico}";

        /// <summary>
        /// Método utilitário para invalidar cache de um usuário completamente
        /// Remove dados do usuário e seus agendamentos
        /// </summary>
        public static string[] InvalidarUsuarioCompleto(int usuarioId)
        {
            return new[]
            {
                UsuarioKey(usuarioId),
                AgendamentosUsuarioKey(usuarioId),
                AnalyticsKey(usuarioId)
            };
        }

        /// <summary>
        /// Método utilitário para invalidar cache de um agendamento completamente
        /// Remove dados do agendamento e analytics envolvidos
        /// </summary>
        public static string[] InvalidarAgendamentoCompleto(int agendamentoId, int usuarioId)
        {
            return new[]
            {
                AgendamentoKey(agendamentoId),
                AgendamentosUsuarioKey(usuarioId),
                AnalyticsKey(usuarioId)
            };
        }
    }
}
