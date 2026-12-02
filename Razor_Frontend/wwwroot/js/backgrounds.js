(() => {
    const clavePreferencia = "distill-feed-fondo";
    const fondos = [
        { id: "original", nombre: "Original" },
        { id: "lush-green-tree", nombre: "Árbol verde" },
        { id: "sunlit-forest", nombre: "Bosque iluminado" },
        { id: "spider-web-night", nombre: "Telaraña nocturna" },
        { id: "lily-pond", nombre: "Estanque de lirios" },
        { id: "solitary-boat", nombre: "Mar y bote" },
        { id: "lush-green-grass", nombre: "Hierba verde" },
        { id: "misty-forest-sky", nombre: "Bosque y cielo" },
        { id: "warm-architecture", nombre: "Arquitectura cálida" }
    ];
    const boton = document.querySelector("[data-cambiar-fondo]");

    if (!boton) return;

    let fondoGuardado = null;
    try {
        fondoGuardado = localStorage.getItem(clavePreferencia);
    } catch (error) {
        console.warn("No se pudo leer el fondo guardado; se usará el original.", error);
    }

    let indice = fondos.findIndex(fondo => fondo.id === fondoGuardado);
    if (indice < 0) indice = 0;

    function aplicarFondo(guardar) {
        const fondo = fondos[indice];
        document.body.dataset.fondo = fondo.id;
        boton.title = `Cambiar fondo. Actual: ${fondo.nombre}`;
        boton.setAttribute("aria-label", `Cambiar fondo. Actual: ${fondo.nombre}`);

        if (!guardar) return;

        try {
            localStorage.setItem(clavePreferencia, fondo.id);
        } catch (error) {
            console.warn("No se pudo guardar la preferencia de fondo.", error);
        }
    }

    aplicarFondo(false);
    boton.addEventListener("click", () => {
        indice = (indice + 1) % fondos.length;
        aplicarFondo(true);
    });
})();
