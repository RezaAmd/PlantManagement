(() => {
    const list = document.getElementById("observationList");
    const history = document.getElementById("observationHistory");
    const status = document.getElementById("observationStatus");
    const retry = document.getElementById("retryObservations");
    const dialog = document.getElementById("addObservationDialog");
    const form = document.getElementById("addObservationForm");
    const error = document.getElementById("saveObservationError");
    const submit = form.querySelector('button[type="submit"]');
    const dateFormat = new Intl.DateTimeFormat("fa-IR", { dateStyle: "medium", timeStyle: "short" });
    const valueFormat = new Intl.NumberFormat("fa-IR", { maximumFractionDigits: 4 });
    let loadVersion = 0;

    function createObservation(observation) {
        const item = document.createElement("li");
        item.className = "border rounded-3 p-3";

        const date = new Date(observation.observedAt * 1000);
        const time = document.createElement("time");
        time.className = "small text-body-secondary";
        if (!Number.isNaN(date.getTime())) {
            time.dateTime = date.toISOString();
            time.textContent = dateFormat.format(date);
        }

        const note = document.createElement("p");
        note.className = "mt-2 mb-0 text-break";
        note.style.whiteSpace = "pre-wrap";
        note.dir = "auto";
        note.textContent = observation.note;
        item.append(time, note);

        if (observation.value != null) {
            const measurement = document.createElement("bdi");
            measurement.className = "badge text-bg-light mt-2 text-wrap text-break";
            measurement.textContent = [valueFormat.format(observation.value), observation.unit].filter(Boolean).join(" ");
            item.append(measurement);
        }

        return item;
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
            status.textContent = saved ? "مشاهده ذخیره شد." : "هنوز مشاهده‌ای برای این گیاه ثبت نشده است.";
        } catch {
            if (version === loadVersion) {
                status.textContent = saved
                    ? "مشاهده ذخیره شد، اما تاریخچه به‌روز نشد."
                    : "دریافت مشاهده‌ها ممکن نشد.";
                retry.classList.remove("d-none");
            }
        }
    }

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
            submit.textContent = "ذخیرهٔ مشاهده";
        }
    });

    loadObservations();
})();
