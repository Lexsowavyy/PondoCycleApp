((w) => {
  'use strict';

  const PondoCycle = {
    init() {
      this.initTooltips();
      this.initPopovers();
      this.initAnimatedCounters();
      this.initScrollReveal();
      this.initFormEnhance();
      this.initToastDismiss();
      this.initSmoothScroll();
      if (typeof ApexCharts !== 'undefined') this.fixApexTheme();
    },

    initTooltips() {
      if (typeof bootstrap === 'undefined') return;
      document.querySelectorAll('[data-bs-toggle="tooltip"]').forEach(el => {
        new bootstrap.Tooltip(el);
      });
    },

    initPopovers() {
      if (typeof bootstrap === 'undefined') return;
      document.querySelectorAll('[data-bs-toggle="popover"]').forEach(el => {
        new bootstrap.Popover(el);
      });
    },

    initAnimatedCounters() {
      const observer = new IntersectionObserver((entries) => {
        entries.forEach(entry => {
          if (!entry.isIntersecting) return;
          const el = entry.target;
          const target = parseFloat(el.getAttribute('data-counter') || el.textContent.replace(/[^0-9.-]/g, ''));
          if (isNaN(target)) return;
          const duration = parseInt(el.getAttribute('data-duration')) || 800;
          const start = performance.now();
          const isPeso = el.textContent.includes('₱');
          const step = (ts) => {
            const p = Math.min((ts - start) / duration, 1);
            const ease = 1 - Math.pow(1 - p, 3);
            const val = ease * target;
            el.textContent = isPeso ? `₱${val.toFixed(2).replace(/\B(?=(\d{3})+(?!\d))/g, ',')}` : `${Math.round(val).toLocaleString()}`;
            if (p < 1) requestAnimationFrame(step);
          };
          requestAnimationFrame(step);
          observer.unobserve(el);
        });
      }, { threshold: 0.3 });
      document.querySelectorAll('[data-counter]').forEach(el => observer.observe(el));
    },

    initScrollReveal() {
      const observer = new IntersectionObserver((entries) => {
        entries.forEach(entry => {
          if (!entry.isIntersecting) return;
          entry.target.classList.add('revealed');
          observer.unobserve(entry.target);
        });
      }, { threshold: 0.08, rootMargin: '0px 0px -40px 0px' });
      document.querySelectorAll('.card-white, .card-dark, .card-mist, .stat-card').forEach(el => {
        if (!el.classList.contains('no-reveal')) {
          el.style.opacity = '0';
          el.style.transform = 'translateY(16px)';
          el.style.transition = 'opacity 0.45s ease-out, transform 0.45s ease-out';
          observer.observe(el);
        }
      });
      document.addEventListener('reveal-added', () => {
        document.querySelectorAll('.card-white, .card-dark, .card-mist, .stat-card').forEach(el => {
          if (!el.classList.contains('no-reveal') && !el.style.opacity) {
            el.style.opacity = '0';
            el.style.transform = 'translateY(16px)';
            el.style.transition = 'opacity 0.45s ease-out, transform 0.45s ease-out';
            observer.observe(el);
          }
        });
      });
    },

    initFormEnhance() {
      document.addEventListener('focusin', (e) => {
        const inp = e.target.closest('input, select, textarea');
        if (inp && inp.closest('.page-body, .slide-panel')) {
          inp.style.borderColor = 'var(--teal-current)';
          inp.style.boxShadow = '0 0 0 3px rgba(29,158,117,0.12)';
        }
      });
      document.addEventListener('focusout', (e) => {
        const inp = e.target.closest('input, select, textarea');
        if (inp) {
          inp.style.borderColor = 'var(--stone)';
          inp.style.boxShadow = 'none';
        }
      });
    },

    initButtonLoading() {
      // Disabled: conflicts with Blazor Server's DOM management
    },

    initToastDismiss() {
      const toasts = document.querySelectorAll('[data-auto-dismiss]');
      toasts.forEach(t => {
        const ms = parseInt(t.dataset.autoDismiss) || 4000;
        setTimeout(() => {
          t.style.transition = 'opacity 0.4s, transform 0.4s';
          t.style.opacity = '0';
          t.style.transform = 'translateY(-10px)';
          setTimeout(() => t.remove(), 400);
        }, ms);
      });
    },

    initSmoothScroll() {
      document.addEventListener('click', (e) => {
        const a = e.target.closest('a[href^="#"]');
        if (!a) return;
        e.preventDefault();
        const target = document.querySelector(a.getAttribute('href'));
        if (target) target.scrollIntoView({ behavior: 'smooth', block: 'start' });
      });
    },

    triggerClick(el) { if (el) el.click(); },
    readFileAsBase64(inputEl) {
      return new Promise((resolve, reject) => {
        const file = inputEl.files[0];
        if (!file) { resolve(''); return; }
        const reader = new FileReader();
        reader.onload = () => resolve(reader.result);
        reader.onerror = () => reject(reader.error);
        reader.readAsDataURL(file);
      });
    },

    fixApexTheme() {
      const style = document.createElement('style');
      style.textContent = `
        .apexcharts-tooltip { background: #fff !important; border: none !important; border-radius: 12px !important; box-shadow: 0 4px 16px rgba(4,52,44,0.12) !important; font-family: 'Poppins', sans-serif !important; }
        .apexcharts-tooltip-title { font-family: 'Poppins', sans-serif !important; font-weight: 600 !important; padding: 8px 12px !important; border-bottom: 1px solid #E1F5EE !important; }
        .apexcharts-xaxistooltip { border-radius: 8px !important; border: none !important; box-shadow: 0 2px 8px rgba(4,52,44,0.1) !important; font-family: 'Poppins', sans-serif !important; }
      `;
      document.head.appendChild(style);
    },

    notify(msg, type = 'success', duration = 3500) {
      const container = document.getElementById('toast-container') || (() => {
        const c = document.createElement('div');
        c.id = 'toast-container';
        c.style.cssText = 'position:fixed;top:20px;right:20px;z-index:9999;display:flex;flex-direction:column;gap:8px;max-width:360px';
        document.body.appendChild(c);
        return c;
      })();
      const colors = { success: 'var(--success-bg)', error: 'var(--error-bg)', warning: 'var(--warning-bg)', info: 'var(--teal-mist)' };
      const textColors = { success: 'var(--success-text)', error: 'var(--error-text)', warning: 'var(--warning-text)', info: 'var(--teal-deep)' };
      const icons = { success: 'check_circle', error: 'error', warning: 'warning', info: 'info' };
      const el = document.createElement('div');
      el.style.cssText = `background:${colors[type] || colors.info};color:${textColors[type] || textColors.info};border-radius:16px;padding:12px 16px;display:flex;align-items:center;gap:10px;box-shadow:0 4px 20px rgba(4,52,44,0.12);font-family:Poppins;font-size:0.8rem;font-weight:600;animation:slideInRight 0.3s ease-out`;
      el.innerHTML = `<span class="material-icons-outlined" style="font-size:1.2rem">${icons[type] || icons.info}</span><span style="flex:1">${msg}</span>`;
      container.appendChild(el);
      setTimeout(() => {
        el.style.transition = 'opacity 0.3s, transform 0.3s';
        el.style.opacity = '0';
        el.style.transform = 'translateX(40px)';
        setTimeout(() => el.remove(), 300);
      }, duration);
    }
  };

  w.PondoCycle = PondoCycle;
  if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', () => PondoCycle.init());
  } else {
    PondoCycle.init();
  }
})(window);
