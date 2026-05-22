/**
 * Serviço de Cuidadores
 * Gerencia listagem, busca e perfil de cuidadores
 */

import { apiClient } from './apiClient.js';
import { CONFIG } from '../config/constants.js';

// Dados mockados (em produção, viriam da API)
const CUIDADORES_MOCK = [
  {
    id: 1,
    nome: 'Bruno Meneguella',
    cidade: 'São Paulo, SP',
    img: './imagens cuidadores/Bruno Meneguella.png',
    avaliacoes: 48,
    estrelas: 4.5,
    preco: 50,
    telefone: '11999999999',
    whatsapp: '11988887777',
    sobre: 'Amante de animais há 10 anos, experiência com cães e gatos. Tenho casa com quintal e trabalho em casa.',
    disponibilidade: ['2026-03-10', '2026-03-11', '2026-03-12', '2026-03-15', '2026-03-16']
  },
  {
    id: 2,
    nome: 'Gustavo Felicio',
    cidade: 'Rio de Janeiro, RJ',
    img: './imagens cuidadores/Gustavo Felicio.png',
    avaliacoes: 73,
    estrelas: 5,
    preco: 60,
    telefone: '21988887777',
    whatsapp: '21999996666',
    sobre: 'Veterinária e apaixonada por pets. Ofereço cuidados especiais e acompanhamento.',
    disponibilidade: ['2026-03-10', '2026-03-13', '2026-03-14', '2026-03-17']
  },
  {
    id: 3,
    nome: 'Igor Castro',
    cidade: 'Belo Horizonte, MG',
    img: './imagens cuidadores/Igor Castro.png',
    avaliacoes: 27,
    estrelas: 4,
    preco: 45,
    telefone: '31977776666',
    whatsapp: '31988885555',
    sobre: 'Cuidador profissional, adoro passeios e atividades ao ar livre. Pets bem cuidados.',
    disponibilidade: ['2026-03-11', '2026-03-12', '2026-03-18', '2026-03-19']
  },
  {
    id: 4,
    nome: 'Matheus Gallego',
    cidade: 'Porto Alegre, RS',
    img: './imagens cuidadores/Matheus Gallego.png',
    avaliacoes: 62,
    estrelas: 4.8,
    preco: 55,
    telefone: '51966665555',
    whatsapp: '51977774444',
    sobre: 'Especialista em cães de porte pequeno. Casa adaptada com brinquedos e espaço seguro.',
    disponibilidade: ['2026-03-13', '2026-03-14', '2026-03-20', '2026-03-21']
  },
  {
    id: 5,
    nome: 'Pietro Selucio',
    cidade: 'Salvador, BA',
    img: './imagens cuidadores/Pietro Selucio.png',
    avaliacoes: 41,
    estrelas: 4.2,
    preco: 48,
    telefone: '71955554444',
    whatsapp: '71966663333',
    sobre: 'Experiência com animais resgatados. Amor incondicional e paciência infinita.',
    disponibilidade: ['2026-03-15', '2026-03-16', '2026-03-22', '2026-03-23']
  },
  {
    id: 7,
    nome: 'Yuri Galotto',
    cidade: 'Curitiba, PR',
    img: './imagens cuidadores/Yuri Galotto.png',
    avaliacoes: 35,
    estrelas: 4.3,
    preco: 52,
    telefone: '41933332222',
    whatsapp: '41944441111',
    sobre: 'Amante de passeios na natureza. Seu pet terá aventuras diárias comigo.',
    disponibilidade: ['2026-03-19', '2026-03-20', '2026-03-26', '2026-03-27']
  }
];

class CuidadoresService {
  /**
   * Obtém lista de todos os cuidadores
   */
  static async listar(filtros = {}) {
    try {
      // Usar mock enquanto API não está pronta
      let cuidadores = [...CUIDADORES_MOCK];

      // Filtrar por cidade se fornecido
      if (filtros.cidade) {
        const cidadeQuery = filtros.cidade.toLowerCase();
        cuidadores = cuidadores.filter(c =>
          c.cidade.toLowerCase().includes(cidadeQuery)
        );
      }

      // Filtrar por preço máximo
      if (filtros.precoMax) {
        cuidadores = cuidadores.filter(c => c.preco <= filtros.precoMax);
      }

      // Filtrar por avaliação mínima
      if (filtros.estrelaMin) {
        cuidadores = cuidadores.filter(c => c.estrelas >= filtros.estrelaMin);
      }

      return cuidadores;

      // Em produção:
      // const response = await apiClient.get(CONFIG.ENDPOINTS.CUIDADORES.LISTAR);
      // return response;
    } catch (error) {
      console.error('Erro ao listar cuidadores:', error);
      throw error;
    }
  }

  /**
   * Busca cuidadores por localização
   */
  static async buscarPorLocalizacao(cidade) {
    if (!cidade) {
      throw new Error('Cidade é obrigatória.');
    }

    return this.listar({ cidade });
  }

  /**
   * Obtém perfil completo de um cuidador
   */
  static async obterPerfil(cuidadorId) {
    if (!cuidadorId) {
      throw new Error('ID do cuidador é obrigatório.');
    }

    try {
      // Usar mock
      const cuidador = CUIDADORES_MOCK.find(c => c.id === parseInt(cuidadorId));
      if (!cuidador) {
        throw new Error('Cuidador não encontrado.');
      }
      return cuidador;

      // Em produção:
      // const response = await apiClient.get(
      //   CONFIG.ENDPOINTS.CUIDADORES.PERFIL.replace(':id', cuidadorId)
      // );
      // return response;
    } catch (error) {
      console.error('Erro ao obter perfil do cuidador:', error);
      throw error;
    }
  }

  /**
   * Obtém disponibilidade de um cuidador
   */
  static async obterDisponibilidade(cuidadorId) {
    if (!cuidadorId) {
      throw new Error('ID do cuidador é obrigatório.');
    }

    try {
      const cuidador = await this.obterPerfil(cuidadorId);
      return cuidador.disponibilidade || [];

      // Em produção:
      // const response = await apiClient.get(
      //   CONFIG.ENDPOINTS.CUIDADORES.DISPONIBILIDADE.replace(':id', cuidadorId)
      // );
      // return response.datas || [];
    } catch (error) {
      console.error('Erro ao obter disponibilidade:', error);
      throw error;
    }
  }

  /**
   * Busca cuidadores com múltiplos filtros
   */
  static async buscarComFiltros(filtros = {}) {
    return this.listar(filtros);
  }

  /**
   * Valida disponibilidade para uma data
   */
  static validarDisponibilidade(cuidador, data) {
    if (!cuidador || !cuidador.disponibilidade) {
      return false;
    }

    const dataSelecionada = new Date(data).toISOString().split('T')[0];
    return cuidador.disponibilidade.includes(dataSelecionada);
  }

  /**
   * Obtém lista de depoimentos (mockada)
   */
  static getDepoimentos() {
    return [
      {
        nome: 'Mariana Costa',
        img: 'https://images.unsplash.com/photo-1438761681033-6461ffad8d80',
        texto: 'Encontrei a cuidadora perfeita para meu cachorro. Ela mandava fotos todos os dias e meu pet ficou super feliz. Recomendo muito!',
        estrelas: 5
      },
      {
        nome: 'Rafael Mendes',
        img: 'https://images.unsplash.com/photo-1500648767791-00dcc994a43e',
        texto: 'Como cuidador, a plataforma me ajudou a organizar minha agenda e conseguir novos clientes. O sistema é muito intuitivo.',
        estrelas: 5
      },
      {
        nome: 'Juliana Lima',
        img: 'https://monterre.com.br/app/uploads/2018/07/223229-x-dicas-de-como-cuidar-de-cachorro-em-apartamento.jpg',
        texto: 'Precisei viajar de última hora e consegui uma hospedagem em menos de 2 horas. Atendimento excelente e preço justo!',
        estrelas: 4.5
      }
    ];
  }

  /**
   * Obtém posts de blog (mockada)
   */
  static getBlogPosts() {
    return {
      1: {
        titulo: '5 cuidados essenciais com cães no verão',
        conteudo: '<h6>1. Hidratação constante</h6><p>Certifique-se de que seu cão tenha sempre água fresca disponível. No verão, os cães podem desidratar rapidamente, então monitore o consumo de água.</p><h6>2. Evite passeios nas horas mais quentes</h6><p>Prefira caminhadas pela manhã cedo ou à noite, quando a temperatura estiver mais amena. As patas dos cães podem queimar no asfalto quente.</p><h6>3. Banho refrescante</h6><p>Dê banhos mornos para refrescar seu pet. Use produtos específicos para cães e seque bem para evitar infecções.</p><h6>4. Ambiente fresco</h6><p>Mantenha seu cão em locais frescos e sombreados. Ventiladores ou ar-condicionado podem ajudar, mas evite correntes de ar direto.</p><h6>5. Alimentação leve</h6><p>Opte por alimentos mais leves no verão. Frutas como melancia (sem sementes) podem ser uma opção refrescante, mas consulte seu veterinário primeiro.</p>'
      },
      2: {
        titulo: 'Como lidar com a ansiedade de separação',
        conteudo: '<h6>Entendendo o problema</h6><p>A ansiedade de separação é comum em cães e pode se manifestar através de latidos excessivos, destruição de objetos ou tentativas de fuga.</p><h6>Crie uma rotina</h6><p>Estabeleça horários fixos para alimentação, passeios e brincadeiras. A previsibilidade ajuda o cão a se sentir mais seguro.</p><h6>Despedidas discretas</h6><p>Evite fazer muita festa na hora de sair. Dê um brinquedo ou petisco especial para distrair o cão durante sua ausência.</p><h6>Exercícios e enriquecimento</h6><p>Cães cansados fisicamente e mentalmente tendem a ter menos ansiedade. Proporcione brincadeiras interativas e caminhadas longas.</p><h6>Consulte um profissional</h6><p>Se a ansiedade for grave, considere consultar um veterinário comportamentalista ou adestrador profissional.</p>'
      },
      3: {
        titulo: 'Alimentação natural x ração: o que escolher?',
        conteudo: '<h6>Alimentação natural</h6><p>Vantagens: Mais controle sobre ingredientes, pode ser mais fresca, adequada para restrições alimentares específicas.</p><p>Desvantagens: Requer mais tempo e conhecimento, risco de desequilíbrios nutricionais, pode ser mais cara.</p><h6>Ração comercial</h6><p>Vantagens: Balanceada nutricionalmente, conveniente, desenvolvida por especialistas, rica em nutrientes essenciais.</p><p>Desvantagens: Pode conter aditivos artificiais, menos controle sobre qualidade dos ingredientes.</p><h6>Fatores a considerar</h6><p>Idade, porte, condição de saúde e preferências do cão devem ser levados em conta. Consulte sempre um veterinário.</p><h6>Opção híbrida</h6><p>Muitos donos optam por uma combinação: ração como base, complementada com alimentos naturais frescos.</p><h6>Transição gradual</h6><p>Qualquer mudança na alimentação deve ser feita gradualmente para evitar problemas digestivos.</p>'
      }
    };
  }
}

export { CuidadoresService };
