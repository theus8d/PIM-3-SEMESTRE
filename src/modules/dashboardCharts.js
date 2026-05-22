// Dashboard charts module
class DashboardCharts {
  constructor() {
    this.charts = {};
  }

  renderAgendamentosChart(data) {
    const ctx = document.getElementById('agendamentosChart');
    if (!ctx) return;

    if (this.charts.agendamentos) this.charts.agendamentos.destroy();

    this.charts.agendamentos = new Chart(ctx, {
      type: 'line',
      data: {
        labels: data.labels || ['Jan', 'Fev', 'Mar', 'Apr', 'Mai', 'Jun'],
        datasets: [{
          label: 'Agendamentos',
          data: data.data || [10, 20, 15, 30, 25, 35],
          borderColor: '#4158D0',
          backgroundColor: 'rgba(65, 88, 208, 0.1)',
          borderWidth: 2,
          tension: 0.4,
          fill: true,
          pointBackgroundColor: '#4158D0',
          pointBorderColor: '#fff',
          pointBorderWidth: 2,
          pointRadius: 5
        }]
      },
      options: this._getChartOptions()
    });
  }

  renderCuidadoresChart(data) {
    const ctx = document.getElementById('cuidadoresChart');
    if (!ctx) return;

    if (this.charts.cuidadores) this.charts.cuidadores.destroy();

    this.charts.cuidadores = new Chart(ctx, {
      type: 'bar',
      data: {
        labels: (data.labels || []).slice(0, 10),
        datasets: [{
          label: 'Avaliações',
          data: (data.data || []).slice(0, 10),
          backgroundColor: [
            '#4158D0', '#C850C0', '#FF6B6B', '#4ECDC4', '#45B7D1',
            '#FFA07A', '#98D8C8', '#F7DC6F', '#BB8FCE', '#85C1E2'
          ],
          borderRadius: 8
        }]
      },
      options: {
        indexAxis: 'y',
        responsive: true,
        plugins: { legend: { labels: { color: '#fff' } } },
        scales: {
          x: {
            ticks: { color: 'rgba(255,255,255,0.7)' },
            grid: { color: 'rgba(255,255,255,0.1)' }
          },
          y: {
            ticks: { color: 'rgba(255,255,255,0.7)' },
            grid: { display: false }
          }
        }
      }
    });
  }

  renderSatisfacaoChart(data) {
    const ctx = document.getElementById('satisfacaoChart');
    if (!ctx) return;

    if (this.charts.satisfacao) this.charts.satisfacao.destroy();

    this.charts.satisfacao = new Chart(ctx, {
      type: 'doughnut',
      data: {
        labels: ['Excelente', 'Bom', 'Regular', 'Ruim'],
        datasets: [{
          data: data.data || [60, 25, 10, 5],
          backgroundColor: ['#10b981', '#3B82F6', '#F59E0B', '#EF4444'],
          borderColor: 'transparent',
          borderWidth: 0
        }]
      },
      options: {
        responsive: true,
        plugins: {
          legend: {
            labels: { color: '#fff' },
            position: 'bottom'
          }
        }
      }
    });
  }

  renderTendenciaChart(data) {
    const ctx = document.getElementById('tendenciaChart');
    if (!ctx) return;

    if (this.charts.tendencia) this.charts.tendencia.destroy();

    this.charts.tendencia = new Chart(ctx, {
      type: 'area',
      data: {
        labels: ['Sem 1', 'Sem 2', 'Sem 3', 'Sem 4', 'Sem 5'],
        datasets: [{
          label: 'Novos Usuários',
          data: [30, 45, 60, 75, 90],
          borderColor: '#10b981',
          backgroundColor: 'rgba(16, 185, 129, 0.2)',
          borderWidth: 2,
          fill: true
        }]
      },
      options: this._getChartOptions()
    });
  }

  _getChartOptions() {
    return {
      responsive: true,
      plugins: {
        legend: { labels: { color: '#fff' } }
      },
      scales: {
        y: {
          ticks: { color: 'rgba(255,255,255,0.7)' },
          grid: { color: 'rgba(255,255,255,0.1)' }
        },
        x: {
          ticks: { color: 'rgba(255,255,255,0.7)' },
          grid: { color: 'rgba(255,255,255,0.1)' }
        }
      }
    };
  }
}

export const dashboardCharts = new DashboardCharts();
