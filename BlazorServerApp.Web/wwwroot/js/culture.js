window.setHtmlDirection = function (culture) {
    const isRtl = culture && culture.startsWith("ar");

    document.documentElement.setAttribute("dir", isRtl ? "rtl" : "ltr");
    document.documentElement.setAttribute("lang", culture || "en-US");
};