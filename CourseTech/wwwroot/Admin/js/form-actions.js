"use strict";

// Satır içi JavaScript kullanmadan mevcut form ve yazdırma davranışlarını korur.
for (const field of document.querySelectorAll("[data-submit-on-change]")) {
    field.addEventListener("change", () => field.form?.requestSubmit());
}

for (const form of document.querySelectorAll("form[data-confirm-form]")) {
    form.addEventListener("submit", event => {
        if (!window.confirm(form.dataset.confirmForm)) {
            event.preventDefault();
        }
    });
}

for (const button of document.querySelectorAll("[data-print]")) {
    button.addEventListener("click", () => window.print());
}
