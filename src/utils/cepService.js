/**
 * Serviço de CEP
 * Integração com ViaCEP para busca de endereços
 */

import { CONFIG } from '../config/constants.js';
import { validateCEP, formatCEP } from '../utils/validators.js';

class CepService {
  /**
   * Busca endereço por CEP usando ViaCEP
   */
  static async buscarPorCep(cep) {
    // Validar CEP
    if (!cep) {
      throw new Error('CEP é obrigatório.');
    }

    const cepLimpo = cep.replace(/\D/g, '');
    if (!validateCEP(cepLimpo)) {
      throw new Error('CEP inválido. Use o formato XXXXX-XXX ou XXXXXXXX.');
    }

    try {
      const response = await fetch(
        `${CONFIG.EXTERNAL_APIS.CEP_API}/${cepLimpo}/json/`
      );
      const data = await response.json();

      if (data.erro) {
        throw new Error('CEP não encontrado.');
      }

      return {
        cep: cepLimpo,
        endereco: data.logradouro,
        bairro: data.bairro,
        cidade: data.localidade,
        estado: data.uf,
        ibge: data.ibge,
        ddd: data.ddd,
        siafi: data.siafi
      };
    } catch (error) {
      console.error('Erro ao buscar CEP:', error);
      throw error;
    }
  }

  /**
   * Preenche formulário com dados do CEP
   */
  static preencherFormulario(cep, selectorMap = {}) {
    this.buscarPorCep(cep)
      .then(dados => {
        // Mapear seletores padrão
        const selectors = {
          endereco: selectorMap.endereco || '#regEndereco',
          bairro: selectorMap.bairro || '#regBairro',
          cidade: selectorMap.cidade || '#regCidade',
          estado: selectorMap.estado || '#regUf',
          ...selectorMap
        };

        // Preencher campos
        if (document.querySelector(selectors.endereco)) {
          document.querySelector(selectors.endereco).value =
            `${dados.endereco}, ${dados.bairro}`;
        }

        if (document.querySelector(selectors.cidade)) {
          document.querySelector(selectors.cidade).value = dados.cidade;
        }

        if (document.querySelector(selectors.estado)) {
          document.querySelector(selectors.estado).value = dados.estado;
        }
      })
      .catch(error => {
        console.error('Erro ao preencher formulário:', error);
        alert(error.message);
      });
  }

  /**
   * Formata CEP
   */
  static formatarCep(cep) {
    return formatCEP(cep);
  }
}

export { CepService };
