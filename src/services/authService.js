/**
 * Serviço de Autenticação
 * Gerencia login, cadastro, validação de email, recuperação de senha
 */

import { apiClient } from './apiClient.js';
import { CONFIG } from '../config/constants.js';
import { validateEmail, validatePassword, validatePasswordMatch } from '../utils/validators.js';

class AuthService {
  /**
   * Realiza login do usuário
   */
  static async login(email, senha) {
    // Validação local
    if (!email || !senha) {
      throw new Error('Email e senha são obrigatórios.');
    }

    // Verificar bloqueio local
    const loginAttempts = this.getLoginAttempts();
    if (loginAttempts[email]?.bloqueadoAte) {
      const bloqueio = new Date(loginAttempts[email].bloqueadoAte);
      if (bloqueio > new Date()) {
        throw new Error('Conta bloqueada temporariamente. Tente mais tarde.');
      } else {
        delete loginAttempts[email];
        this.saveLoginAttempts(loginAttempts);
      }
    }

    try {
      const response = await apiClient.post(CONFIG.ENDPOINTS.AUTH.LOGIN, { email, senha });

      // Salvar token e dados do usuário
      apiClient.setToken(response.accessToken);
      apiClient.setUser(response.usuario);

      // Limpar tentativas de login
      delete loginAttempts[email];
      this.saveLoginAttempts(loginAttempts);

      return response;
    } catch (error) {
      // Incrementar tentativas falhadas
      if (!loginAttempts[email]) {
        loginAttempts[email] = { tentativas: 1 };
      } else {
        loginAttempts[email].tentativas++;
      }

      // Bloquear após 5 tentativas
      if (loginAttempts[email].tentativas >= CONFIG.RATE_LIMITING.MAX_LOGIN_ATTEMPTS) {
        const bloqueio = new Date();
        bloqueio.setMinutes(bloqueio.getMinutes() + CONFIG.RATE_LIMITING.LOCKOUT_MINUTES);
        loginAttempts[email].bloqueadoAte = bloqueio;
        this.saveLoginAttempts(loginAttempts);
        throw new Error(`Muitas tentativas falhas. Conta bloqueada por ${CONFIG.RATE_LIMITING.LOCKOUT_MINUTES} minutos.`);
      }

      this.saveLoginAttempts(loginAttempts);
      throw error;
    }
  }

  /**
   * Realiza cadastro de novo usuário
   */
  static async cadastro(nome, email, senha) {
    // Validações
    if (!nome || !email || !senha) {
      throw new Error('Nome, email e senha são obrigatórios.');
    }

    if (!validateEmail(email)) {
      throw new Error('Email inválido.');
    }

    if (!validatePassword(senha)) {
      throw new Error(`Senha deve ter mínimo ${CONFIG.VALIDATION.PASSWORD_MIN_LENGTH} caracteres, 1 número e 1 caractere especial.`);
    }

    try {
      const response = await apiClient.post(CONFIG.ENDPOINTS.AUTH.CADASTRO, {
        nome,
        email,
        senha
      });

      return response;
    } catch (error) {
      throw error;
    }
  }

  /**
   * Valida email com código enviado
   */
  static async validarEmail(email, codigo) {
    if (!email || !codigo) {
      throw new Error('Email e código são obrigatórios.');
    }

    try {
      const response = await apiClient.post(CONFIG.ENDPOINTS.AUTH.VALIDAR_EMAIL, {
        email,
        codigo
      });

      localStorage.removeItem(CONFIG.STORAGE_KEYS.TEMP_CADASTRO);
      return response;
    } catch (error) {
      throw error;
    }
  }

  /**
   * Inicia processo de recuperação de senha
   */
  static async esqueciSenha(email) {
    if (!email) {
      throw new Error('Email é obrigatório.');
    }

    if (!validateEmail(email)) {
      throw new Error('Email inválido.');
    }

    try {
      const response = await apiClient.post(CONFIG.ENDPOINTS.AUTH.ESQUECI_SENHA, {
        email
      });

      return response;
    } catch (error) {
      throw error;
    }
  }

  /**
   * Reseta senha com token
   */
  static async resetSenha(token, novaSenha, confirmaSenha) {
    if (!token || !novaSenha || !confirmaSenha) {
      throw new Error('Todos os campos são obrigatórios.');
    }

    if (!validatePasswordMatch(novaSenha, confirmaSenha)) {
      throw new Error('As senhas não conferem.');
    }

    if (!validatePassword(novaSenha)) {
      throw new Error(`Senha deve ter mínimo ${CONFIG.VALIDATION.PASSWORD_MIN_LENGTH} caracteres, 1 número e 1 caractere especial.`);
    }

    try {
      const response = await apiClient.post(CONFIG.ENDPOINTS.AUTH.RESET_SENHA, {
        token,
        novaSenha
      });

      return response;
    } catch (error) {
      throw error;
    }
  }

  /**
   * Realiza logout
   */
  static logout() {
    apiClient.clearAuth();
    window.location.reload();
  }

  /**
   * Verifica se usuário está autenticado
   */
  static isAuthenticated() {
    const token = apiClient.getToken();
    if (!token) return false;
    return !apiClient.isTokenExpired(token);
  }

  /**
   * Obtém usuário logado
   */
  static getUser() {
    return apiClient.getUser();
  }

  /**
   * Obtém tentativas de login do localStorage
   */
  static getLoginAttempts() {
    const attempts = localStorage.getItem(CONFIG.STORAGE_KEYS.LOGIN_ATTEMPTS);
    return attempts ? JSON.parse(attempts) : {};
  }

  /**
   * Salva tentativas de login no localStorage
   */
  static saveLoginAttempts(attempts) {
    localStorage.setItem(CONFIG.STORAGE_KEYS.LOGIN_ATTEMPTS, JSON.stringify(attempts));
  }

  /**
   * Reseta bloqueio de login (função admin)
   */
  static resetarBloqueioAdmin(email = null) {
    const attempts = this.getLoginAttempts();
    if (email) {
      delete attempts[email];
    } else {
      localStorage.removeItem(CONFIG.STORAGE_KEYS.LOGIN_ATTEMPTS);
    }
    this.saveLoginAttempts(attempts);
    console.log('✅ Bloqueio removido com sucesso!');
  }
}

export { AuthService };
