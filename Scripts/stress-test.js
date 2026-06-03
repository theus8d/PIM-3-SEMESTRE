import http from 'k6/http';
import { check, group, sleep } from 'k6';
import { Rate, Counter } from 'k6/metrics';

const errorRate = new Rate('errors');
const successCount = new Counter('successes');

export const options = {
  stages: [
    { duration: '2m', target: 100 },  // Ramp-up: 0 → 100 VUs em 2 minutos
    { duration: '5m', target: 100 },  // Stay: 100 VUs constante
    { duration: '2m', target: 200 },  // Spike: 100 → 200 VUs
    { duration: '5m', target: 200 },  // Stay: 200 VUs
    { duration: '2m', target: 0 },    // Ramp-down: 200 → 0 VUs
  ],
  thresholds: {
    'http_req_duration': ['p(90)<1000', 'p(95)<2000'],
    'http_req_failed': ['rate<0.2'],
  },
};

const BASE_URL = __ENV.BASE_URL || 'http://localhost:5000';

export default function () {
  group('Performance Baseline', () => {
    // Test 1: Listar cuidadores com paginação
    const cuidRes = http.get(`${BASE_URL}/api/v1/cuidadores?pagina=1&tamanho=50`);
    check(cuidRes, {
      'status 200': (r) => r.status === 200,
      'response time < 1s': (r) => r.timings.duration < 1000,
    }) || errorRate.add(1);
    successCount.add(cuidRes.status === 200 ? 1 : 0);

    sleep(0.5);

    // Test 2: Pesquisar cuidador por cidade
    const searchRes = http.get(`${BASE_URL}/api/v1/cuidadores/cidade/São Paulo`);
    check(searchRes, {
      'status 200': (r) => r.status === 200,
    }) || errorRate.add(1);
    successCount.add(searchRes.status === 200 ? 1 : 0);

    sleep(0.5);

    // Test 3: Obter health check
    const healthRes = http.get(`${BASE_URL}/api/health`);
    check(healthRes, {
      'status 200': (r) => r.status === 200,
      'tem status': (r) => r.json('status') !== undefined,
    }) || errorRate.add(1);
    successCount.add(healthRes.status === 200 ? 1 : 0);
  });

  sleep(1);
}
