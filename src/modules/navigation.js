/**
 * Módulo de Navegação
 * Gerencia navbar scroll, smooth scroll e active links
 */

class Navigation {
  /**
   * Inicializa navegação
   */
  static init() {
    this.setupNavbarScroll();
    this.setupSmoothScroll();
    this.setupActiveLinks();
  }

  /**
   * Configura efeito de scroll na navbar
   */
  static setupNavbarScroll() {
    const navbar = document.querySelector('.navbar');
    if (!navbar) return;

    window.addEventListener('scroll', () => {
      if (window.scrollY > 50) {
        navbar.style.background = 'rgba(255,255,255,0.98)';
        navbar.style.boxShadow = '0 2px 20px rgba(0,0,0,0.1)';
      } else {
        navbar.style.background = 'rgba(255,255,255,0.95)';
        navbar.style.boxShadow = 'none';
      }

      // Ativar link ativo
      this.updateActiveLink();
    });
  }

  /**
   * Configura smooth scroll para âncoras
   */
  static setupSmoothScroll() {
    document.querySelectorAll('a[href^="#"]').forEach(anchor => {
      anchor.addEventListener('click', (e) => {
        e.preventDefault();
        const target = document.querySelector(anchor.getAttribute('href'));
        if (target) {
          target.scrollIntoView({ behavior: 'smooth' });
        }
      });
    });
  }

  /**
   * Atualiza link ativo baseado em scroll
   */
  static updateActiveLink() {
    const sections = document.querySelectorAll('section');
    const navLinks = document.querySelectorAll('.nav-link');

    let current = '';
    sections.forEach(section => {
      const sectionTop = section.offsetTop - 100;
      if (window.scrollY >= sectionTop) {
        current = section.getAttribute('id');
      }
    });

    navLinks.forEach(link => {
      link.classList.remove('active');
      if (link.getAttribute('href') === `#${current}`) {
        link.classList.add('active');
      }
    });
  }

  /**
   * Setup para links ativos iniciais
   */
  static setupActiveLinks() {
    this.updateActiveLink();
  }
}

export { Navigation };
