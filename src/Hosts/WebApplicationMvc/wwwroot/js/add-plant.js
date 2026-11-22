(() => {
    const dialog = document.getElementById("addPlantDialog");
    const form = document.getElementById("addPlantForm");
    const message = document.getElementById("addPlantMessage");
    const submitButton = document.getElementById("addPlantSubmit");

    if (!dialog || !form || !message || !submitButton) {
        return;
    }

    const submitLabel = submitButton.textContent;
    const list = document.getElementById("plantList");
    const status = document.getElementById("plantListStatus");

    dialog.closest(".plant-collection").addEventListener("click", event => {
        if (event.target.closest("[data-open-add-plant]") && !dialog.open) dialog.showModal();
    });

    dialog.addEventListener("click", event => {
        if (event.target === dialog || event.target.closest("[data-close-add-plant]")) dialog.close();
    });

    function showMessage(text, isSuccess) {
        message.textContent = text;
        message.classList.remove("d-none", "theme-success", "theme-danger");
        message.classList.add(isSuccess ? "theme-success" : "theme-danger");
    }

    function hideMessage() {
        message.textContent = "";
        message.classList.add("d-none");
    }

    function setBusy(isBusy) {
        submitButton.disabled = isBusy;
        submitButton.textContent = isBusy ? "در حال ذخیره..." : submitLabel;
    }

    form.addEventListener("submit", async (event) => {
        event.preventDefault();

        hideMessage();
        setBusy(true);

        try {
            const response = await fetch(form.action, {
                method: "POST",
                body: new FormData(form),
                headers: { "X-Requested-With": "XMLHttpRequest" }
            });

            const payload = await response.json().catch(() => null);

            if (!response.ok) {
                const error = payload?.error ?? payload?.messages?.join(" ") ?? "خطا در ارتباط با سرور.";
                showMessage(error, false);
                return;
            }

            const isSuccess = payload?.isSuccess === true;
            const messages = payload?.messages ?? [];

            if (isSuccess) {
                form.reset();
                dialog.close();
                try {
                    const refreshed = await fetch(window.location.href, { cache: "no-store" });
                    if (!refreshed.ok) throw new Error();
                    const page = new DOMParser().parseFromString(await refreshed.text(), "text/html");
                    list.replaceChildren(...page.getElementById("plantList").children);
                    status.textContent = "گیاه با موفقیت اضافه شد.";
                } catch {
                    status.textContent = "گیاه ثبت شد، اما فهرست به‌روز نشد. صفحه را تازه‌سازی کنید.";
                }
                return;
            }

            showMessage(messages.length > 0 ? messages.join(" ") : "افزودن گیاه انجام نشد.", false);
        } catch {
            showMessage("خطا در ارتباط با سرور.", false);
        } finally {
            setBusy(false);
        }
    });

    dialog.addEventListener("close", hideMessage);
})();
