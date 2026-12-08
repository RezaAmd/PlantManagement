(() => {
    const list = document.getElementById("observationList");
    const history = document.getElementById("observationHistory");
    const status = document.getElementById("observationStatus");
    const retry = document.getElementById("retryObservations");
    const dialog = document.getElementById("addObservationDialog");
    const form = document.getElementById("addObservationForm");
    const error = document.getElementById("saveObservationError");
    const submit = form.querySelector('button[type="submit"]');
    const editDialog = document.getElementById("editObservationDialog");
    const editForm = document.getElementById("editObservationForm");
    const editError = document.getElementById("editObservationError");
    const editSuccess = document.getElementById("editObservationSuccess");
    const editSubmit = document.getElementById("editObservationSubmit");
    const editId = document.getElementById("editObservationId");
    const editObservedAt = document.getElementById("editObservationObservedAt");
    const editNote = document.getElementById("editObservationNote");
    const editValue = document.getElementById("editObservationValue");
    const editUnit = document.getElementById("editObservationUnit");
    const deleteDialog = document.getElementById("deleteObservationDialog");
    const deleteForm = document.getElementById("deleteObservationForm");
    const deleteError = document.getElementById("deleteObservationError");
    const deleteId = document.getElementById("deleteObservationId");
    const deleteSubmit = document.getElementById("deleteObservationSubmit");
    const deleteCancel = document.getElementById("deleteObservationCancel");
    const dateFormat = new Intl.DateTimeFormat("fa-IR", { dateStyle: "medium", timeStyle: "short" });
    const valueFormat = new Intl.NumberFormat("fa-IR", { maximumFractionDigits: 4 });
    const moreOptionsIcon =
        '<svg viewBox="0 0 24 24" fill="currentColor" aria-hidden="true">' +
        '<circle cx="12" cy="5" r="1.8"/><circle cx="12" cy="12" r="1.8"/><circle cx="12" cy="19" r="1.8"/>' +
        "</svg>";
    let loadVersion = 0;
    let editingItem = null;
    let deletingItem = null;

    function parseOptionalNumber(raw) {
        if (raw == null || String(raw).trim() === "") {
            return null;
        }

        const value = Number(raw);
        return Number.isFinite(value) ? value : null;
    }

    function closeObservationMenus(except = null) {
        list.querySelectorAll(".plant-observation-menu.is-open").forEach((menu) => {
            if (menu === except) {
                return;
            }

            menu.classList.remove("is-open");
            const toggle = menu.querySelector(".plant-observation-menu-btn");
            const panel = menu.querySelector(".plant-observation-menu-panel");
            if (toggle) {
                toggle.setAttribute("aria-expanded", "false");
            }
            if (panel) {
                panel.style.top = "";
                panel.style.left = "";
                panel.style.right = "";
            }
        });
    }

    function positionMenuPanel(menu) {
        const toggle = menu.querySelector(".plant-observation-menu-btn");
        const panel = menu.querySelector(".plant-observation-menu-panel");
        if (!toggle || !panel) {
            return;
        }

        panel.style.top = "0px";
        panel.style.left = "0px";
        panel.style.right = "auto";
        const toggleRect = toggle.getBoundingClientRect();
        const panelRect = panel.getBoundingClientRect();
        const gap = 4;
        let top = toggleRect.bottom + gap;
        let left = toggleRect.right - panelRect.width;

        if (left < 8) {
            left = 8;
        }
        if (left + panelRect.width > window.innerWidth - 8) {
            left = Math.max(8, window.innerWidth - panelRect.width - 8);
        }
        if (top + panelRect.height > window.innerHeight - 8) {
            top = Math.max(8, toggleRect.top - panelRect.height - gap);
        }

        panel.style.top = `${top}px`;
        panel.style.left = `${left}px`;
    }

    function createMeasurement(value, unit) {
        if (value == null) {
            return null;
        }

        const measurement = document.createElement("bdi");
        measurement.className = "plant-observation-measurement badge text-bg-light mt-2 text-wrap text-break";
        measurement.textContent = [valueFormat.format(value), unit].filter(Boolean).join(" ");
        return measurement;
    }

    function applyObservationContent(item, observation) {
        const note = item.querySelector(".plant-observation-note");
        note.textContent = observation.note ?? "";

        item.querySelector(".plant-observation-measurement")?.remove();
        const measurement = createMeasurement(observation.value, observation.unit);
        if (measurement) {
            item.append(measurement);
        }

        item.dataset.id = observation.id;
        item.dataset.note = observation.note ?? "";
        item.dataset.value = observation.value == null ? "" : String(observation.value);
        item.dataset.unit = observation.unit ?? "";
        item.dataset.observedAt = String(observation.observedAt ?? "");
    }

    function createObservation(observation) {
        const item = document.createElement("li");
        item.className = "plant-observation-item";

        const header = document.createElement("div");
        header.className = "plant-observation-header";

        const date = new Date(observation.observedAt * 1000);
        const time = document.createElement("time");
        time.className = "small text-body-secondary";
        if (!Number.isNaN(date.getTime())) {
            time.dateTime = date.toISOString();
            time.textContent = dateFormat.format(date);
        }

        const menu = document.createElement("div");
        menu.className = "plant-observation-menu";

        const toggle = document.createElement("button");
        toggle.className = "btn plant-btn-light plant-observation-menu-btn p-0";
        toggle.type = "button";
        toggle.setAttribute("aria-expanded", "false");
        toggle.setAttribute("aria-haspopup", "menu");
        toggle.setAttribute("aria-label", "گزینه‌های بیشتر");
        toggle.innerHTML = moreOptionsIcon;

        const menuList = document.createElement("ul");
        menuList.className = "plant-observation-menu-panel";
        menuList.setAttribute("role", "menu");

        const editItem = document.createElement("li");
        editItem.setAttribute("role", "none");
        const editButton = document.createElement("button");
        editButton.className = "plant-observation-menu-item";
        editButton.type = "button";
        editButton.dataset.action = "edit";
        editButton.setAttribute("role", "menuitem");
        editButton.textContent = "ویرایش";
        editItem.append(editButton);

        const deleteItem = document.createElement("li");
        deleteItem.setAttribute("role", "none");
        const deleteButton = document.createElement("button");
        deleteButton.className = "plant-observation-menu-item is-danger";
        deleteButton.type = "button";
        deleteButton.dataset.action = "delete";
        deleteButton.setAttribute("role", "menuitem");
        deleteButton.textContent = "حذف";
        deleteItem.append(deleteButton);

        menuList.append(editItem, deleteItem);
        menu.append(toggle, menuList);
        header.append(time, menu);

        const note = document.createElement("p");
        note.className = "plant-observation-note mt-2 mb-0 text-break";
        note.style.whiteSpace = "pre-wrap";
        note.dir = "auto";

        item.append(header, note);
        applyObservationContent(item, observation);
        return item;
    }

    function openEditDialog(item) {
        closeObservationMenus();
        editingItem = item;
        editError.classList.add("d-none");
        editSuccess.classList.add("d-none");
        editId.value = item.dataset.id ?? "";
        editObservedAt.value = item.dataset.observedAt ?? "";
        editNote.value = item.dataset.note ?? "";
        editValue.value = item.dataset.value ?? "";
        editUnit.value = item.dataset.unit ?? "";
        if (!editDialog.open) {
            editDialog.showModal();
        }
        editNote.focus();
    }

    function openDeleteDialog(item) {
        closeObservationMenus();
        deletingItem = item;
        deleteError.classList.add("d-none");
        deleteId.value = item.dataset.id ?? "";
        if (!deleteDialog.open) {
            deleteDialog.showModal();
        }
        deleteCancel.focus();
    }

    function refreshEmptyState(message) {
        const hasItems = list.children.length > 0;
        history.classList.toggle("d-none", !hasItems);
        status.classList.toggle("d-none", hasItems && !message);
        if (message) {
            status.classList.remove("d-none");
            status.textContent = message;
            return;
        }

        if (!hasItems) {
            status.classList.remove("d-none");
            status.textContent = "هنوز مشاهده‌ای ثبت نشده است.";
        }
    }

    async function loadObservations(saved = false) {
        const version = ++loadVersion;
        retry.classList.add("d-none");
        status.classList.remove("d-none");
        status.textContent = saved ? "مشاهده ذخیره شد. در حال به‌روزرسانی تاریخچه…" : "در حال دریافت مشاهده‌ها…";

        try {
            const response = await fetch(list.dataset.url, { cache: "no-store", headers: { Accept: "application/json" } });
            if (!response.ok) {
                throw new Error();
            }

            const observations = await response.json();
            if (version !== loadVersion) {
                return;
            }

            observations.reverse();
            list.replaceChildren(...observations.map(createObservation));
            history.classList.toggle("d-none", observations.length === 0);
            history.scrollTop = history.scrollHeight;
            status.classList.toggle("d-none", observations.length > 0 && !saved);
            status.textContent = saved ? "مشاهده ذخیره شد." : "هنوز مشاهده‌ای ثبت نشده است.";
        } catch {
            if (version === loadVersion) {
                status.textContent = saved
                    ? "مشاهده ذخیره شد، اما تاریخچه به‌روز نشد."
                    : "دریافت مشاهده‌ها ممکن نشد.";
                retry.classList.remove("d-none");
            }
        }
    }

    list.addEventListener("click", (event) => {
        const toggle = event.target.closest(".plant-observation-menu-btn");
        if (toggle && list.contains(toggle)) {
            event.preventDefault();
            event.stopPropagation();
            const menu = toggle.closest(".plant-observation-menu");
            const willOpen = !menu.classList.contains("is-open");
            closeObservationMenus();
            if (willOpen) {
                menu.classList.add("is-open");
                toggle.setAttribute("aria-expanded", "true");
                positionMenuPanel(menu);
            }
            return;
        }

        const editButton = event.target.closest('[data-action="edit"]');
        if (editButton && list.contains(editButton)) {
            event.preventDefault();
            const item = editButton.closest(".plant-observation-item");
            if (item) {
                openEditDialog(item);
            }
            return;
        }

        const deleteButton = event.target.closest('[data-action="delete"]');
        if (deleteButton && list.contains(deleteButton)) {
            event.preventDefault();
            const item = deleteButton.closest(".plant-observation-item");
            if (item) {
                openDeleteDialog(item);
            }
        }
    });

    document.addEventListener("click", (event) => {
        if (!event.target.closest(".plant-observation-menu")) {
            closeObservationMenus();
        }
    });

    document.addEventListener("keydown", (event) => {
        if (event.key === "Escape") {
            closeObservationMenus();
        }
    });

    history.addEventListener("scroll", () => closeObservationMenus(), { passive: true });
    window.addEventListener("resize", () => closeObservationMenus());

    dialog.addEventListener("show.bs.dialog", () => error.classList.add("d-none"));
    retry.addEventListener("click", () => loadObservations());
    form.addEventListener("submit", async (event) => {
        event.preventDefault();
        if (submit.disabled) {
            return;
        }

        error.classList.add("d-none");
        submit.disabled = true;
        submit.textContent = "در حال ذخیره…";
        const fallbackMessage = "ذخیرهٔ مشاهده ممکن نشد. دوباره تلاش کنید.";

        try {
            const response = await fetch(form.action, { method: "POST", body: new FormData(form) });
            const result = await response.json().catch(() => null);
            if (!response.ok || result?.isSuccess !== true) {
                error.textContent = result?.messages?.join(" ") || fallbackMessage;
                error.classList.remove("d-none");
                return;
            }

            form.reset();
            if (dialog.open) {
                dialog.querySelector("[data-bs-dismiss]").click();
            }
            await loadObservations(true);
        } catch {
            error.textContent = fallbackMessage;
            error.classList.remove("d-none");
        } finally {
            submit.disabled = false;
            submit.innerHTML = '<i class="bi bi-check2 me-1" aria-hidden="true"></i>ذخیره مشاهده';
        }
    });

    editForm.addEventListener("submit", async (event) => {
        event.preventDefault();
        if (editSubmit.disabled) {
            return;
        }

        editError.classList.add("d-none");
        editSuccess.classList.add("d-none");
        editSubmit.disabled = true;
        const originalLabel = editSubmit.innerHTML;
        editSubmit.textContent = "در حال ذخیره…";
        const fallbackMessage = "به‌روزرسانی مشاهده ممکن نشد. دوباره تلاش کنید.";

        try {
            const response = await fetch(list.dataset.updateUrl, {
                method: "PUT",
                body: new FormData(editForm),
                headers: { Accept: "application/json" }
            });
            const result = await response.json().catch(() => null);
            if (!response.ok || result?.isSuccess !== true) {
                editError.textContent = result?.messages?.join(" ") || fallbackMessage;
                editError.classList.remove("d-none");
                return;
            }

            const updated = {
                id: editId.value,
                note: editNote.value.trim(),
                value: parseOptionalNumber(editValue.value),
                unit: editValue.value.trim() === "" ? null : (editUnit.value.trim() || null),
                observedAt: Number(editObservedAt.value)
            };

            if (editingItem) {
                applyObservationContent(editingItem, updated);
            }

            editSuccess.textContent = "مشاهده با موفقیت به‌روز شد.";
            editSuccess.classList.remove("d-none");
            status.classList.remove("d-none");
            status.textContent = "مشاهده به‌روز شد.";

            window.setTimeout(() => {
                if (editDialog.open) {
                    editDialog.close();
                }
            }, 450);
        } catch {
            editError.textContent = fallbackMessage;
            editError.classList.remove("d-none");
        } finally {
            editSubmit.disabled = false;
            editSubmit.innerHTML = originalLabel;
        }
    });

    editDialog.addEventListener("close", () => {
        editingItem = null;
        editError.classList.add("d-none");
        editSuccess.classList.add("d-none");
        editForm.reset();
    });

    deleteForm.addEventListener("submit", async (event) => {
        event.preventDefault();
        if (deleteSubmit.disabled) {
            return;
        }

        const id = deleteId.value;
        if (!id) {
            deleteError.textContent = "مشاهده انتخاب‌شده معتبر نیست.";
            deleteError.classList.remove("d-none");
            return;
        }

        deleteError.classList.add("d-none");
        deleteSubmit.disabled = true;
        deleteCancel.disabled = true;
        const originalLabel = deleteSubmit.textContent;
        deleteSubmit.textContent = "در حال حذف…";
        const fallbackMessage = "حذف مشاهده ممکن نشد. دوباره تلاش کنید.";

        try {
            const response = await fetch(`${list.dataset.deleteUrl}?id=${encodeURIComponent(id)}`, {
                method: "DELETE",
                body: new FormData(deleteForm),
                headers: { Accept: "application/json" }
            });
            const result = await response.json().catch(() => null);
            if (!response.ok || result?.isSuccess !== true) {
                deleteError.textContent = result?.messages?.join(" ") || fallbackMessage;
                deleteError.classList.remove("d-none");
                return;
            }

            const item = deletingItem ?? list.querySelector(`.plant-observation-item[data-id="${CSS.escape(id)}"]`);
            item?.remove();
            deletingItem = null;
            if (deleteDialog.open) {
                deleteDialog.close();
            }
            refreshEmptyState("مشاهده حذف شد.");
        } catch {
            deleteError.textContent = fallbackMessage;
            deleteError.classList.remove("d-none");
        } finally {
            deleteSubmit.disabled = false;
            deleteCancel.disabled = false;
            deleteSubmit.textContent = originalLabel;
        }
    });

    deleteDialog.addEventListener("cancel", (event) => {
        if (deleteSubmit.disabled) {
            event.preventDefault();
        }
    });

    deleteDialog.addEventListener("close", () => {
        if (deleteSubmit.disabled) {
            return;
        }

        deletingItem = null;
        deleteError.classList.add("d-none");
        deleteForm.reset();
        deleteSubmit.textContent = "حذف مشاهده";
    });

    loadObservations();
})();
