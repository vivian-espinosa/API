$('mostrarContrasena').addEventListener('change', evento => {
    $('contrasena').type = evento.currentTarget.checked ? 'text' : 'password';
});

async function abrirMenu() {
    await mostrarSesion();
    $('acceso').hidden = true;
    $('menu').hidden = false;
}

$('login').onsubmit = evento => {
    evento.preventDefault();
    ejecutar(async () => {
        aviso('');
        const sesion = await peticion('/login', 'POST', {
            nombreUsuario: $('nombreUsuario').value.trim(),
            contrasena: $('contrasena').value
        });
        if (typeof sesion.token !== 'string' || !sesion.token)
            throw new Error('Respuesta de inicio de sesión inválida.');
        token = sesion.token;
        sessionStorage.setItem('refugio.token', token);
        $('login').reset();
        await abrirMenu();
    });
};

if (token) ejecutar(abrirMenu);