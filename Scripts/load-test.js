import http from 'k6/http';
import { check, group, sleep } from 'k6';
import { Rate, Trend } from 'k6/metrics';

// Métricas customizadas
const errorRate = new Rate('errors');
const loginDuration = new Trend('login_duration');
const getCuidadoresDuration = new Trend('get_cuidadores_duration');
const createAgendamentoDuration = new Trend('create_agendamento_duration');

// Configuração de testes
export const options = {
  stages: [
    { duration: '30s', target: 20 },   // Ramp-up: 0 → 20 VUs em 30s
    { duration: '1m30s', target: 20 }, // Stay: 20 VUs
    { duration: '30s', target: 0 },    // Ramp-down: 20 → 0 VUs em 30s
  ],
  thresholds: {
    'http_req_duration': ['p(95)<500', 'p(99)<1000'], // 95% das requisições devem ser menores que 500ms
    'http_req_failed': ['rate<0.1'],                  // Taxa de erro < 10%
  },
  vus: 1,
  duration: '2m30s',
};

const BASE_URL = __ENV.BASE_URL || 'http://localhost:5000';
let authToken = '';

export default function () {
  // ==================== LOGIN ====================
  group('Autenticação', () => {
    const loginPayload = JSON.stringify({
      email: 'joao@test.com',
      senha: 'Senha@123',
    });

    const loginRes = http.post(`${BASE_URL}/api/v1/usuarios/login`, loginPayload, {
      headers: {
        'Content-Type': 'application/json',
      },
    });

    check(loginRes, {
      'login status é 200': (r) => r.status === 200,
      'login tem access token': (r) => r.json('accessToken') !== undefined,
    }) || errorRate.add(1);

    loginDuration.add(loginRes.timings.duration);
    authToken = loginRes.json('accessToken');
  });

  sleep(1);

  // ==================== LISTAR CUIDADORES (CACHED) ====================
  group('Listar Cuidadores', () => {
    const getCuidadoresRes = http.get(
      `${BASE_URL}/api/v1/cuidadores?pagina=1&tamanho=10`,
      {
        headers: {
          'Authorization': `Bearer ${authToken}`,
        },
      }
    );

    check(getCuidadoresRes, {
      'get cuidadores status é 200': (r) => r.status === 200,
      'get cuidadores retorna dados': (r) => r.json('dados') !== undefined,
    }) || errorRate.add(1);

    getCuidadoresDuration.add(getCuidadoresRes.timings.duration);
  });

  sleep(1);

  // ==================== CRIAR AGENDAMENTO ====================
  group('Criar Agendamento', () => {
    const futureDate = new Date();
    futureDate.setDate(futureDate.getDate() + 5);

    const agendamentoPayload = JSON.stringify({
      usuarioId: 1,
      cuidadorId: 1,
      data: futureDate.toISOString(),
      status: 'pendente',
    });

    const createAgendamentoRes = http.post(
      `${BASE_URL}/api/v1/agendamentos`,
      agendamentoPayload,
      {
        headers: {
          'Authorization': `Bearer ${authToken}`,
          'Content-Type': 'application/json',
        },
      }
    );

    check(createAgendamentoRes, {
      'create agendamento status é 201': (r) => r.status === 201,
      'create agendamento retorna ID': (r) => r.json('id') !== undefined,
    }) || errorRate.add(1);

    createAgendamentoDuration.add(createAgendamentoRes.timings.duration);
  });

  sleep(2);
}
