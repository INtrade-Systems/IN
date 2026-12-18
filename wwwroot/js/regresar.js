// "← Regresar": vuelve a la pantalla anterior real (de donde vino el usuario).
// Si no hay a dónde regresar dentro de la app (pestaña nueva, enlace directo), usa la ruta de respaldo (href o data-regresar).
(function () {
    function hayAnterior() {
        if (history.length <= 1) return false;
        if (!document.referrer) return true;
        try { return new URL(document.referrer).origin === location.origin; } catch { return false; }
    }
    document.addEventListener('click', function (e) {
        var el = e.target.closest('.volver a, [data-regresar]');
        if (!el || e.button !== 0 || e.ctrlKey || e.metaKey || e.shiftKey) return;
        e.preventDefault();
        e.stopPropagation();
        if (hayAnterior()) history.back();
        else location.href = el.getAttribute('data-regresar') || el.getAttribute('href') || '/';
    }, true);
})();
