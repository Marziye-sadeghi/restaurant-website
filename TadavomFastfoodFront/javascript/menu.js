


(function () {
    "use strict";

    document.addEventListener("DOMContentLoaded", function () {
        initializeDrawer();
        initializeHeaderButtons();
        initializeCategoryFilters();
        updateHeaderCartCount();
    });

    function initializeDrawer() {
        const drawer = document.getElementById("side-drawer");
        const overlay = document.getElementById("drawer-overlay");
        const openButton =
            document.getElementById("drawer-toggle") ||
            document.querySelector(".header-hamburger-btn") ||
            document.getElementById("hamburger-menu");
        const closeButton = document.getElementById("drawer-close");

        function toggleDrawer() {
            if (drawer) drawer.classList.toggle("translate-x-full");
            if (overlay) overlay.classList.toggle("hidden");
        }

        if (openButton) openButton.addEventListener("click", toggleDrawer);
        if (closeButton) closeButton.addEventListener("click", toggleDrawer);
        if (overlay) overlay.addEventListener("click", toggleDrawer);
    }

    function initializeHeaderButtons() {
        const registerButton =
            document.getElementById("register-btn") ||
            document.querySelector(".register-button");

        if (registerButton) {
            registerButton.addEventListener("click", function () {
                window.location.href = "auth.aspx";
            });
        }
    }

    function initializeCategoryFilters() {
        const filterButtons = document.querySelectorAll(".category-filter-btn");
        const productCards = document.querySelectorAll(".menu-item-card");

        filterButtons.forEach(function (button) {
            button.addEventListener("click", function () {
                const selectedCategory = this.dataset.category;

                filterButtons.forEach(function (item) {
                    item.classList.remove("bg-primary", "text-white");
                    item.classList.add("bg-surface-container-low", "text-primary");
                });

                this.classList.remove("bg-surface-container-low", "text-primary");
                this.classList.add("bg-primary", "text-white");

                productCards.forEach(function (card) {
                    const shouldShow =
                        selectedCategory === "all" ||
                        card.dataset.category === selectedCategory;

                    card.classList.toggle("hidden", !shouldShow);
                });
            });
        });
    }

    function updateHeaderCartCount() {
        const page = document.getElementById("menu-page");
        const cartCount = document.getElementById("cart-count");

        if (!page || !cartCount) return;

        const count = Number(page.dataset.cartCount || 0);
        cartCount.textContent = Number.isFinite(count)
            ? count.toLocaleString("fa-IR")
            : "۰";
    }
}());

