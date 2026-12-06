// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

// При печати всегда используем светлую тему
(function () {
    var saved = null;
    window.addEventListener("beforeprint", function () {
        saved = document.documentElement.getAttribute("data-bs-theme");
        document.documentElement.setAttribute("data-bs-theme", "light");
    });
    window.addEventListener("afterprint", function () {
        if (saved) document.documentElement.setAttribute("data-bs-theme", saved);
    });
})();

// 1. Сообщения об успехе исчезают через 4 секунды
document.addEventListener("DOMContentLoaded", function () {
    document.querySelectorAll(".alert-success").forEach(function (el) {
        setTimeout(function () {
            if (window.bootstrap) {
                bootstrap.Alert.getOrCreateInstance(el).close();
            } else {
                el.remove();
            }
        }, 4000);
    });
});

// 2. Защита от двойного нажатия «Сохранить»
document.addEventListener("submit", function (e) {
    if (e.defaultPrevented) return;
    var form = e.target;
    if ((form.method || "").toLowerCase() !== "post") return;
    form.querySelectorAll("button[type=submit]").forEach(function (b) {
        setTimeout(function () {
            b.disabled = true;
            b.setAttribute("data-locked", "1");
        }, 0);
    });
});

// Если вернуться назад кнопкой браузера, заблокированные нами кнопки снова работают
window.addEventListener("pageshow", function () {
    document.querySelectorAll("button[data-locked]").forEach(function (b) {
        b.disabled = false;
        b.removeAttribute("data-locked");
    });
});

// 3. Десятичные числа через запятую (58,50) проходят проверку формы
window.addEventListener("load", function () {
    if (window.jQuery && jQuery.validator) {
        jQuery.validator.methods.number = function (value, element) {
            return this.optional(element) || /^-?\d+(,\d+)?$/.test(value);
        };
        jQuery.validator.methods.range = function (value, element, param) {
            var v = parseFloat(String(value).replace(",", "."));
            return this.optional(element) || (v >= param[0] && v <= param[1]);
        };
    }
});