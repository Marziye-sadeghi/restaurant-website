<%@ Page Title="سبد خرید"
    Language="C#"
    MasterPageFile="../Site.Master"
    AutoEventWireup="true"
    EnableSessionState="true"
    CodeBehind="shoppingcart.aspx.cs"
    Inherits="TadavomFastfoodFront.pages.shoppingcart" %>

<asp:Content ID="HeadContent"
    ContentPlaceHolderID="HeadContent"
    runat="server">

    <link rel="stylesheet"
          href="<%= ResolveUrl("~/styles/shoppingcart.css") %>" />

</asp:Content>

<asp:Content ID="MainContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <main id="shopping-cart-page"
          data-cart-count="<%= CartCount %>"
          class="pt-[100px] min-h-screen px-margin-page max-w-[1440px] mx-auto w-full"
          dir="rtl">

        <section class="mt-stack-lg mb-stack-lg">
            <h1 class="font-display-lg text-display-lg-mobile md:text-display-lg text-primary text-center">
                سبد خرید شما
            </h1>

            <p class="font-body-lg text-body-lg text-on-surface-variant text-center mt-2">
                مروری بر انتخاب‌های شما در رستوران تداوم
            </p>
        </section>

        <asp:Label ID="lblCartError"
                   runat="server"
                   Visible="false"
                   EnableViewState="false"
                   CssClass="block w-full rounded border border-red-300 bg-red-50 p-3 text-center text-red-700 mb-4 break-words" />

        <asp:Label ID="lblOrderSuccess"
                   runat="server"
                   Visible="false"
                   CssClass="block rounded border border-green-300 bg-green-50 p-3 text-center text-green-700 mb-4" />

        <div class="grid grid-cols-1 lg:grid-cols-12 gap-stack-lg items-start">

            <div class="lg:col-span-8 space-y-stack-md">

                <asp:Panel ID="pnlEmptyCart"
                           runat="server"
                           Visible="false"
                           CssClass="text-center text-gray-400 py-8">
                    <p class="mb-4">سبد خرید شما در حال حاضر خالی است.</p>

                    <a href="menu.aspx"
                       class="inline-block px-5 py-2 rounded bg-primary text-white">
                        مشاهده منو
                    </a>
                </asp:Panel>

                <asp:Repeater ID="rptCartItems"
                              runat="server"
                              OnItemCommand="rptCartItems_ItemCommand">
                    <ItemTemplate>
                        <div class="bg-surface-container-low rounded-lg p-stack-md flex flex-row gap-stack-md border border-outline-variant/10 hover:border-primary/20 transition-all group text-right w-full">

                            <div class="flex-grow flex flex-col justify-between">
                                <div class="flex flex-row justify-between items-start">
                                    <asp:LinkButton ID="btnRemove"
                                                    runat="server"
                                                    CausesValidation="false"
                                                    CommandName="Remove"
                                                    CommandArgument='<%# Eval("ProductID") %>'
                                                    CssClass="material-symbols-outlined text-on-surface-variant hover:text-error transition-colors"
                                                    ToolTip="حذف محصول">
                                        close
                                    </asp:LinkButton>

                                    <div>
                                        <h3 class="font-headline-sm text-headline-sm text-primary">
                                            <%#: Eval("ProductName") %>
                                        </h3>
                                    </div>
                                </div>

                                <div class="flex flex-row justify-between items-center mt-4">
                                    <span class="font-headline-sm text-headline-sm text-primary">
                                        <%# FormatPrice(Eval("ItemTotal")) %> تومان
                                    </span>

                                    <div class="flex flex-row items-center gap-stack-md bg-surface-container rounded-full px-3 py-1">
                                        <asp:LinkButton ID="btnDecrease"
                                                        runat="server"
                                                        CausesValidation="false"
                                                        CommandName="Decrease"
                                                        CommandArgument='<%# Eval("ProductID") %>'
                                                        CssClass="material-symbols-outlined text-primary text-body-lg"
                                                        ToolTip="کاهش تعداد">
                                            remove
                                        </asp:LinkButton>

                                        <span class="font-body-lg text-body-lg text-on-surface w-6 text-center">
                                            <%# FormatQuantity(Eval("Quantity")) %>
                                        </span>

                                        <asp:LinkButton ID="btnIncrease"
                                                        runat="server"
                                                        CausesValidation="false"
                                                        CommandName="Increase"
                                                        CommandArgument='<%# Eval("ProductID") %>'
                                                        CssClass="material-symbols-outlined text-primary text-body-lg"
                                                        ToolTip="افزایش تعداد">
                                            add
                                        </asp:LinkButton>
                                    </div>
                                </div>
                            </div>

                            <div class="w-24 h-24 md:w-32 md:h-32 flex-shrink-0 gallery-frame overflow-hidden rounded">
                                <img class="w-full h-full object-cover group-hover:scale-110 transition-transform duration-500"
                                     src='<%# GetImageUrl(Eval("ImageURL")) %>'
                                     alt='<%#: Eval("ProductName") %>' />
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>

            </div>

            <div class="lg:col-span-4 lg:sticky lg:top-28">
                <div class="bg-surface-container-high rounded-lg p-stack-lg border border-primary/10 shadow-lg">

                    <h2 class="font-headline-sm text-headline-sm text-primary mb-stack-md border-b border-outline-variant/20 pb-4">
                        اطلاعات ثبت سفارش
                    </h2>

                    <div class="space-y-4 mb-stack-lg">

                        <div>
                            <label class="block mb-2 text-sm text-on-surface-variant"
                                   for="<%= ddlDeliveryMethod.ClientID %>">
                                روش تحویل
                            </label>

                            <asp:DropDownList ID="ddlDeliveryMethod"
                                              runat="server"
                                              CssClass="w-full rounded border border-outline-variant bg-surface-container px-3 py-2 text-on-surface">
                                <asp:ListItem Text="ارسال به آدرس"
                                              Value="ارسال به آدرس"
                                              Selected="True" />
                                <asp:ListItem Text="تحویل حضوری"
                                              Value="تحویل حضوری" />
                            </asp:DropDownList>
                        </div>

                        <div>
                            <label class="block mb-2 text-sm text-on-surface-variant"
                                   for="<%= txtAddress.ClientID %>">
                                آدرس تحویل
                            </label>

                            <asp:TextBox ID="txtAddress"
                                         runat="server"
                                         TextMode="MultiLine"
                                         Rows="3"
                                         MaxLength="500"
                                         CssClass="w-full rounded border border-outline-variant bg-surface-container px-3 py-2 text-on-surface"
                                         placeholder="آدرس کامل را وارد کنید" />
                        </div>

                        <div>
                            <label class="block mb-2 text-sm text-on-surface-variant"
                                   for="<%= ddlDeliveryTime.ClientID %>">
                                زمان تقریبی تحویل
                            </label>

                            <asp:DropDownList ID="ddlDeliveryTime"
                                              runat="server"
                                              CssClass="w-full rounded border border-outline-variant bg-surface-container px-3 py-2 text-on-surface">
                                <asp:ListItem Text="حدود ۴۵ دقیقه"
                                              Value="45" />
                                <asp:ListItem Text="حدود ۶۰ دقیقه"
                                              Value="60"
                                              Selected="True" />
                                <asp:ListItem Text="حدود ۹۰ دقیقه"
                                              Value="90" />
                            </asp:DropDownList>
                        </div>

                        <div>
                            <label class="block mb-2 text-sm text-on-surface-variant"
                                   for="<%= ddlPaymentMethod.ClientID %>">
                                روش پرداخت
                            </label>

                            <asp:DropDownList ID="ddlPaymentMethod"
                                              runat="server"
                                              CssClass="w-full rounded border border-outline-variant bg-surface-container px-3 py-2 text-on-surface">
                                <asp:ListItem Text="پرداخت در محل"
                                              Value="پرداخت در محل"
                                              Selected="True" />
                                <asp:ListItem Text="پرداخت آنلاین"
                                              Value="پرداخت آنلاین" />
                            </asp:DropDownList>
                        </div>

                        <div>
                            <label class="block mb-2 text-sm text-on-surface-variant"
                                   for="<%= txtCouponCode.ClientID %>">
                                کد تخفیف
                            </label>

                            <asp:TextBox ID="txtCouponCode"
                                         runat="server"
                                         MaxLength="50"
                                         CssClass="w-full rounded border border-outline-variant bg-surface-container px-3 py-2 text-on-surface"
                                         placeholder="اختیاری" />
                        </div>

                    </div>

                    <h2 class="font-headline-sm text-headline-sm text-primary mb-stack-md border-b border-outline-variant/20 pb-4">
                        خلاصه سفارش
                    </h2>

                    <div class="space-y-4 mb-stack-lg">
                        <div class="flex flex-row justify-between">
                            <span class="font-body-md text-body-md text-on-surface-variant">
                                جمع اقلام
                            </span>

                            <asp:Label ID="lblSubtotalPrice"
                                       runat="server"
                                       CssClass="font-body-md text-body-md text-on-surface" />
                        </div>

                        <div class="flex flex-row justify-between">
                            <span class="font-body-md text-body-md text-on-surface-variant">
                                حق سرویس و مالیات (۹٪)
                            </span>

                            <asp:Label ID="lblTaxPrice"
                                       runat="server"
                                       CssClass="font-body-md text-body-md text-on-surface" />
                        </div>

                        <div class="flex flex-row justify-between">
                            <span class="font-body-md text-body-md text-on-surface-variant">
                                هزینه ارسال
                            </span>

                            <span class="font-body-md text-body-md text-on-surface text-green-500">
                                رایگان
                            </span>
                        </div>
                    </div>

                    <div class="flex flex-row justify-between items-center pt-4 border-t border-primary/20 mb-stack-lg">
                        <span class="font-headline-sm text-headline-sm text-primary">
                            مبلغ قابل پرداخت
                        </span>

                        <asp:Label ID="lblTotalPrice"
                                   runat="server"
                                   CssClass="font-headline-sm text-headline-sm text-primary" />
                    </div>

                    <asp:Button ID="btnCheckout"
                                runat="server"
                                Text="ثبت نهایی سفارش"
                                CausesValidation="false"
                                OnClick="btnCheckout_Click"
                                OnClientClick="return confirm('سفارش با اطلاعات واردشده ثبت شود؟');"
                                CssClass="w-full cursor-pointer py-4 bg-primary text-on-primary-container font-headline-sm rounded hover:bg-surface-tint transition-all active:opacity-80" />

                    <p class="font-body-md text-body-md text-on-surface-variant text-center mt-stack-md">
                        مبلغ نهایی هنگام ثبت، مجدداً در سرور محاسبه می‌شود.
                    </p>
                </div>
            </div>
        </div>

        <section class="mt-section-gap mb-section-gap">
            <div class="flex flex-row justify-between items-end mb-stack-lg">
                <h2 class="font-display-lg text-display-lg-mobile md:text-headline-md text-primary">
                    پیشنهاد سرآشپز برای شما
                </h2>

                <a class="text-primary font-label-caps text-label-caps flex items-center gap-1"
                   href="menu.aspx">
                    مشاهده همه
                    <span class="material-symbols-outlined text-[16px]">
                        chevron_left
                    </span>
                </a>
            </div>

            <div class="grid grid-cols-2 md:grid-cols-4 gap-stack-md">
                <asp:LinkButton ID="btnSuggestedItem"
                                runat="server"
                                CausesValidation="false"
                                CommandArgument="1"
                                OnCommand="SuggestedItem_Command"
                                CssClass="suggested-item bg-surface-container-low rounded p-2 border border-outline-variant/10 group cursor-pointer text-right">

                    <div class="aspect-square gallery-frame overflow-hidden rounded mb-3">
                        <img class="w-full h-full object-cover group-hover:scale-105 transition-transform duration-500"
                             src="https://lh3.googleusercontent.com/aida-public/AB6AXuDxD6WN5xHx4Fez7845KUgax-K7YHRZQUHoqctaYQJqkGWm6WXXqPu_u3sjwBvAaPvhTW-zfbpNfjLzfwVNhUzRp7Bs3ydo1jnnUXwb73bz63EG9ii9JpKZDo4SwTMVX1Pc5b1RtV8xyuzzSLFM387zEkB_a95Sxo6J0hIRV1k1LcEenPxEit2i8P-bE_N8wefxB7xAjS6c8SE-cxaLCfR1--k5NP6KHj61RjhR7SMCBEusYeN2VQTE"
                             alt="پیشنهاد سرآشپز" />
                    </div>

                    <h4 class="font-body-lg text-body-lg text-primary">
                        افزودن پیشنهاد سرآشپز
                    </h4>

                    <p class="font-body-md text-body-md text-on-surface-variant">
                        برای افزودن کلیک کنید
                    </p>
                </asp:LinkButton>
            </div>
        </section>

    </main>

    <script src="<%= ResolveUrl("~/javascript/shoppingcart.js") %>"></script>

</asp:Content>
