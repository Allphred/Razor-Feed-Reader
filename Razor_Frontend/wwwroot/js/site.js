// Funciones JavaScript del sitio. Se llaman desde los .cshtml con onclick, onkeyup y onsubmit.

// Abre o cierra el resumen de un artículo (lista desplegable).
function toggleArticulo(idPanel, boton) {
    const panel = document.getElementById(idPanel);
    if (!panel) return;

    const estabaAbierto = !panel.hidden;
    panel.hidden = estabaAbierto;
    boton.setAttribute("aria-expanded", String(!estabaAbierto));
}

// Pide confirmación antes de una acción destructiva. Devuelve true o false para onsubmit.
function confirmarAccion(mensaje) {
    return confirm(mensaje);
}

// Filtra en el navegador los titulares ya cargados, sin llamar de nuevo a la API.
function filtrarTitulares() {
    const texto = document.getElementById("buscador").value.toLowerCase().trim();
    const articulos = document.querySelectorAll("#listaTitulares .articulo");
    let visibles = 0;

    articulos.forEach(function (articulo) {
        const titular = articulo.querySelector(".titular").innerText.toLowerCase();
        const coincide = titular.includes(texto);
        articulo.style.display = coincide ? "" : "none";
        if (coincide) visibles++;
    });

    const aviso = document.getElementById("sinResultados");
    if (aviso) aviso.hidden = visibles > 0;
}
