(() => {
    document.querySelectorAll("[data-plant-thumb]").forEach(image => {
        const showFallback = () => {
            image.classList.add("d-none");
            image.nextElementSibling?.classList.remove("d-none");
            image.parentElement?.setAttribute("aria-hidden", "true");
        };
        image.addEventListener("error", showFallback, { once: true });
        if (image.complete && image.naturalWidth === 0) showFallback();
    });
})();
