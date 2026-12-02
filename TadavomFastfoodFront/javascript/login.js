document.addEventListener("DOMContentLoaded", function () {
    "use strict";

    const tabLogin = document.getElementById("tabLogin");
    const tabRegister = document.getElementById("tabRegister");
    const fullNameGroup = document.getElementById("fullNameGroup");
    const confirmPasswordGroup = document.getElementById("confirmPasswordGroup");
    const rememberRow = document.getElementById("rememberRow");
    const formTitle = document.getElementById("formTitle");
    const formSubtitle = document.getElementById("formSubtitle");
    const submitButton = document.getElementById("submitBtn");
    const actionField = document.getElementById("hfActionType");
    const toggleText = document.getElementById("toggleText");

    function attachSwitchEvent() {
        const switchToRegister =
            document.getElementById("btnSwitchToRegister");

        const switchToLogin =
            document.getElementById("btnSwitchToLogin");

        if (switchToRegister) {
            switchToRegister.addEventListener("click", function (event) {
                event.preventDefault();
                showRegisterMode();
            });
        }

        if (switchToLogin) {
            switchToLogin.addEventListener("click", function (event) {
                event.preventDefault();
                showLoginMode();
            });
        }
    }

    function showLoginMode() {
        if (tabLogin && tabRegister) {
            tabLogin.classList.add("border-primary", "text-primary");
            tabLogin.classList.remove(
                "border-transparent",
                "text-on-surface-variant"
            );

            tabRegister.classList.remove(
                "border-primary",
                "text-primary"
            );
            tabRegister.classList.add(
                "border-transparent",
                "text-on-surface-variant"
            );
        }

        if (fullNameGroup) {
            fullNameGroup.classList.add("hidden");
        }

        if (confirmPasswordGroup) {
            confirmPasswordGroup.classList.add("hidden");
        }

        if (rememberRow) {
            rememberRow.classList.remove("hidden");
        }

        if (formTitle) {
            formTitle.textContent = "خوش آمدید";
        }

        if (formSubtitle) {
            formSubtitle.textContent =
                "جهت ثبت سفارش و دسترسی به پنل کاربری وارد شوید";
        }

        if (submitButton) {
            submitButton.value = "ورود به حساب کاربری";
        }

        if (actionField) {
            actionField.value = "login";
        }

        if (toggleText) {
            toggleText.innerHTML =
                'حساب کاربری ندارید؟ ' +
                '<a href="javascript:void(0)" ' +
                'id="btnSwitchToRegister" ' +
                'class="text-primary font-semibold hover:underline mr-1 cursor-pointer">' +
                'ثبت‌نام کنید</a>';

            attachSwitchEvent();
        }
    }

    function showRegisterMode() {
        if (tabLogin && tabRegister) {
            tabRegister.classList.add("border-primary", "text-primary");
            tabRegister.classList.remove(
                "border-transparent",
                "text-on-surface-variant"
            );

            tabLogin.classList.remove("border-primary", "text-primary");
            tabLogin.classList.add(
                "border-transparent",
                "text-on-surface-variant"
            );
        }

        if (fullNameGroup) {
            fullNameGroup.classList.remove("hidden");
        }

        if (confirmPasswordGroup) {
            confirmPasswordGroup.classList.remove("hidden");
        }

        if (rememberRow) {
            rememberRow.classList.add("hidden");
        }

        if (formTitle) {
            formTitle.textContent = "ایجاد حساب کاربری";
        }

        if (formSubtitle) {
            formSubtitle.textContent =
                "اطلاعات خود را برای ثبت‌نام وارد نمایید";
        }

        if (submitButton) {
            submitButton.value = "ثبت‌نام در تداوم";
        }

        if (actionField) {
            actionField.value = "register";
        }

        if (toggleText) {
            toggleText.innerHTML =
                'قبلاً ثبت‌نام کرده‌اید؟ ' +
                '<a href="javascript:void(0)" ' +
                'id="btnSwitchToLogin" ' +
                'class="text-primary font-semibold hover:underline mr-1 cursor-pointer">' +
                'وارد شوید</a>';

            attachSwitchEvent();
        }
    }

    if (tabLogin) {
        tabLogin.addEventListener("click", showLoginMode);
    }

    if (tabRegister) {
        tabRegister.addEventListener("click", showRegisterMode);
    }

    attachSwitchEvent();

    if (actionField && actionField.value === "register") {
        showRegisterMode();
    }

    const togglePasswordButton =
        document.getElementById("togglePassword");

    const passwordInput =
        document.getElementById("password");

    const passwordIcon =
        document.getElementById("passwordIcon");

    if (togglePasswordButton && passwordInput && passwordIcon) {
        togglePasswordButton.addEventListener("click", function (event) {
            event.preventDefault();

            const nextType =
                passwordInput.type === "password"
                    ? "text"
                    : "password";

            passwordInput.type = nextType;
            passwordIcon.textContent =
                nextType === "password"
                    ? "visibility"
                    : "visibility_off";
        });
    }

    if (submitButton) {
        submitButton.addEventListener("click", function (event) {
            const mobileInput = document.getElementById("mobile");
            const confirmPasswordInput =
                document.getElementById("confirmPassword");

            const fullNameInput =
                document.getElementById("fullName");

            const mobile =
                mobileInput ? mobileInput.value.trim() : "";

            const passwordValue =
                passwordInput ? passwordInput.value.trim() : "";

            const isRegister =
                actionField && actionField.value === "register";

            if (!/^09\d{9}$/.test(mobile)) {
                alert(
                    "شماره موبایل باید با 09 شروع شود و 11 رقم باشد."
                );
                event.preventDefault();
                return;
            }

            if (!passwordValue) {
                alert("رمز عبور را وارد کنید.");
                event.preventDefault();
                return;
            }

            if (isRegister) {
                const fullName =
                    fullNameInput ? fullNameInput.value.trim() : "";

                const confirmPassword =
                    confirmPasswordInput
                        ? confirmPasswordInput.value.trim()
                        : "";

                if (!fullName) {
                    alert("نام و نام خانوادگی را وارد کنید.");
                    event.preventDefault();
                    return;
                }

                if (passwordValue !== confirmPassword) {
                    alert(
                        "رمز عبور و تکرار آن با یکدیگر مطابقت ندارند."
                    );
                    event.preventDefault();
                }
            }
        });
    }

    const mainContent = document.querySelector("main");

    if (mainContent) {
        mainContent.style.opacity = "0";
        mainContent.style.transform = "translateY(20px)";

        window.setTimeout(function () {
            mainContent.style.transition =
                "opacity 0.6s ease-out, transform 0.6s ease-out";

            mainContent.style.opacity = "1";
            mainContent.style.transform = "translateY(0)";
        }, 50);
    }
});

function showPage(pageId) {
    switch (pageId) {
        case "home":
            window.location.href = "Homepage.aspx";
            break;
        case "menu":
            window.location.href = "menu.aspx";
            break;
        case "reservation":
            window.location.href = "reservation.aspx";
            break;
        case "aboutus":
            window.location.href = "aboutus.aspx";
            break;
        case "shoppingcart":
        case "shoppingcard":
            window.location.href = "shoppingcart.aspx";
            break;
        case "login":
            window.location.href = "login.aspx";
            break;
        default:
            console.error("صفحه موردنظر پیدا نشد.");
    }
}
