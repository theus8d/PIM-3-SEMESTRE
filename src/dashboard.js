// Dashboard initialization and main controller
import { dashboardAuthService } from './services/dashboardAuthService.js';
import { dashboardAnalyticsService } from './services/dashboardAnalyticsService.js';
import { dashboardCharts } from './modules/dashboardCharts.js';

class DashboardController {
  constructor() {
    this.lastRefresh = new Date();
    this.autoRefreshInterval = 5 * 60 * 1000; // 5 minutes
    this.timerInterval = 1000; // 1 second
  }

  async initialize() {
    // Verify authentication
    const isAuthenticated = await dashboardAuthService.verify();
    if (!isAuthenticated) return;

    // Load initial data
    await this.loadDashboard();

    // Set up auto-refresh
    setInterval(() => this.loadDashboard(), this.autoRefreshInterval);

    // Update timers
    setInterval(() => this.updateTimer(), this.timerInterval);

    // Setup event listeners
    this.setupEventListeners();
  }

  async loadDashboard() {
    dashboardAnalyticsService.showLoading(true);
    this.lastRefresh = new Date();

    try {
      const data = await dashboardAnalyticsService.loadDashboard();

      if (!data.dashboard) {
        dashboardAnalyticsService.showError('Erro ao carregar dados do dashboard');
        return;
      }

      // Update KPIs
      dashboardAnalyticsService.updateKPIs(data);

      // Render charts
      if (data.agendamentos) dashboardCharts.renderAgendamentosChart(data.agendamentos);
      if (data.cuidadores) dashboardCharts.renderCuidadoresChart(data.cuidadores);
      if (data.satisfacao) dashboardCharts.renderSatisfacaoChart(data.satisfacao);
      dashboardCharts.renderTendenciaChart(data.dashboard);

    } catch (error) {
      dashboardAnalyticsService.showError(`Erro: ${error.message}`);
    } finally {
      dashboardAnalyticsService.showLoading(false);
    }
  }

  updateTimer() {
    const agora = new Date();
    const segundos = Math.floor((agora - this.lastRefresh) / 1000);
    ['timer1', 'timer2', 'timer3', 'timer4'].forEach(id => {
      const el = document.getElementById(id);
      if (el) el.textContent = segundos;
    });
  }

  setupEventListeners() {
    const logoutBtn = document.getElementById('logoutBtn');
    if (logoutBtn) {
      logoutBtn.addEventListener('click', () => dashboardAuthService.logout());
    }

    const exportBtn = document.getElementById('exportBtn');
    if (exportBtn) {
      exportBtn.addEventListener('click', () => this.exportarRelatorio());
    }
  }

  exportarRelatorio() {
    alert('Funcionalidade de exportação em desenvolvimento.');
  }
}

// Initialize when DOM is ready
document.addEventListener('DOMContentLoaded', () => {
  const controller = new DashboardController();
  controller.initialize();

  // Export for onclick handlers
  window.logout = () => dashboardAuthService.logout();
  window.exportarRelatorio = () => controller.exportarRelatorio();
});
