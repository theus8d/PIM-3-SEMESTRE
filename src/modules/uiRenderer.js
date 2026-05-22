/**
 * Módulo de Renderização de UI
 * Gerencia renderização de cuidadores, depoimentos, perfis, etc
 */

import { CuidadoresService } from '../services/cuidadoresService.js';
import { Scheduling } from './scheduling.js';
import { AuthService } from '../services/authService.js';

class UIRenderer {
  /**
   * Renderiza lista de cuidadores
   */
  static renderizarCuidadores(cuidadores = []) {
    const container = document.getElementById('listaCuidadores');
    if (!container) return;

    if (cuidadores.length === 0) {
      container.innerHTML = `
        <div class="col-12 text-center">
          <div class="alert alert-info">Nenhum cuidador encontrado. Tente outra cidade ou filtros.</div>
        </div>
      `;
      return;
    }

    let html = '';
    cuidadores.forEach((cuidador, index) => {
      const estrelasHtml = this.renderizarEstrelas(cuidador.estrelas);

      html += `
        <div class="col-lg-4 col-md-6" data-aos="fade-up" data-aos-delay="${100 * (index + 1)}">
          <div class="sitter-card">
            <div class="sitter-img">
              <img src="${cuidador.img}?ixlib=rb-4.0.3&auto=format&fit=crop&w=500&q=80" 
                   alt="${cuidador.nome}" 
                   loading="lazy">
            </div>
            <div class="sitter-info">
              <h4>${this.escapeHtml(cuidador.nome)}</h4>
              <p class="location">
                <i class="fas fa-map-marker-alt"></i> ${this.escapeHtml(cuidador.cidade)}
              </p>
              <div class="rating">
                ${estrelasHtml} 
                <span>(${cuidador.avaliacoes} avaliações)</span>
              </div>
              <p class="price">R$ ${cuidador.preco} <small>/ noite</small></p>
              <a class="btn-profile" onclick="UIRenderer.abrirPerfilCuidador(${cuidador.id})">
                Ver perfil
              </a>
            </div>
          </div>
        </div>
      `;
    });

    container.innerHTML = html;
  }

  /**
   * Abre modal de perfil do cuidador
   */
  static abrirPerfilCuidador(cuidadorId) {
    CuidadoresService.obterPerfil(cuidadorId)
      .then(cuidador => {
        const estrelasHtml = this.renderizarEstrelas(cuidador.estrelas);
        const disponibilidadeHtml = this.renderizarDisponibilidade(
          cuidador.disponibilidade
        );

        // Verifica se usuário está logado
        const usuarioLogado = AuthService.getUser();
        const contatoHtml = usuarioLogado
          ? `
            <div class="mt-3">
              <a href="https://wa.me/${cuidador.whatsapp}" target="_blank" class="contact-btn">
                <i class="fab fa-whatsapp"></i> WhatsApp
              </a>
              <a href="tel:${cuidador.telefone}" class="contact-btn phone-btn">
                <i class="fas fa-phone"></i> Ligar
              </a>
            </div>
          `
          : `<div class="alert alert-info">Faça login para ver os contatos e agendar.</div>`;

        const perfilHtml = `
          <div class="row">
            <div class="col-md-4">
              <img src="${cuidador.img}?ixlib=rb-4.0.3&auto=format&fit=crop&w=500&q=80" 
                   class="img-fluid rounded" 
                   alt="${cuidador.nome}">
            </div>
            <div class="col-md-8">
              <h3>${this.escapeHtml(cuidador.nome)}</h3>
              <p><i class="fas fa-map-marker-alt text-primary"></i> ${this.escapeHtml(cuidador.cidade)}</p>
              <div class="mb-2">${estrelasHtml} (${cuidador.avaliacoes} avaliações)</div>
              <p><strong>Sobre:</strong> ${this.escapeHtml(cuidador.sobre)}</p>
              <p><strong>Preço:</strong> R$ ${cuidador.preco}/noite</p>
              ${contatoHtml}
              <hr>
              <h5>Disponibilidade</h5>
              ${disponibilidadeHtml}
              ${
                usuarioLogado
                  ? `<button class="btn btn-primary" onclick="Scheduling.abrirAgendamento(${cuidador.id})">Solicitar serviço</button>`
                  : ''
              }
            </div>
          </div>
        `;

        document.getElementById('perfilCuidadorBody').innerHTML = perfilHtml;
        const modal = new bootstrap.Modal(
          document.getElementById('perfilCuidadorModal')
        );
        modal.show();
      })
      .catch(error => {
        console.error('Erro ao abrir perfil:', error);
        alert('Erro ao carregar perfil do cuidador.');
      });
  }

  /**
   * Renderiza depoimentos
   */
  static renderizarDepoimentos() {
    const container = document.getElementById('listaDepoimentos');
    if (!container) return;

    const depoimentos = CuidadoresService.getDepoimentos();

    let html = '';
    depoimentos.forEach((depoimento, index) => {
      const estrelasHtml = this.renderizarEstrelas(depoimento.estrelas);

      html += `
        <div class="col-lg-4" data-aos="fade-up" data-aos-delay="${100 * (index + 1)}">
          <div class="testimonial-card">
            <div class="quote"><i class="fas fa-quote-right"></i></div>
            <p>"${this.escapeHtml(depoimento.texto)}"</p>
            <div class="testimonial-author">
              <img src="${depoimento.img}?ixlib=rb-4.0.3&auto=format&fit=crop&w=100&q=80" 
                   alt="${depoimento.nome}"
                   loading="lazy">
              <div class="author-info">
                <h6>${this.escapeHtml(depoimento.nome)}</h6>
                <div class="stars">${estrelasHtml}</div>
              </div>
            </div>
          </div>
        </div>
      `;
    });

    container.innerHTML = html;
  }

  /**
   * Renderiza ícones de estrelas
   */
  static renderizarEstrelas(rating) {
    const estrelasInt = Math.floor(rating);
    const meia = rating % 1 !== 0;
    let html = '';

    for (let i = 1; i <= 5; i++) {
      if (i <= estrelasInt) {
        html += '<i class="fas fa-star text-warning"></i>';
      } else if (meia && i === estrelasInt + 1) {
        html += '<i class="fas fa-star-half-alt text-warning"></i>';
      } else {
        html += '<i class="far fa-star text-warning"></i>';
      }
    }

    return html;
  }

  /**
   * Renderiza disponibilidade em lista
   */
  static renderizarDisponibilidade(datas = []) {
    if (!datas || datas.length === 0) {
      return '<p class="text-muted">Sem disponibilidade no momento.</p>';
    }

    let html = '<ul class="list-group mb-3">';
    datas.forEach(data => {
      const dataFormatada = new Date(data).toLocaleDateString('pt-BR');
      html += `<li class="list-group-item">${dataFormatada}</li>`;
    });
    html += '</ul>';

    return html;
  }

  /**
   * Abre post de blog
   */
  static abrirBlogPost(postId) {
    const posts = CuidadoresService.getBlogPosts();
    const post = posts[postId];

    if (post) {
      document.getElementById('blogModalTitle').innerText = post.titulo;
      document.getElementById('blogModalBody').innerHTML = post.conteudo;
      const modal = new bootstrap.Modal(
        document.getElementById('blogModal')
      );
      modal.show();
    }
  }

  /**
   * Renderiza modal de serviço
   */
  static abrirModalServico(tipo) {
    const servicos = {
      hospedagem: {
        titulo: 'Hospedagem',
        descricao: 'Seu pet fica na casa do cuidador, recebendo atenção e carinho enquanto você viaja ou trabalha. Inclui alimentação, passeios diários e muito amor.'
      },
      creche: {
        titulo: 'Creche',
        descricao: 'Cuidados durante o dia. Perfeito para quem trabalha fora e quer que o pet tenha companhia. Atividades recreativas e socialização.'
      },
      passeios: {
        titulo: 'Passeios',
        descricao: 'Caminhadas diárias para gastar energia e manter seu pet saudável e feliz. Passeios individuais ou em grupo, com supervisão.'
      }
    };

    const servico = servicos[tipo];
    if (servico) {
      document.getElementById('servicoModalTitle').innerText = servico.titulo;
      document.getElementById('servicoModalBody').innerHTML = `
        <p>${servico.descricao}</p>
        <p>Entre em contato com um cuidador para mais informações.</p>
      `;

      const modal = new bootstrap.Modal(
        document.getElementById('servicoModal')
      );
      modal.show();
    }
  }

  /**
   * Escapa caracteres HTML para prevenir XSS
   */
  static escapeHtml(text) {
    const map = {
      '&': '&amp;',
      '<': '&lt;',
      '>': '&gt;',
      '"': '&quot;',
      "'": '&#039;'
    };
    return text.replace(/[&<>"']/g, m => map[m]);
  }

  /**
   * Atualiza nome do usuário na navbar
   */
  static atualizarNavbarUsuario(usuario) {
    const btnLogin = document.querySelector('.btn-login');
    if (btnLogin && usuario) {
      btnLogin.innerHTML = `<i class="fas fa-user"></i> ${this.escapeHtml(usuario.nome)}`;
    }
  }
}

export { UIRenderer };
