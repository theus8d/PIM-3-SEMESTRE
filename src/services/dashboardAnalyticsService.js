// Dashboard analytics service
import { apiClient } from './apiClient.js';

class DashboardAnalyticsService {
  async loadDashboard() {
    const [dashboard, agendamentos, cuidadores, satisfacao] = await Promise.all([
      apiClient.apiCall('/analytics/dashboard'),
      apiClient.apiCall('/analytics/agendamentos-por-mes'),
      apiClient.apiCall('/analytics/cuidadores-top-avaliados'),
      apiClient.apiCall('/analytics/satisfacao-media')
    ]);

    return { dashboard, agendamentos, cuidadores, satisfacao };
  }

  updateKPIs(data) {
    if (!data.dashboard) return;

    const elements = {
      totalUsuarios: data.dashboard.totalUsuarios || 0,
      totalCuidadores: data.dashboard.totalCuidadores || 0,
      agendamentosAtivos: data.dashboard.agendamentosAtivos || 0,
      satisfacaoMedia: (data.dashboard.satisfacaoMedia || 0).toFixed(1)
    };

    for (const [id, value] of Object.entries(elements)) {
      const el = document.getElementById(id);
      if (el) el.textContent = value;
    }
  }

  showLoading(show = true) {
    const loadingDiv = document.getElementById('loadingDiv');
    if (loadingDiv) {
      loadingDiv.style.display = show ? 'block' : 'none';
    }
  }

  showError(message) {
    const errorDiv = document.getElementById('errorDiv');
    if (errorDiv) {
      errorDiv.textContent = message;
      errorDiv.style.display = 'block';
      setTimeout(() => { errorDiv.style.display = 'none'; }, 5000);
    }
  }
}

export const dashboardAnalyticsService = new DashboardAnalyticsService();
