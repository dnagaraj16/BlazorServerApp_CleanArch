window.setCulture = function (culture) {
    debugger;
    document.cookie =
        `.AspNetCore.Culture=c=${culture}|uic=${culture};path=/;max-age=31536000`;
    location.reload();
};