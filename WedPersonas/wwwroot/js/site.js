(() => {
  'use strict';

  const reducedMotionQuery = window.matchMedia('(prefers-reduced-motion: reduce)');
  const prefersReducedMotion = () => reducedMotionQuery.matches;

  function clamp(value, min, max) {
    return Math.min(max, Math.max(min, value));
  }

  // Proyección exponencial estilo Apple (Designing Fluid Interfaces)
  function project(velocityPxPerSec, decelerationRate = 0.994) {
    return (velocityPxPerSec / 1000) * decelerationRate / (1 - decelerationRate);
  }

  // Resistencia progresiva en límites (rubber-banding)
  function rubberband(overshoot, dimension, constant = 0.55) {
    const sign = overshoot < 0 ? -1 : 1;
    const abs = Math.abs(overshoot);
    return sign * ((abs * dimension * constant) / (dimension + constant * abs));
  }

  // Motor de resorte interrumpible parametrizado por (dampingRatio, response)
  function createSpring(initialValue, onUpdate) {
    let value = initialValue;
    let velocity = 0;
    let target = initialValue;
    let dampingRatio = 1.0;
    let response = 0.35;
    let rafId = null;
    let lastTime = 0;
    let settleCallback = null;

    function stop() {
      if (rafId !== null) {
        cancelAnimationFrame(rafId);
        rafId = null;
      }
      settleCallback = null;
    }

    function step(now) {
      const elapsed = Math.min((now - lastTime) / 1000, 0.05);
      lastTime = now;

      const omega = (2 * Math.PI) / Math.max(response, 0.08);
      const stiffness = omega * omega;
      const damping = 2 * dampingRatio * omega;

      // Substeps cortos para estabilidad numérica independiente del refresh rate
      const substeps = Math.max(1, Math.ceil(elapsed / 0.008));
      const dt = elapsed / substeps;

      for (let i = 0; i < substeps; i++) {
        const displacement = value - target;
        const accel = -stiffness * displacement - damping * velocity;
        velocity += accel * dt;
        value += velocity * dt;
      }

      onUpdate(value, velocity);

      if (Math.abs(value - target) < 0.35 && Math.abs(velocity) < 4) {
        value = target;
        velocity = 0;
        rafId = null;
        onUpdate(value, 0);
        const cb = settleCallback;
        settleCallback = null;
        if (cb) cb();
        return;
      }

      rafId = requestAnimationFrame(step);
    }

    return {
      get value() { return value; },
      get velocity() { return velocity; },
      setImmediate(nextValue) {
        stop();
        value = nextValue;
        target = nextValue;
        velocity = 0;
        onUpdate(value, 0);
      },
      to(nextTarget, opts = {}) {
        target = nextTarget;
        if (typeof opts.velocity === 'number') {
          velocity = opts.velocity;
        }
        dampingRatio = opts.dampingRatio ?? 1.0;
        response = opts.response ?? 0.35;
        settleCallback = opts.onComplete ?? null;

        if (prefersReducedMotion()) {
          stop();
          value = target;
          velocity = 0;
          onUpdate(value, 0);
          if (opts.onComplete) opts.onComplete();
          return;
        }

        if (rafId === null) {
          lastTime = performance.now();
          rafId = requestAnimationFrame(step);
        }
      },
      stop
    };
  }

  // Respuesta instantánea en pointerdown para botones y enlaces interactivos
  function initPressFeedback() {
    const selector = '.apple-btn, .apple-nav-link, .apple-sheet-close';
    let activeEl = null;

    document.addEventListener('pointerdown', (e) => {
      if (e.button !== 0) return;
      const target = e.target.closest(selector);
      if (!target) return;
      activeEl = target;
      target.classList.add('is-pressed');
    });

    const release = () => {
      if (!activeEl) return;
      activeEl.classList.remove('is-pressed');
      activeEl = null;
    };

    window.addEventListener('pointerup', release, { passive: true });
    window.addEventListener('pointercancel', release, { passive: true });
  }

  // Borde suave en header sticky al hacer scroll
  function initScrollChrome() {
    const header = document.getElementById('appHeader');
    if (!header) return;

    const sync = () => {
      header.classList.toggle('is-scrolled', window.scrollY > 4);
    };
    sync();
    window.addEventListener('scroll', sync, { passive: true });
  }

  // Controlador de sheets fluidos con arrastre 1:1 e interrupción
  function createSheetController(backdrop) {
    const sheet = backdrop.querySelector('.apple-sheet');
    if (!sheet) return null;

    let isOpen = false;
    let isClosing = false;
    let lastFocused = null;
    let pointerState = null;

    const getClosedOffset = () => Math.max(sheet.offsetHeight + 48, 360);

    function renderFrame(y) {
      const maxY = getClosedOffset();
      const progress = clamp(1 - y / maxY, 0, 1);

      if (prefersReducedMotion()) {
        sheet.style.transform = 'translate3d(0, 0, 0)';
        sheet.style.opacity = String(progress);
      } else {
        const scale = 0.96 + 0.04 * progress;
        sheet.style.transform = `translate3d(0, ${y.toFixed(2)}px, 0) scale(${scale.toFixed(4)})`;
        sheet.style.opacity = String(clamp(progress * 1.15, 0, 1));
      }

      backdrop.style.backgroundColor = `rgba(0, 0, 0, ${(0.28 * progress).toFixed(3)})`;
    }

    const spring = createSpring(getClosedOffset(), renderFrame);

    function finishClose() {
      isOpen = false;
      isClosing = false;
      backdrop.classList.remove('is-open');
      backdrop.setAttribute('aria-hidden', 'true');
      document.body.classList.remove('sheet-open');
      if (lastFocused && typeof lastFocused.focus === 'function') {
        lastFocused.focus();
      }
      lastFocused = null;
    }

    function open(triggerEl) {
      if (!isOpen && !isClosing) {
        lastFocused = triggerEl || document.activeElement;
        const startY = prefersReducedMotion() ? 0 : getClosedOffset();
        spring.setImmediate(startY);
      }

      isOpen = true;
      isClosing = false;
      backdrop.classList.add('is-open');
      backdrop.setAttribute('aria-hidden', 'false');
      document.body.classList.add('sheet-open');

      if (triggerEl) {
        const triggerRect = triggerEl.getBoundingClientRect();
        const sheetRect = sheet.getBoundingClientRect();
        const originX = clamp(triggerRect.left + triggerRect.width / 2 - sheetRect.left, 0, sheetRect.width || 460);
        const originY = clamp(triggerRect.top + triggerRect.height / 2 - sheetRect.top, 0, sheetRect.height || 400);
        sheet.style.transformOrigin = `${Math.round(originX)}px ${Math.round(originY)}px`;
      } else {
        sheet.style.transformOrigin = 'center bottom';
      }

      if (prefersReducedMotion()) {
        sheet.style.transition = 'opacity 160ms ease';
        backdrop.style.transition = 'background-color 160ms ease';
        spring.setImmediate(0);
      } else {
        sheet.style.transition = '';
        backdrop.style.transition = '';
        spring.to(0, { dampingRatio: 1.0, response: 0.34 });
      }

      requestAnimationFrame(() => {
        const autoFocusEl = sheet.querySelector('[data-sheet-autofocus], input:not([type="hidden"]), button:not(.apple-sheet-close)');
        if (autoFocusEl) autoFocusEl.focus();
      });
    }

    function close(initialVelocity = 0) {
      if (!isOpen && !isClosing) return;
      isClosing = true;

      if (prefersReducedMotion()) {
        sheet.style.transition = 'opacity 140ms ease';
        backdrop.style.transition = 'background-color 140ms ease';
        spring.setImmediate(getClosedOffset());
        setTimeout(() => {
          if (isClosing) finishClose();
        }, 145);
        return;
      }

      spring.to(getClosedOffset(), {
        velocity: initialVelocity,
        dampingRatio: 1.0,
        response: 0.3,
        onComplete: finishClose
      });
    }

    // Arrastre 1:1 desde el grabber o header del sheet
    sheet.addEventListener('pointerdown', (e) => {
      if (prefersReducedMotion() || e.button !== 0) return;
      if (e.target.closest('button, a, input, select, textarea, label')) return;
      if (!e.target.closest('.apple-sheet-grabber-wrap, .apple-sheet-header')) return;

      // Interrumpe cualquier animación en curso y toma el valor actual en pantalla
      spring.stop();
      isClosing = false;
      sheet.setPointerCapture(e.pointerId);

      pointerState = {
        pointerId: e.pointerId,
        startClientY: e.clientY,
        baseOffsetY: spring.value,
        currentY: spring.value,
        dragging: false,
        history: [{ y: spring.value, t: performance.now() }]
      };
    });

    sheet.addEventListener('pointermove', (e) => {
      if (!pointerState || e.pointerId !== pointerState.pointerId) return;

      const deltaY = e.clientY - pointerState.startClientY;
      if (!pointerState.dragging && Math.abs(deltaY) < 6) return;
      pointerState.dragging = true;

      const rawY = pointerState.baseOffsetY + deltaY;
      const nextY = rawY < 0 ? rubberband(rawY, 260, 0.55) : rawY;
      pointerState.currentY = nextY;

      const now = performance.now();
      pointerState.history.push({ y: nextY, t: now });
      while (pointerState.history.length > 2 && now - pointerState.history[0].t > 100) {
        pointerState.history.shift();
      }

      renderFrame(nextY);
    });

    function endDrag(e) {
      if (!pointerState || e.pointerId !== pointerState.pointerId) return;
      const st = pointerState;
      pointerState = null;

      if (sheet.hasPointerCapture(e.pointerId)) {
        sheet.releasePointerCapture(e.pointerId);
      }

      if (!st.dragging) return;

      let velocityY = 0;
      if (st.history.length >= 2) {
        const first = st.history[0];
        const last = st.history[st.history.length - 1];
        const dt = (last.t - first.t) / 1000;
        if (dt > 0.005) {
          velocityY = clamp((last.y - first.y) / dt, -3000, 3000);
        }
      }

      // Decidir si cierra o vuelve según la proyección del momento
      const projectedY = st.currentY + project(velocityY, 0.994);
      const dismissThreshold = Math.min(150, sheet.offsetHeight * 0.35);

      spring.setImmediate(st.currentY);

      if (projectedY > dismissThreshold) {
        close(velocityY);
      } else {
        const hasFlick = Math.abs(velocityY) > 160;
        spring.to(0, {
          velocity: velocityY,
          dampingRatio: hasFlick ? 0.84 : 1.0,
          response: 0.32
        });
      }
    }

    sheet.addEventListener('pointerup', endDrag);
    sheet.addEventListener('pointercancel', endDrag);

    backdrop.addEventListener('pointerdown', (e) => {
      if (e.target === backdrop) {
        close();
      }
    });

    backdrop.querySelectorAll('[data-sheet-close]').forEach((btn) => {
      btn.addEventListener('click', () => close());
    });

    return { open, close, isOpen: () => isOpen };
  }

  function initSheets() {
    const controllers = new Map();

    document.querySelectorAll('.apple-sheet-backdrop[id]').forEach((backdrop) => {
      const ctrl = createSheetController(backdrop);
      if (ctrl) controllers.set(backdrop.id, ctrl);
    });

    document.querySelectorAll('[data-sheet-open]').forEach((trigger) => {
      trigger.addEventListener('click', () => {
        const targetId = trigger.getAttribute('data-sheet-open');
        const ctrl = controllers.get(targetId);
        if (ctrl) ctrl.open(trigger);
      });
    });

    document.addEventListener('keydown', (e) => {
      if (e.key !== 'Escape') return;
      controllers.forEach((ctrl) => {
        if (ctrl.isOpen()) ctrl.close();
      });
    });

    // Confirmación fluida de eliminación (reemplaza confirm() nativo)
    const confirmBackdrop = document.getElementById('modalConfirmDelete');
    const confirmCtrl = confirmBackdrop ? controllers.get('modalConfirmDelete') : null;
    const confirmNameEl = document.getElementById('deleteConfirmTargetName');
    const confirmSubmitBtn = document.getElementById('btnConfirmDeleteSubmit');
    let pendingDeleteForm = null;

    if (confirmCtrl && confirmSubmitBtn) {
      document.querySelectorAll('form[data-confirm-delete]').forEach((form) => {
        form.addEventListener('submit', (e) => {
          e.preventDefault();
          pendingDeleteForm = form;
          const personName = form.getAttribute('data-confirm-name') || 'este registro';
          if (confirmNameEl) {
            confirmNameEl.textContent = personName;
          }
          const triggerBtn = form.querySelector('button[type="submit"]');
          confirmCtrl.open(triggerBtn);
        });
      });

      confirmSubmitBtn.addEventListener('click', () => {
        if (!pendingDeleteForm) return;
        const formToSubmit = pendingDeleteForm;
        pendingDeleteForm = null;
        formToSubmit.submit();
      });
    }
  }

  document.addEventListener('DOMContentLoaded', () => {
    initPressFeedback();
    initScrollChrome();
    initSheets();
  });
})();
