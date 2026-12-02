<%@ Page Title="ورود و ثبت‌نام"
    Language="C#"
    MasterPageFile="../Site.Master"
    AutoEventWireup="true"
    EnableSessionState="true"
    CodeBehind="login.aspx.cs"
    Inherits="TadavomFastfoodFront.pages.login" %>

<asp:Content ID="HeadContent"
    ContentPlaceHolderID="HeadContent"
    runat="server">

    <link rel="stylesheet"
          href="<%= ResolveUrl("~/styles/login.css") %>" />

    <script src="<%= ResolveUrl("~/javascript/login.js") %>"
            defer></script>
</asp:Content>

<asp:Content ID="MainContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <main class="pt-[120px] min-h-screen flex items-center justify-center px-margin-page max-w-[1440px] mx-auto w-full mb-section-gap"
          dir="rtl">

        <div class="w-full max-w-[450px] bg-surface-container-high rounded-lg p-stack-lg border border-primary/10 shadow-2xl">

            <asp:Label ID="lblMessage"
                       runat="server"
                       Visible="false"
                       EnableViewState="false"
                       CssClass="block mb-4 p-3 rounded text-center text-sm font-semibold" />

            <div class="flex border-b border-outline-variant/30 mb-6">
                <button type="button"
                        id="tabLogin"
                        class="flex-1 py-3 text-center font-headline-sm border-b-2 border-primary text-primary transition-all">
                    ورود به حساب
                </button>

                <button type="button"
                        id="tabRegister"
                        class="flex-1 py-3 text-center font-headline-sm border-b-2 border-transparent text-on-surface-variant hover:text-primary transition-all">
                    ثبت‌نام جدید
                </button>
            </div>

            <div class="text-center mb-stack-lg">
                <h1 id="formTitle"
                    class="font-display-lg text-headline-md text-primary">
                    خوش آمدید
                </h1>

                <p id="formSubtitle"
                   class="font-body-md text-body-md text-on-surface-variant mt-1">
                    جهت ثبت سفارش و دسترسی به پنل کاربری وارد شوید
                </p>
            </div>

            <div id="loginForm"
                 class="space-y-stack-md">

                <div id="fullNameGroup"
                     class="hidden flex flex-col gap-2 group transition-transform duration-200">

                    <label for="fullName"
                           class="font-label-caps text-label-caps text-on-surface-variant text-right">
                        نام و نام خانوادگی
                    </label>

                    <div class="relative flex items-center">
                        <asp:TextBox ID="fullName"
                                     runat="server"
                                     ClientIDMode="Static"
                                     MaxLength="100"
                                     CssClass="w-full bg-surface-container border border-outline-variant/30 rounded pl-12 pr-4 py-3 text-on-surface focus:border-primary focus:ring-0 text-right"
                                     placeholder="علی محمدی"
                                     dir="rtl" />

                        <span class="material-symbols-outlined absolute left-4 text-on-surface-variant/60">
                            person
                        </span>
                    </div>
                </div>

                <div class="flex flex-col gap-2 group transition-transform duration-200">
                    <label for="mobile"
                           class="font-label-caps text-label-caps text-on-surface-variant text-right">
                        شماره موبایل
                    </label>

                    <div class="relative flex items-center">
                        <asp:TextBox ID="mobile"
                                     runat="server"
                                     ClientIDMode="Static"
                                     TextMode="Phone"
                                     MaxLength="11"
                                     CssClass="w-full bg-surface-container border border-outline-variant/30 rounded pl-12 pr-4 py-3 text-on-surface focus:border-primary focus:ring-0 text-left"
                                     placeholder="0912XXXXXXX"
                                     dir="ltr" />

                        <span class="material-symbols-outlined absolute left-4 text-on-surface-variant/60">
                            smartphone
                        </span>
                    </div>
                </div>

                <div class="flex flex-col gap-2 group transition-transform duration-200">
                    <label for="password"
                           class="font-label-caps text-label-caps text-on-surface-variant text-right">
                        رمز عبور
                    </label>

                    <div class="relative flex items-center">
                        <asp:TextBox ID="password"
                                     runat="server"
                                     ClientIDMode="Static"
                                     TextMode="Password"
                                     MaxLength="100"
                                     CssClass="w-full bg-surface-container border border-outline-variant/30 rounded pl-12 pr-12 py-3 text-on-surface focus:border-primary focus:ring-0 text-left"
                                     placeholder="••••••••"
                                     dir="ltr" />

                        <span class="material-symbols-outlined absolute left-4 text-on-surface-variant/60">
                            lock
                        </span>

                        <button type="button"
                                id="togglePassword"
                                class="absolute right-4 flex items-center justify-center text-on-surface-variant/60 hover:text-primary transition-colors">
                            <span id="passwordIcon"
                                  class="material-symbols-outlined">
                                visibility
                            </span>
                        </button>
                    </div>
                </div>

                <div id="confirmPasswordGroup"
                     class="hidden flex flex-col gap-2 group transition-transform duration-200">

                    <label for="confirmPassword"
                           class="font-label-caps text-label-caps text-on-surface-variant text-right">
                        تکرار رمز عبور
                    </label>

                    <div class="relative flex items-center">
                        <asp:TextBox ID="confirmPassword"
                                     runat="server"
                                     ClientIDMode="Static"
                                     TextMode="Password"
                                     MaxLength="100"
                                     CssClass="w-full bg-surface-container border border-outline-variant/30 rounded pl-12 pr-4 py-3 text-on-surface focus:border-primary focus:ring-0 text-left"
                                     placeholder="••••••••"
                                     dir="ltr" />

                        <span class="material-symbols-outlined absolute left-4 text-on-surface-variant/60">
                            lock_reset
                        </span>
                    </div>
                </div>

            </div>

            <div id="rememberRow"
                 class="flex flex-row-reverse justify-between items-center my-stack-md">

                <label class="flex flex-row-reverse items-center gap-2 cursor-pointer select-none">
                    <asp:CheckBox ID="rememberMe"
                                  runat="server"
                                  ClientIDMode="Static"
                                  CssClass="rounded bg-surface-container border-outline-variant/30 text-primary focus:ring-0 focus:ring-offset-0 w-4 h-4" />

                    <span class="font-body-md text-body-sm text-on-surface-variant">
                        مرا به خاطر بسپار
                    </span>
                </label>
            </div>

            <asp:HiddenField ID="hfActionType"
                             runat="server"
                             ClientIDMode="Static"
                             Value="login" />

            <asp:Button ID="submitBtn"
                        runat="server"
                        ClientIDMode="Static"
                        OnClick="submitBtn_Click"
                        CssClass="w-full py-3 bg-primary text-on-primary-container font-headline-sm text-body-lg rounded hover:bg-surface-tint transition-all active:opacity-80 cursor-pointer mt-4"
                        Text="ورود به حساب کاربری" />

            <div class="mt-stack-lg pt-6 border-t border-outline-variant/20 text-center">
                <p id="toggleText"
                   class="font-body-md text-body-md text-on-surface-variant">
                    حساب کاربری ندارید؟
                    <a href="javascript:void(0)"
                       id="btnSwitchToRegister"
                       class="text-primary font-semibold hover:underline mr-1 cursor-pointer">
                        ثبت‌نام کنید
                    </a>
                </p>
            </div>

        </div>
    </main>
</asp:Content>
