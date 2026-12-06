window.hutInterop = (() => {
    let wakeLock = null;
    let wakeLockDesired = false;
    let idleTimerId = null;
    let idleDotNetRef = null;
    let idleMs = 0;

    async function requestWakeLock() {
        if (!wakeLockDesired || !('wakeLock' in navigator)) return false;
        try {
            wakeLock = await navigator.wakeLock.request('screen');
            wakeLock.addEventListener('release', () => {
                wakeLock = null;
            });
            return true;
        } catch {
            return false;
        }
    }

    document.addEventListener('visibilitychange', () => {
        if (document.visibilityState === 'visible' && wakeLockDesired && !wakeLock) {
            requestWakeLock();
        }
    });

    function resetIdle() {
        if (idleTimerId) clearTimeout(idleTimerId);
        if (idleDotNetRef && idleMs > 0) {
            idleTimerId = setTimeout(() => {
                idleDotNetRef.invokeMethodAsync('OnIdleTimeoutReached');
            }, idleMs);
        }
    }

    ['pointerdown', 'keydown', 'touchstart'].forEach(evt => {
        window.addEventListener(evt, resetIdle, { passive: true });
    });

    const canvases = {};

    return {
        storageGet: (key) => {
            try { return localStorage.getItem(key); } catch { return null; }
        },
        storageSet: (key, value) => {
            try { localStorage.setItem(key, value); return true; } catch { return false; }
        },
        storageRemove: (key) => {
            try { localStorage.removeItem(key); } catch { }
        },
        setTheme: (theme) => {
            document.documentElement.setAttribute('data-theme', (theme || 'warm').toLowerCase());
        },
        setWakeLock: async (enabled) => {
            wakeLockDesired = !!enabled;
            if (!wakeLockDesired) {
                if (wakeLock) {
                    try { await wakeLock.release(); } catch { }
                    wakeLock = null;
                }
                return false;
            }
            return await requestWakeLock();
        },
        isWakeLockSupported: () => 'wakeLock' in navigator,
        configureIdle: (dotNetRef, minutes) => {
            idleDotNetRef = dotNetRef;
            idleMs = minutes > 0 ? minutes * 60 * 1000 : 0;
            resetIdle();
        },
        downloadFile: (filename, content) => {
            const blob = new Blob([content], { type: 'application/json' });
            const url = URL.createObjectURL(blob);
            const a = document.createElement('a');
            a.href = url;
            a.download = filename;
            a.click();
            URL.revokeObjectURL(url);
        },
        initCanvas: (canvasId, strokeColor) => {
            const canvas = document.getElementById(canvasId);
            if (!canvas) return;
            const ctx = canvas.getContext('2d');
            ctx.lineCap = 'round';
            ctx.lineJoin = 'round';
            ctx.lineWidth = 3.5;
            ctx.strokeStyle = strokeColor || '#2C2420';

            let drawing = false;
            const getPos = (e) => {
                const rect = canvas.getBoundingClientRect();
                const scaleX = canvas.width / rect.width;
                const scaleY = canvas.height / rect.height;
                return {
                    x: (e.clientX - rect.left) * scaleX,
                    y: (e.clientY - rect.top) * scaleY
                };
            };

            const onDown = (e) => {
                drawing = true;
                const pos = getPos(e);
                ctx.beginPath();
                ctx.moveTo(pos.x, pos.y);
                e.preventDefault();
            };
            const onMove = (e) => {
                if (!drawing) return;
                const pos = getPos(e);
                ctx.lineTo(pos.x, pos.y);
                ctx.stroke();
                e.preventDefault();
            };
            const onUp = () => { drawing = false; };

            canvas.onpointerdown = onDown;
            canvas.onpointermove = onMove;
            canvas.onpointerup = onUp;
            canvas.onpointerleave = onUp;
            canvases[canvasId] = { canvas, ctx };
        },
        setCanvasColor: (canvasId, color) => {
            const c = canvases[canvasId];
            if (c) c.ctx.strokeStyle = color;
        },
        clearCanvas: (canvasId) => {
            const c = canvases[canvasId];
            if (c) c.ctx.clearRect(0, 0, c.canvas.width, c.canvas.height);
        },
        getCanvasDataUrl: (canvasId) => {
            const c = canvases[canvasId];
            return c ? c.canvas.toDataURL('image/png') : null;
        },
        speakText: (text) => {
            try {
                if (!('speechSynthesis' in window)) return false;
                window.speechSynthesis.cancel();
                const u = new SpeechSynthesisUtterance(text);
                u.rate = 0.98;
                u.pitch = 1.0;
                window.speechSynthesis.speak(u);
                return true;
            } catch {
                return false;
            }
        },
        playChime: () => {
            try {
                const AudioCtx = window.AudioContext || window.webkitAudioContext;
                if (!AudioCtx) return;
                const ctx = new AudioCtx();
                const notes = [523.25, 659.25, 783.99];
                notes.forEach((freq, i) => {
                    const osc = ctx.createOscillator();
                    const gain = ctx.createGain();
                    osc.type = 'sine';
                    osc.frequency.value = freq;
                    gain.gain.setValueAtTime(0.08, ctx.currentTime + i * 0.11);
                    gain.gain.exponentialRampToValueAtTime(0.001, ctx.currentTime + i * 0.11 + 0.35);
                    osc.connect(gain);
                    gain.connect(ctx.destination);
                    osc.start(ctx.currentTime + i * 0.11);
                    osc.stop(ctx.currentTime + i * 0.11 + 0.36);
                });
            } catch { }
        },
        startVoiceInput: (dotNetRef) => {
            const SpeechRec = window.SpeechRecognition || window.webkitSpeechRecognition;
            if (!SpeechRec) return false;
            try {
                const rec = new SpeechRec();
                rec.lang = navigator.language || 'en-GB';
                rec.interimResults = false;
                rec.maxAlternatives = 1;
                rec.onresult = (e) => {
                    const transcript = e.results?.[0]?.[0]?.transcript || '';
                    dotNetRef.invokeMethodAsync('OnVoiceTranscript', transcript);
                };
                rec.onerror = () => {
                    dotNetRef.invokeMethodAsync('OnVoiceEnded');
                };
                rec.onend = () => {
                    dotNetRef.invokeMethodAsync('OnVoiceEnded');
                };
                rec.start();
                return true;
            } catch {
                return false;
            }
        },
        checkForAppUpdate: async () => {
            if (!('serviceWorker' in navigator)) return 'unsupported';
            try {
                const regs = await navigator.serviceWorker.getRegistrations();
                if (!regs || regs.length === 0) return 'no-sw';
                let foundUpdate = false;
                for (const reg of regs) {
                    await reg.update();
                    if (reg.waiting || reg.installing) {
                        foundUpdate = true;
                    }
                }
                if (foundUpdate) {
                    setTimeout(() => window.location.reload(), 600);
                    return 'updating';
                }
                return 'up-to-date';
            } catch {
                return 'error';
            }
        },
        forceRefreshApp: async () => {
            try {
                if ('caches' in window) {
                    const keys = await caches.keys();
                    await Promise.all(keys.map(k => caches.delete(k)));
                }
                if ('serviceWorker' in navigator) {
                    const regs = await navigator.serviceWorker.getRegistrations();
                    await Promise.all(regs.map(r => r.unregister()));
                }
            } catch { }
            window.location.reload();
        }
    };
})();
