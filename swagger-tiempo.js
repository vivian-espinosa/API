// Swagger UI: evita dejar la interfaz esperando indefinidamente cuando el servidor no responde.
(() => {
    const original = window.fetch.bind(window);
    window.fetch = (entrada, opciones = {}) => {
        const limite = AbortSignal.timeout(25000);
        const anterior = opciones.signal || (entrada instanceof Request ? entrada.signal : null);
        return original(entrada, { ...opciones, signal: anterior ? AbortSignal.any([anterior, limite]) : limite });
    };
})();
