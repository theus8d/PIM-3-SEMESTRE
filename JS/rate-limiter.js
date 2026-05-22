/**
 * Frontend Rate Limiter - Previne spam de requisições
 * NOVO FASE 2: Problema 5 - Rate Limiting Frontend
 * 
 * Uso:
 * const limiter = new RateLimiter();
 * 
 * // Registra tentativa de requisição
 * if (limiter.isAllowed('login')) {
 *     // Fazer requisição
 * } else {
 *     // Mostrar erro ao usuário
 *     console.log(`Aguarde ${limiter.getWaitTime('login')}s`)
 * }
 */

class RateLimiter {
    /**
     * Cria novo Rate Limiter com configurações padrão
     * @param {number} defaultDelayMs - Atraso padrão entre requisições (ms)
     * @param {Object} customLimits - Limites customizados por endpoint
     */
    constructor(defaultDelayMs = 1000, customLimits = {}) {
        this.defaultDelayMs = defaultDelayMs;
        this.customLimits = customLimits;
        this.requestHistory = new Map(); // { "endpoint": [timestamp1, timestamp2, ...] }
        this.lastRequestTime = new Map(); // { "endpoint": timestamp }
    }

    /**
     * Obtém o atraso configurado para um endpoint específico
     * @param {string} endpoint - Nome do endpoint (ex: 'login', 'cadastro')
     * @returns {number} Atraso em ms
     */
    getDelayForEndpoint(endpoint) {
        return this.customLimits[endpoint] || this.defaultDelayMs;
    }

    /**
     * Verifica se uma requisição é permitida para o endpoint
     * @param {string} endpoint - Nome do endpoint
     * @returns {boolean} true se permitido, false se ainda em rate limit
     */
    isAllowed(endpoint) {
        const now = Date.now();
        const delayMs = this.getDelayForEndpoint(endpoint);
        const lastTime = this.lastRequestTime.get(endpoint) || 0;
        const timeSinceLastRequest = now - lastTime;

        if (timeSinceLastRequest >= delayMs) {
            this.recordRequest(endpoint, now);
            return true;
        }

        return false;
    }

    /**
     * Registra uma requisição para rastreamento
     * @param {string} endpoint - Nome do endpoint
     * @param {number} timestamp - Momento da requisição (ms)
     */
    recordRequest(endpoint, timestamp = Date.now()) {
        this.lastRequestTime.set(endpoint, timestamp);
        
        if (!this.requestHistory.has(endpoint)) {
            this.requestHistory.set(endpoint, []);
        }
        
        const history = this.requestHistory.get(endpoint);
        history.push(timestamp);

        // Manter apenas últimas 100 requisições por endpoint
        if (history.length > 100) {
            history.shift();
        }
    }

    /**
     * Retorna quanto tempo aguardar antes de próxima requisição (em segundos)
     * @param {string} endpoint - Nome do endpoint
     * @returns {number} Segundos a aguardar (0 se permitido)
     */
    getWaitTime(endpoint) {
        const delayMs = this.getDelayForEndpoint(endpoint);
        const lastTime = this.lastRequestTime.get(endpoint) || 0;
        const timeSinceLastRequest = Date.now() - lastTime;
        const waitMs = Math.max(0, delayMs - timeSinceLastRequest);
        
        return Math.ceil(waitMs / 1000);
    }

    /**
     * Retorna número de requisições feitas em uma janela de tempo
     * @param {string} endpoint - Nome do endpoint
     * @param {number} windowMs - Janela de tempo em ms (padrão: último minuto)
     * @returns {number} Número de requisições
     */
    getRequestCountInWindow(endpoint, windowMs = 60000) {
        const history = this.requestHistory.get(endpoint) || [];
        const cutoff = Date.now() - windowMs;
        
        return history.filter(time => time > cutoff).length;
    }

    /**
     * Limpa histórico de um endpoint específico (útil em logout)
     * @param {string} endpoint - Nome do endpoint a limpar
     */
    clearEndpoint(endpoint) {
        this.requestHistory.delete(endpoint);
        this.lastRequestTime.delete(endpoint);
    }

    /**
     * Limpa histórico de TODOS os endpoints
     */
    clearAll() {
        this.requestHistory.clear();
        this.lastRequestTime.clear();
    }

    /**
     * Retorna estatísticas de rate limiting
     * @returns {Object} Dicionário com estatísticas
     */
    getStats() {
        const stats = {};
        
        for (const [endpoint, history] of this.requestHistory.entries()) {
            const lastTime = this.lastRequestTime.get(endpoint) || 0;
            const waitTime = this.getWaitTime(endpoint);
            const requestsLastMinute = this.getRequestCountInWindow(endpoint, 60000);
            
            stats[endpoint] = {
                totalRequests: history.length,
                requestsLastMinute,
                secondsUntilNextAllowed: waitTime,
                lastRequestAge: Math.round((Date.now() - lastTime) / 1000) + 's'
            };
        }
        
        return stats;
    }
}

/**
 * Decorator para proteger uma função com rate limiting
 * Uso:
 * @RateLimited('login')
 * async function handleLogin() { ... }
 */
function RateLimited(endpoint, delayMs = 1000) {
    return function(target, propertyKey, descriptor) {
        const originalMethod = descriptor.value;

        descriptor.value = async function(...args) {
            if (!window.rateLimiter) {
                window.rateLimiter = new RateLimiter();
            }

            if (!window.rateLimiter.isAllowed(endpoint)) {
                const waitTime = window.rateLimiter.getWaitTime(endpoint);
                throw new Error(`Requisição bloqueada. Aguarde ${waitTime}s`);
            }

            return originalMethod.apply(this, args);
        };

        return descriptor;
    };
}

/**
 * Utilitário para integração com formulários HTML
 * Desabilita botão enquanto está em rate limit
 * 
 * Uso em HTML:
 * <button id="login-btn" data-rate-limit="login" data-delay="2000">Login</button>
 * 
 * Em JavaScript:
 * document.addEventListener('DOMContentLoaded', () => {
 *     RateLimitUI.initialize();
 * });
 */
const RateLimitUI = {
    limiter: null,
    updateInterval: null,

    /**
     * Inicializa proteção de rate limiting em elementos com data-rate-limit
     */
    initialize() {
        if (!this.limiter) {
            this.limiter = new RateLimiter();
            window.rateLimiter = this.limiter; // Expor globalmente
        }

        // Encontrar todos os botões com rate limit
        const elements = document.querySelectorAll('[data-rate-limit]');
        
        elements.forEach(element => {
            const endpoint = element.dataset.rateLimit;
            const delay = parseInt(element.dataset.delay) || 1000;

            if (delay !== this.limiter.getDelayForEndpoint(endpoint)) {
                this.limiter.customLimits[endpoint] = delay;
            }

            // Adicionar listener para clique
            element.addEventListener('click', (e) => {
                if (!this.limiter.isAllowed(endpoint)) {
                    e.preventDefault();
                    const waitTime = this.limiter.getWaitTime(endpoint);
                    
                    // Mostrar feedback
                    const originalText = element.textContent;
                    element.textContent = `Aguarde ${waitTime}s...`;
                    element.disabled = true;

                    setTimeout(() => {
                        element.textContent = originalText;
                        element.disabled = false;
                    }, waitTime * 1000);

                    return false;
                }
            });
        });

        // Atualizar UI periodicamente
        this.startUIUpdates();
    },

    /**
     * Inicia atualizações periódicas da UI
     */
    startUIUpdates() {
        this.updateInterval = setInterval(() => {
            const elements = document.querySelectorAll('[data-rate-limit][disabled]');
            
            elements.forEach(element => {
                const endpoint = element.dataset.rateLimit;
                const waitTime = this.limiter.getWaitTime(endpoint);

                if (waitTime <= 0) {
                    element.disabled = false;
                    const originalText = element.dataset.originalText || element.textContent;
                    element.textContent = originalText;
                } else {
                    element.textContent = `Aguarde ${waitTime}s...`;
                }
            });
        }, 100); // Atualizar a cada 100ms
    },

    /**
     * Para atualizações de UI
     */
    stopUIUpdates() {
        if (this.updateInterval) {
            clearInterval(this.updateInterval);
        }
    }
};

// Exportar para uso em outros módulos
if (typeof module !== 'undefined' && module.exports) {
    module.exports = { RateLimiter, RateLimited, RateLimitUI };
}
