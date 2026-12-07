window.applyTheme = function (theme) {
    const root = document.documentElement;

    for (const key in theme) {
        root.style.setProperty(`--${key}`, theme[key]);
    }

    // Guarda as cores já resolvidas para a próxima visita: o script no <head>
    // do index.html as aplica antes do Blazor carregar (tela de loading no tema certo).
    try {
        localStorage.setItem("themeVars", JSON.stringify(theme));
    } catch { }
};
