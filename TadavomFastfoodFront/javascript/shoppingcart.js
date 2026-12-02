(function () {
    "use strict";

    document.addEventListener("DOMContentLoaded", function () {
        initializeDrawer();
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
            if (drawer) {
                drawer.classList.toggle("translate-x-full");
            }

            if (overlay) {
                overlay.classList.toggle("hidden");
            }
        }

        if (openButton) {
            openButton.addEventListener("click", toggleDrawer);
        }

        if (closeButton) {
            closeButton.addEventListener("click", toggleDrawer);
        }

        if (overlay) {
            overlay.addEventListener("click", toggleDrawer);
        }
    }

    function updateHeaderCartCount() {
        const page = document.getElementById("shopping-cart-page");
        const cartCount = document.getElementById("cart-count");

        if (!page || !cartCount) {
            return;
        }

        const count = Number(page.dataset.cartCount || 0);

        cartCount.textContent = Number.isFinite(count)
            ? count.toLocaleString("fa-IR")
            : "۰";
    }
}());
