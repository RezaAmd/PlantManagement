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
        submitButton.disabled = isBusy || isUploading;
        submitButton.textContent = isBusy ? "در حال ذخیره..." : submitLabel;
    }

    const imageInput = document.getElementById("PlantImageInput");
    const mediaAssetId = document.getElementById("MediaAssetId");
    const preview = document.getElementById("plantImagePreview");
    const selectButton = document.getElementById("plantImageSelect");
    const removeButton = document.getElementById("plantImageRemove");
    const imageStatus = document.getElementById("plantImageStatus");
    const cropDialog = document.getElementById("plantCropDialog");
    const cropImage = document.getElementById("plantCropImage");
    const cropConfirm = document.getElementById("plantCropConfirm");
    const cropCancel = document.getElementById("plantCropCancel");
    const csrfToken = form.querySelector("input[name='__RequestVerificationToken']");
    let isUploading = false;
    let cropper = null;
    let sourceUrl = null;
    let sourceName = "plant.jpg";

    function setImageStatus(text) {
        imageStatus.textContent = text;
        imageStatus.classList.toggle("d-none", !text);
    }

    function setUploading(value) {
        isUploading = value;
        submitButton.disabled = value;
        selectButton.disabled = value;
        removeButton.disabled = value;
        if (value) setImageStatus("در حال بارگذاری تصویر...");
    }

    function clearImage() {
        mediaAssetId.value = "";
        if (preview.src.startsWith("blob:")) URL.revokeObjectURL(preview.src);
        preview.removeAttribute("src");
        preview.classList.add("d-none");
        removeButton.classList.add("d-none");
        selectButton.textContent = "انتخاب تصویر";
        setImageStatus("");
    }

    function destroyCropper() {
        cropper?.destroy();
        cropper = null;
        if (sourceUrl) URL.revokeObjectURL(sourceUrl);
        sourceUrl = null;
        imageInput.value = "";
    }

    selectButton.addEventListener("click", () => imageInput.click());
    removeButton.addEventListener("click", clearImage);

    imageInput.addEventListener("change", () => {
        const file = imageInput.files[0];
        if (!file) return;
        if (!file.type.startsWith("image/")) {
            setImageStatus("فایل انتخاب‌شده تصویر نیست.");
            imageInput.value = "";
            return;
        }
        sourceName = file.name;
        sourceUrl = URL.createObjectURL(file);
        cropImage.src = sourceUrl;
        cropDialog.showModal();
        cropper = new Cropper(cropImage, {
            aspectRatio: 1,
            viewMode: 1,
            dragMode: "move",
            autoCropArea: 1,
            background: false,
            zoomable: true,
            cropBoxResizable: false,
            cropBoxMovable: false,
            toggleDragModeOnDblclick: false
        });
    });

    cropCancel.addEventListener("click", () => cropDialog.close());
    cropDialog.addEventListener("close", destroyCropper);

    cropConfirm.addEventListener("click", () => {
        if (!cropper) return;
        const canvas = cropper.getCroppedCanvas({ width: 1024, height: 1024, maxWidth: 2048, maxHeight: 2048 });
        const baseName = sourceName.replace(/\.[^.]+$/, "") || "plant";
        cropDialog.close();
        canvas.toBlob(blob => {
            if (!blob) {
                setImageStatus("برش تصویر انجام نشد.");
                return;
            }
            uploadImage(new File([blob], `${baseName}.jpg`, { type: "image/jpeg" }));
        }, "image/jpeg", 0.92);
    });

    async function uploadImage(file) {
        setUploading(true);
        try {
            const body = new FormData();
            body.append("file", file);
            const response = await fetch("/Media/Temp", {
                method: "POST",
                body,
                headers: { "X-Requested-With": "XMLHttpRequest", ...(csrfToken ? { RequestVerificationToken: csrfToken.value } : {}) }
            });
            const payload = await response.json().catch(() => null);
            const id = payload?.id ?? payload?.Id;
            if (!response.ok || !id) throw new Error();

            if (preview.src.startsWith("blob:")) URL.revokeObjectURL(preview.src);
            preview.src = URL.createObjectURL(file);
            preview.classList.remove("d-none");
            removeButton.classList.remove("d-none");
            selectButton.textContent = "تغییر تصویر";
            mediaAssetId.value = id;
            setImageStatus("");
        } catch {
            setImageStatus("بارگذاری تصویر انجام نشد. دوباره تلاش کنید.");
        } finally {
            setUploading(false);
        }
    }

    form.addEventListener("reset", clearImage);

    form.addEventListener("submit", async (event) => {
        event.preventDefault();
        if (isUploading) return;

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
