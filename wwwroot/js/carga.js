// Quita el indicador de "Cargando…" en cuanto la aplicación pinta su primera pantalla (o a los 15 s como máximo).
(function () {
    var el = document.getElementById('carga-inicial'); if (!el) return;
    function quitar() { if (el.parentNode) el.parentNode.removeChild(el); if (o) o.disconnect(); }
    var o = new MutationObserver(function () { if (document.querySelector('.app, .acceso-pag, .formato, .pdf')) quitar(); });
    o.observe(document.body, { childList: true, subtree: true });
    setTimeout(quitar, 15000);
})();
