/**
 * API Client centralizado
 * Gerencia todas as requisições HTTP com autenticação, erro handling e logging
 */

import { CONFIG, API } from '../config/constants.js';

class ApiClient {
  constructor() {
    this.baseUrl = CONFIG.API_BASE_URL + CONFIG.API_VERSION;
    this.defaultHeaders = {
      'Content-Type': 'application/json'
    };
  }

  /**
   * Obtém o token do localStorage
   */
  getToken() {
    return localStorage.getItem(CONFIG.STORAGE_KEYS.TOKEN);
  }

  /**
   * Adiciona headers de autenticação à requisição
   */
  getAuthHeaders() {
    const token = this.getToken();
    if (!token) return this.defaultHeaders;

    return {
      ...this.defaultHeaders,
      'Authorization': `Bearer ${token}`
    };
  }

  /**
   * Valida se o token está expirado
   */
  isTokenExpired(token) {
    try {
      const payload = this.parseJWT(token);
      if (!payload || !payload.exp) return true;
      return Date.now() >= payload.exp * 1000;
    } catch (error) {
      console.error('Erro ao validar token:', error);
      return true;
    }
  }

  /**
   * Decodifica JWT e retorna payload
   */
  parseJWT(token) {
    try {
      const base64Url = token.split('.')[1];
      const base64 = base64Url.replace(/-/g, '+').replace(/_/g, '/');
      const jsonPayload = decodeURIComponent(
        atob(base64)
          .split('')
          .map(c => '%' + ('00' + c.charCodeAt(0).toString(16)).slice(-2))
          .join('')
      );
      return JSON.parse(jsonPayload);
    } catch (error) {
      console.error('Erro ao fazer parse do JWT:', error);
      return null;
    }
  }

  /**
   * Realiza requisição GET
   */
  async get(endpoint, options = {}) {
    return this.request(endpoint, {
      method: 'GET',
      ...options
    });
  }

  /**
   * Realiza requisição POST
   */
  async post(endpoint, data = {}, options = {}) {
    return this.request(endpoint, {
      method: 'POST',
      body: JSON.stringify(data),
      ...options
    });
  }

  /**
   * Realiza requisição PUT
   */
  async put(endpoint, data = {}, options = {}) {
    return this.request(endpoint, {
      method: 'PUT',
      body: JSON.stringify(data),
      ...options
    });
  }

  /**
   * Realiza requisição DELETE
   */
  async delete(endpoint, options = {}) {
    return this.request(endpoint, {
      method: 'DELETE',
      ...options
    });
  }

  /**
   * Requisição genérica com validação de token e error handling
   */
  async request(endpoint, config = {}) {
    const token = this.getToken();

    // Validar expiração do token
    if (token && this.isTokenExpired(token)) {
      this.clearAuth();
      alert('Sessão expirada. Faça login novamente.');
      window.location.reload();
      throw new Error('Token expirado');
    }

    const url = `${this.baseUrl}${endpoint}`;
    const headers = {
      ...this.getAuthHeaders(),
      ...config.headers
    };

    const fetchConfig = {
      ...config,
      headers
    };

    try {
      const response = await fetch(url, fetchConfig);
      const data = await response.json();

      if (!response.ok) {
        this.handleError(response.status, data);
        throw new ApiError(data.message || data.mensagem || 'Erro na requisição', response.status, data);
      }

      return data;
    } catch (error) {
      console.error(`Erro ao chamar ${endpoint}:`, error);
      throw error;
    }
  }

  /**
   * Trata erros HTTP
   */
  handleError(status, data) {
    switch (status) {
      case 401:
        this.clearAuth();
        console.error('Não autorizado. Faça login novamente.');
        break;
      case 403:
        console.error('Acesso proibido.');
        break;
      case 404:
        console.error('Recurso não encontrado.');
        break;
      case 429:
        console.error('Muitas requisições. Tente novamente mais tarde.');
        break;
      case 500:
        console.error('Erro no servidor. Tente novamente mais tarde.');
        break;
      default:
        console.error('Erro desconhecido:', data);
    }
  }

  /**
   * Limpa dados de autenticação
   */
  clearAuth() {
    localStorage.removeItem(CONFIG.STORAGE_KEYS.TOKEN);
    localStorage.removeItem(CONFIG.STORAGE_KEYS.USER);
  }

  /**
   * Define token (após login bem-sucedido)
   */
  setToken(token) {
    localStorage.setItem(CONFIG.STORAGE_KEYS.TOKEN, token);
  }

  /**
   * Obtém usuário logado
   */
  getUser() {
    const userStr = localStorage.getItem(CONFIG.STORAGE_KEYS.USER);
    return userStr ? JSON.parse(userStr) : null;
  }

  /**
   * Define usuário logado
   */
  setUser(user) {
    localStorage.setItem(CONFIG.STORAGE_KEYS.USER, JSON.stringify(user));
  }
}

/**
 * Classe customizada de erro da API
 */
class ApiError extends Error {
  constructor(message, status, data) {
    super(message);
    this.name = 'ApiError';
    this.status = status;
    this.data = data;
  }
}

// Exportar instância singleton
const apiClient = new ApiClient();
export { apiClient, ApiError };
