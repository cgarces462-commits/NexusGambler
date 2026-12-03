/* === NEXUSGAMBLER HYPER-GLITCH, TRANSITION & AUDIO ENGINE === */
(() => {
  // 1. TRANSICIÓN DE PÁGINA CON CARD GLITCH DESLIZANTE
  const overlay = document.getElementById('glitch-transition-overlay');
  const navKey = 'nexusGlitchNav';

  if (overlay) {
    if (sessionStorage.getItem(navKey) === '1') {
      sessionStorage.removeItem(navKey);
      overlay.classList.add('is-leaving');
      setTimeout(() => overlay.classList.remove('is-leaving'), 460);
    }

    window.addEventListener('pageshow', (e) => {
      if (e.persisted) {
        overlay.classList.remove('is-entering', 'is-leaving');
      }
    });

    document.addEventListener('click', (e) => {
      const link = e.target.closest('a');
      if (!link) return;
      const href = link.getAttribute('href');
      if (!href || href.startsWith('#') || href.startsWith('javascript:') || href.startsWith('mailto:')) return;
      if (link.target === '_blank' || link.hasAttribute('download')) return;
      if (e.metaKey || e.ctrlKey || e.shiftKey || e.altKey) return;

      const url = new URL(link.href, window.location.origin);
      if (url.origin !== window.location.origin) return;

      e.preventDefault();
      sessionStorage.setItem(navKey, '1');
      if (window.nexusAudio) window.nexusAudio.playGlitch();
      overlay.classList.remove('is-leaving');
      overlay.classList.add('is-entering');
      setTimeout(() => {
        window.location.href = link.href;
      }, 390);
    });
  }

  // 2. MOTOR DE AUDIO SINTETIZADO (WEB AUDIO API)
  const audioState = {
    ctx: null,
    muted: localStorage.getItem('nexusMuted') === '1'
  };

  function ensureCtx() {
    if (audioState.muted) return null;
    if (!audioState.ctx) {
      const AC = window.AudioContext || window.webkitAudioContext;
      if (AC) audioState.ctx = new AC();
    }
    if (audioState.ctx && audioState.ctx.state === 'suspended') {
      audioState.ctx.resume().catch(() => {});
    }
    return audioState.ctx;
  }

  function tone(freq, dur, type = 'sine', gainVal = 0.08, slideTo = null) {
    const ctx = ensureCtx();
    if (!ctx) return;
    const osc = ctx.createOscillator();
    const g = ctx.createGain();
    osc.type = type;
    osc.frequency.setValueAtTime(freq, ctx.currentTime);
    if (slideTo) {
      osc.frequency.exponentialRampToValueAtTime(slideTo, ctx.currentTime + dur);
    }
    g.gain.setValueAtTime(gainVal, ctx.currentTime);
    g.gain.exponentialRampToValueAtTime(0.001, ctx.currentTime + dur);
    osc.connect(g);
    g.connect(ctx.destination);
    osc.start();
    osc.stop(ctx.currentTime + dur);
  }

  window.nexusAudio = {
    isMuted: () => audioState.muted,
    toggleMute: () => {
      audioState.muted = !audioState.muted;
      localStorage.setItem('nexusMuted', audioState.muted ? '1' : '0');
      return audioState.muted;
    },
    playGlitch: () => {
      tone(220, 0.08, 'sawtooth', 0.05, 880);
      setTimeout(() => tone(640, 0.09, 'square', 0.04, 160), 60);
    },
    playTick: () => tone(920, 0.035, 'triangle', 0.04, 600),
    playPin: (pitch = 880) => tone(pitch, 0.09, 'square', 0.07, pitch * 1.15),
    playPum: () => tone(130, 0.28, 'sawtooth', 0.14, 42),
    playWin: () => {
      [523.25, 659.25, 783.99, 1046.5].forEach((f, i) => {
        setTimeout(() => tone(f, 0.16, 'triangle', 0.09), i * 85);
      });
    },
    playLose: () => {
      tone(260, 0.18, 'sawtooth', 0.08, 120);
      setTimeout(() => tone(150, 0.25, 'sawtooth', 0.08, 75), 140);
    }
  };

  const muteBtn = document.getElementById('nexus-mute-btn');
  if (muteBtn) {
    const syncLabel = () => {
      muteBtn.textContent = audioState.muted ? 'Audio: OFF' : 'Audio: ON';
    };
    syncLabel();
    muteBtn.addEventListener('click', () => {
      window.nexusAudio.toggleMute();
      syncLabel();
    });
  }

  // 3. PARTÍCULAS NEÓN AMBIENTALES + BURST GLITCH
  const canvas = document.getElementById('nexus-particles-canvas');
  const burstParticles = [];
  if (canvas) {
    const ctx = canvas.getContext('2d');
    const resize = () => {
      canvas.width = window.innerWidth;
      canvas.height = window.innerHeight;
    };
    resize();
    window.addEventListener('resize', resize);

    const colors = ['#00f3ff', '#ff007f', '#b026ff', '#00ff9d'];
    const motes = Array.from({ length: 34 }, () => ({
      x: Math.random() * window.innerWidth,
      y: Math.random() * window.innerHeight,
      vx: (Math.random() - 0.5) * 0.45,
      vy: -0.25 - Math.random() * 0.45,
      r: 1.2 + Math.random() * 2.2,
      c: colors[Math.floor(Math.random() * colors.length)]
    }));

    function loop() {
      ctx.clearRect(0, 0, canvas.width, canvas.height);
      for (const m of motes) {
        m.x += m.vx;
        m.y += m.vy;
        if (m.y < -10) { m.y = canvas.height + 10; m.x = Math.random() * canvas.width; }
        if (m.x < -10) m.x = canvas.width + 10;
        if (m.x > canvas.width + 10) m.x = -10;
        ctx.fillStyle = m.c;
        ctx.globalAlpha = 0.45;
        ctx.beginPath();
        ctx.arc(m.x, m.y, m.r, 0, Math.PI * 2);
        ctx.fill();
      }

      for (let i = burstParticles.length - 1; i >= 0; i--) {
        const p = burstParticles[i];
        p.x += p.vx;
        p.y += p.vy;
        p.vy += 0.14;
        p.life -= 0.022;
        if (p.life <= 0) {
          burstParticles.splice(i, 1);
          continue;
        }
        ctx.globalAlpha = p.life;
        ctx.fillStyle = p.c;
        ctx.fillRect(p.x, p.y, p.size, p.size);
      }
      ctx.globalAlpha = 1;
      requestAnimationFrame(loop);
    }
    requestAnimationFrame(loop);
  }

  window.nexusGlitch = {
    triggerBurst: () => {
      document.body.classList.remove('screen-glitch-burst');
      void document.body.offsetWidth;
      document.body.classList.add('screen-glitch-burst');
      setTimeout(() => document.body.classList.remove('screen-glitch-burst'), 360);
    },
    spawnBurst: (x = window.innerWidth / 2, y = window.innerHeight / 2, count = 28) => {
      const cols = ['#00f3ff', '#ff007f', '#ffd700', '#00ff9d'];
      for (let i = 0; i < count; i++) {
        const ang = Math.random() * Math.PI * 2;
        const spd = 2 + Math.random() * 7;
        burstParticles.push({
          x, y,
          vx: Math.cos(ang) * spd,
          vy: Math.sin(ang) * spd - 2,
          size: 3 + Math.random() * 4,
          c: cols[i % cols.length],
          life: 1
        });
      }
    }
  };

  // 4. CONEXIÓN UNIFICADA DE JUEGOS ARCADE A BASE DE DATOS
  window.nexusArcade = {
    async registrarJugada({ juegoId, montoApostado, premio, resultado }) {
      const resp = await fetch('/Arcade/RegistrarJugada', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify({ juegoId, montoApostado, premio, resultado })
      });
      const data = await resp.json();
      if (!resp.ok || !data.ok) {
        throw new Error(data.mensaje || 'No se pudo registrar la jugada.');
      }

      // Actualizar píldora de saldo en navbar y HUD del juego
      const navPill = document.querySelector('.user-pill');
      if (navPill) {
        const dot = navPill.querySelector('.pulse-dot');
        const nombre = navPill.textContent.split('·')[0].trim();
        navPill.innerHTML = '';
        if (dot) navPill.appendChild(dot);
        navPill.append(` ${nombre} · $${data.nuevoSaldoTexto}`);
      }
      const hudSaldo = document.getElementById('hudSaldo');
      if (hudSaldo) {
        hudSaldo.textContent = `$${data.nuevoSaldoTexto}`;
      }

      // Actualizar tabla de historial si existe
      const tbody = document.getElementById('arcadeHistorialBody');
      if (tbody && Array.isArray(data.historial)) {
        tbody.innerHTML = data.historial.map(h => `
          <tr>
            <td class="tabular-nums">${h.codigo}</td>
            <td class="tabular-nums">${h.fecha}</td>
            <td class="tabular-nums">$${h.monto}</td>
            <td>${h.resultado}</td>
            <td class="tabular-nums text-info fw-bold">$${h.premio}</td>
          </tr>
        `).join('');
      }

      return data;
    }
  };
})();

  // 5. ANIMACIÓN DE SALIDA DISTINTA AL CERRAR SESIÓN (MEME DIAMANTES)
  const logoutForm = document.getElementById('logoutForm');
  const logoutOverlay = document.getElementById('logout-meme-overlay');
  if (logoutForm && logoutOverlay) {
    let submittingLogout = false;
    logoutForm.addEventListener('submit', (e) => {
      if (submittingLogout) return;
      e.preventDefault();
      submittingLogout = true;

      window.nexusAudio?.playPum();
      window.nexusGlitch?.triggerBurst();
      window.nexusGlitch?.spawnBurst(window.innerWidth / 2, window.innerHeight / 2, 36);

      logoutOverlay.classList.add('is-active');
      setTimeout(() => {
        logoutOverlay.classList.add('is-exiting');
      }, 1750);
      setTimeout(() => {
        logoutForm.submit();
      }, 2180);
    });
  }
