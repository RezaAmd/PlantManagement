(() => {
    const dialog = document.getElementById("addPlantDialog");
    const form = document.getElementById("addPlantForm");
    const message = document.getElementById("addPlantMessage");
    const submitButton = document.getElementById("addPlantSubmit");

    if (!dialog || !form || !message || !submitButton) {
        return;
    }

    const submitLabel = submitButton.textContent;
    let hasAdded = false;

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
                showMessage("گیاه با موفقیت اضافه شد.", true);
                form.reset();
                hasAdded = true;
                return;
            }

            showMessage(messages.length > 0 ? messages.join(" ") : "افزودن گیاه انجام نشد.", false);
        } catch {
            showMessage("خطا در ارتباط با سرور.", false);
        } finally {
            setBusy(false);
        }
    });

    dialog.addEventListener("show.bs.dialog", hideMessage);

    dialog.addEventListener("hidden.bs.dialog", () => {
        if (!hasAdded) {
            return;
        }

        hasAdded = false;
        window.location.reload();
    });
})();
