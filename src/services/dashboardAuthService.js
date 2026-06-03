// Dashboard authentication service
import { apiClient } from './apiClient.js';

class DashboardAuthService {
  constructor() {
    this.TOKEN_KEY = 'petconexao_token';
  }

  getToken() {
    return sessionStorage.getItem(this.TOKEN_KEY);
  }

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
    } catch (e) {
      return null;
    }
  }

  async verify() {
    const token = this.getToken();

    if (!token) {
      alert('Acesso negado. Você precisa estar logado.');
      window.location.href = 'index.html';
      return false;
    }

    const payload = this.parseJWT(token);

    if (!payload || payload.role !== 'Admin') {
      alert('Acesso negado. Apenas administradores podem acessar.');
      window.location.href = 'index.html';
      return false;
    }

    // Mostrar nome do usuário
    const userNameEl = document.getElementById('userNameDisplay');
    if (userNameEl) {
      userNameEl.textContent = payload.name || 'Admin';
    }

    return true;
  }

  logout() {
    if (confirm('Tem certeza que deseja sair?')) {
      sessionStorage.removeItem(this.TOKEN_KEY);
      window.location.href = 'index.html';
    }
  }
}

export const dashboardAuthService = new DashboardAuthService();
