// Validación de captura en todos los formularios: texto solo texto, números solo números dentro de su rango, fechas y longitudes sensatas.
(function () {
    var soloTexto = /[^\p{L}\s.,'’\-]/gu;       // nombres: letras, espacios y . , ' -
    var soloPeriodo = /[^0-9\-\/ ]/g;           // periodos tipo 2025-2026
    function hoy() { var d = new Date(); return d.getFullYear() + '-' + String(d.getMonth() + 1).padStart(2, '0') + '-' + String(d.getDate()).padStart(2, '0'); }

    document.addEventListener('input', function (e) {
        var t = e.target; if (!t || !t.dataset || !t.dataset.solo) return;
        var v = t.value.replace(t.dataset.solo === 'texto' ? soloTexto : soloPeriodo, '');
        if (v !== t.value) {
            var p = (t.selectionStart || 0) - (t.value.length - v.length);
            t.value = v; try { t.setSelectionRange(p, p); } catch (_) { }
        }
    }, true);

    document.addEventListener('keydown', function (e) {
        var t = e.target; if (!t || t.type !== 'number' || e.ctrlKey || e.metaKey) return;
        var k = e.key, min = t.getAttribute('min');
        if (k === 'e' || k === 'E' || k === '+') return e.preventDefault();
        if (k === '-' && min !== null && parseFloat(min) >= 0) return e.preventDefault();
        if ((k === '.' || k === ',') && t.getAttribute('step') === '1') return e.preventDefault();
    }, true);

    document.addEventListener('change', function (e) {
        var t = e.target; if (!t || t.type !== 'number' || t.value === '') return;
        var v = parseFloat(t.value), mn = t.getAttribute('min'), mx = t.getAttribute('max'), n = v;
        if (mx !== null && v > parseFloat(mx)) n = parseFloat(mx);
        if (mn !== null && v < parseFloat(mn)) n = parseFloat(mn);
        if (n !== v) { t.value = n; t.dispatchEvent(new Event('input', { bubbles: true })); }
    }, true);

    document.addEventListener('focusin', function (e) {
        var t = e.target; if (!t || !t.tagName) return;
        if (t.tagName === 'TEXTAREA' && !t.hasAttribute('maxlength')) t.setAttribute('maxlength', '3000');
        else if (t.tagName === 'INPUT' && t.type === 'text' && !t.hasAttribute('maxlength')) t.setAttribute('maxlength', '200');
        else if (t.tagName === 'INPUT' && t.type === 'date') {
            if (!t.hasAttribute('min')) t.setAttribute('min', '1950-01-01');
            if (t.dataset.max === 'hoy') t.setAttribute('max', hoy());
            else if (!t.hasAttribute('max')) t.setAttribute('max', '2100-12-31');
        }
    }, true);
})();
