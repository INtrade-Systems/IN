// Reconexión automática: nunca se muestran botones; si no se puede reconectar, se recarga la página.
const modal = document.getElementById("components-reconnect-modal");
modal.addEventListener("components-reconnect-state-changed", alCambiarEstado);

let temporizador = null;

function alCambiarEstado(event) {
    const estado = event.detail.state;
    if (estado === "show") {
        modal.showModal();
    } else if (estado === "hide") {
        detener();
        modal.close();
    } else if (estado === "failed") {
        // Se agotaron los reintentos: esperar a que el servidor responda y recargar.
        recargarCuandoHayServidor();
    } else if (estado === "rejected") {
        // El servidor ya no tiene el circuito (sesión expirada): recargar de inmediato.
        location.reload();
    } else if (estado === "paused") {
        reanudarORecargar();
    }
}

async function reanudarORecargar() {
    try {
        if (await Blazor.resumeCircuit()) {
            modal.close();
            return;
        }
    } catch { }
    location.reload();
}

async function servidorResponde() {
    try {
        const r = await fetch(location.href, { method: "HEAD", cache: "no-store" });
        if (r.ok) {
            location.reload();
            return true;
        }
    } catch { }
    return false;
}

function detener() {
    if (temporizador) {
        clearInterval(temporizador);
        temporizador = null;
    }
}

function recargarCuandoHayServidor() {
    detener();
    servidorResponde();
    temporizador = setInterval(servidorResponde, 3000);
}

// Si la pestaña estaba oculta/congelada, al volver a verse se intenta recuperar de inmediato.
document.addEventListener("visibilitychange", () => {
    if (document.visibilityState === "visible" && modal.open) {
        servidorResponde();
    }
});
