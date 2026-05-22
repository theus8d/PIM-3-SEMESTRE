/**
 * Frontend CSRF Token Manager
 * Gerencia obtenção e inclusão automática de tokens CSRF
 * NOVO FASE 2: Problema 4 - CSRF Protection
 * 
 * Uso:
 * await CSRFManager.initialize(authToken);
 * 
 * // Fazer requisição com CSRF automático
 * fetch('/api/v1/agendamentos', {
 *     method: 'POST',
 *     headers: CSRFManager.getHeaders(),
 *     body: JSON.stringify(data)
 * });
 */

class CSRFManager {
    static csrfToken = null;
    static accessToken = null;
    static tokenExpiresAt = null;

    /**
     * Inicializa o CSRF Manager com token de acesso
     * @param {string} accessToken - JWT access token para autenticação
     */
    static async initialize(accessToken) {
        if (!accessToken) {
            console.error('❌ Access token é obrigatório para inicializar CSRF Manager');
            return false;
        }

        this.accessToken = accessToken;
        return await this.refreshCSRFToken();
    }

    /**
     * Obtém novo token CSRF do servidor
     * @returns {boolean} true se bem-sucedido
     */
    static async refreshCSRFToken() {
        try {
            const response = await fetch('/api/v1/usuarios/csrf-token', {
                method: 'GET',
                headers: {
                    'Authorization': `Bearer ${this.accessToken}`,
                    'Content-Type': 'application/json'
                }
            });

            if (!response.ok) {
                console.error('❌ Erro ao obter token CSRF:', response.statusText);
                return false;
            }

            const data = await response.json();

            if (!data.csrfToken) {
                console.error('❌ Servidor não retornou CSRF token');
                return false;
            }

            this.csrfToken = data.csrfToken;
            this.tokenExpiresAt = Date.now() + (data.expiresIn * 1000);

            console.log('✅ Token CSRF obtido com sucesso (válido por ' + data.expiresIn + 's)');
            return true;

        } catch (error) {
            console.error('❌ Erro ao obter CSRF token:', error);
            return false;
        }
    }

    /**
     * Verifica se token CSRF atual ainda é válido
     * @returns {boolean} true se válido, false se expirado
     */
    static isTokenValid() {
        if (!this.csrfToken) return false;
        if (!this.tokenExpiresAt) return false;
        
        // Renovar se vai expirar em menos de 5 minutos
        const fiveMinutesMs = 5 * 60 * 1000;
        if (Date.now() + fiveMinutesMs > this.tokenExpiresAt) {
            console.log('⚠️  Token CSRF expirando em breve, renovando...');
            this.refreshCSRFToken();
        }

        return true;
    }

    /**
     * Obtém headers com CSRF token incluído
     * @param {Object} additionalHeaders - Headers adicionais para incluir
     * @returns {Object} Headers com CSRF token
     */
    static getHeaders(additionalHeaders = {}) {
        if (!this.isTokenValid()) {
            console.warn('⚠️  CSRF token não disponível');
        }

        return {
            'Content-Type': 'application/json',
            'Authorization': `Bearer ${this.accessToken}`,
            'X-CSRF-TOKEN': this.csrfToken || '',
            ...additionalHeaders
        };
    }

    /**
     * Faz requisição POST com CSRF automático
     * @param {string} url - URL da requisição
     * @param {Object} data - Dados para enviar
     * @returns {Promise} Response da requisição
     */
    static async post(url, data) {
        if (!this.isTokenValid()) {
            throw new Error('CSRF token não disponível');
        }

        return fetch(url, {
            method: 'POST',
            headers: this.getHeaders(),
            body: JSON.stringify(data)
        });
    }

    /**
     * Faz requisição PUT com CSRF automático
     * @param {string} url - URL da requisição
     * @param {Object} data - Dados para enviar
     * @returns {Promise} Response da requisição
     */
    static async put(url, data) {
        if (!this.isTokenValid()) {
            throw new Error('CSRF token não disponível');
        }

        return fetch(url, {
            method: 'PUT',
            headers: this.getHeaders(),
            body: JSON.stringify(data)
        });
    }

    /**
     * Faz requisição DELETE com CSRF automático
     * @param {string} url - URL da requisição
     * @returns {Promise} Response da requisição
     */
    static async delete(url) {
        if (!this.isTokenValid()) {
            throw new Error('CSRF token não disponível');
        }

        return fetch(url, {
            method: 'DELETE',
            headers: this.getHeaders()
        });
    }

    /**
     * Faz requisição PATCH com CSRF automático
     * @param {string} url - URL da requisição
     * @param {Object} data - Dados para enviar
     * @returns {Promise} Response da requisição
     */
    static async patch(url, data) {
        if (!this.isTokenValid()) {
            throw new Error('CSRF token não disponível');
        }

        return fetch(url, {
            method: 'PATCH',
            headers: this.getHeaders(),
            body: JSON.stringify(data)
        });
    }

    /**
     * Limpa token (útil no logout)
     */
    static clear() {
        this.csrfToken = null;
        this.accessToken = null;
        this.tokenExpiresAt = null;
        console.log('🔄 CSRF Manager limpado');
    }

    /**
     * Retorna status do CSRF Manager
     */
    static getStatus() {
        return {
            hasToken: !!this.csrfToken,
            hasAccessToken: !!this.accessToken,
            isValid: this.isTokenValid(),
            expiresIn: this.tokenExpiresAt ? Math.round((this.tokenExpiresAt - Date.now()) / 1000) : 0
        };
    }
}

// Expor globalmente
window.CSRFManager = CSRFManager;

// Exportar para uso em módulos
if (typeof module !== 'undefined' && module.exports) {
    module.exports = CSRFManager;
}
