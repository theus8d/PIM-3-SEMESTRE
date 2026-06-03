/**
 * Configurações globais da aplicação
 * Centraliza constantes, URLs da API e chaves externas
 */

const CONFIG = {
  // API Base URL
  API_BASE_URL: 'http://localhost:5000/api',
  API_VERSION: '/v1',

  // Endpoints principais
  ENDPOINTS: {
    AUTH: {
      LOGIN: '/usuarios/login',
      CADASTRO: '/usuarios/cadastro',
      VALIDAR_EMAIL: '/usuarios/validar-email',
      ESQUECI_SENHA: '/usuarios/esqueci-senha',
      RESET_SENHA: '/usuarios/reset-senha'
    },
    CUIDADORES: {
      LISTAR: '/cuidadores',
      BUSCAR: '/cuidadores/buscar',
      PERFIL: '/cuidadores/:id',
      DISPONIBILIDADE: '/cuidadores/:id/disponibilidade'
    },
    AGENDAMENTOS: {
      CRIAR: '/agendamentos',
      LISTAR: '/agendamentos',
      CANCELAR: '/agendamentos/:id/cancelar'
    }
  },

  // APIs externas
  EXTERNAL_APIS: {
    GOOGLE_MAPS_KEY: 'AIzaSyC4tIOf-WTlDHWrLDpBFN0BDIS6eUtOpiA',
    GEOCODE_API: 'https://maps.googleapis.com/maps/api/geocode/json',
    REVERSE_GEOCODE_API: 'https://api.bigdatacloud.net/data/reverse-geocode-client',
    IP_GEOLOCATION: 'https://ipapi.co/json/',
    CEP_API: 'https://viacep.com.br/ws'
  },

  // Validação
  VALIDATION: {
    PASSWORD_MIN_LENGTH: 8,
    PASSWORD_REGEX: /^(?=.*[0-9])(?=.*[!@#$%^&*])[a-zA-Z0-9!@#$%^&*]{8,}$/,
    EMAIL_REGEX: /^[^\s@]+@[^\s@]+\.[^\s@]+$/,
    CEP_REGEX: /^\d{8}$/,
    PHONE_REGEX: /^\d{10,11}$/
  },

  // Rate limiting
  RATE_LIMITING: {
    MAX_LOGIN_ATTEMPTS: 5,
    LOCKOUT_MINUTES: 30,
    TOKEN_EXPIRY_MINUTES: 60
  },

  // Storage keys
  STORAGE_KEYS: {
    TOKEN: 'token',
    USER: 'usuarioLogado',
    LOGIN_ATTEMPTS: 'tentativasLogin',
    TEMP_CADASTRO: 'tempCadastro'
  }
};

// Getters convenientes para endpoints completos
const API = {
  getUrl: (endpoint) => {
    return CONFIG.API_BASE_URL + CONFIG.API_VERSION + endpoint;
  },

  buildUrl: (path, params = {}) => {
    let url = path;
    Object.keys(params).forEach(key => {
      url = url.replace(`:${key}`, params[key]);
    });
    return CONFIG.API_BASE_URL + CONFIG.API_VERSION + url;
  }
};

export { CONFIG, API };
