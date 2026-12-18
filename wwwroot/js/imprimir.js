// Imprime la hoja oficial (la ruta /…/imprimir) sin salir de la pantalla: la carga en un marco
// invisible y, cuando ya está lista, abre ahí mismo el cuadro de impresión del navegador.
window.imprimirHoja = function (ruta) {
    var viejo = document.getElementById('marco-imprimir'); if (viejo) viejo.remove();
    var f = document.createElement('iframe');
    f.id = 'marco-imprimir';
    f.setAttribute('aria-hidden', 'true');
    f.style.cssText = 'position:fixed;right:0;bottom:0;width:0;height:0;border:0;';
    f.src = ruta;
    document.body.appendChild(f);
    var intentos = 0;
    var t = setInterval(function () {
        intentos++;
        var d; try { d = f.contentDocument; } catch (e) { d = null; }
        var lista = d && d.querySelector('.pdf .pagina') && !d.getElementById('carga-inicial');
        var imgs = lista ? Array.prototype.every.call(d.images, function (i) { return i.complete; }) : false;
        if (lista && imgs) {
            clearInterval(t);
            setTimeout(function () { f.contentWindow.focus(); f.contentWindow.print(); }, 300);
        } else if (intentos > 100) {   // ~20 s
            clearInterval(t); f.remove();
            alert('No se pudo preparar la hoja para imprimir. Intenta de nuevo.');
        }
    }, 200);
};
