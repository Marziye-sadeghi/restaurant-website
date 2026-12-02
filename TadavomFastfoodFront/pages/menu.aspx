<%@ Page Title="منوی غذا"
    Language="C#"
    MasterPageFile="../Site.Master"
    AutoEventWireup="true"
    CodeBehind="menu.aspx.cs"
    Inherits="TadavomFastfoodFront.pages.menu" %>

<asp:Content ID="HeadContent"
    ContentPlaceHolderID="HeadContent"
    runat="server">

    <link rel="stylesheet" href="<%= ResolveUrl("~/styles/menu.css") %>" />

</asp:Content>

<asp:Content ID="MainContent"
    ContentPlaceHolderID="MainContent"
    runat="server">

    <main id="menu-page"
          data-cart-count="<%= CartCount %>"
          class="pt-[120px] min-h-screen px-margin-page max-w-[1440px] mx-auto w-full"
          dir="rtl">

        <section class="mt-8 mb-8 text-center">
            <h1 class="font-display-lg text-3xl md:text-5xl text-primary font-bold">
                منوی رستوران تداوم
            </h1>

            <p class="font-body-lg text-on-surface-variant mt-2 text-gray-400">
                طعم‌های خاص و به‌یادماندنی که برای شما طراحی شده‌اند
            </p>
        </section>

        <section class="mb-8">
            <div id="category-filters" class="flex flex-wrap justify-center gap-3">
                <button type="button"
                        class="category-filter-btn bg-primary text-white px-5 py-2 rounded-full transition-all"
                        data-category="all">
                    همه
                </button>

                <%= CategoryButtonsHtml %>
            </div>
        </section>

        <asp:Label ID="lblCartMessage"
                   runat="server"
                   Visible="false"
                   EnableViewState="false"
                   role="status"
                   CssClass="block text-center mb-4 text-sm" />

        <div id="menu-items-grid"
             class="grid grid-cols-1 sm:grid-cols-2 md:grid-cols-3 gap-6">

            <asp:Repeater ID="rptProducts"
                          runat="server"
                          OnItemCommand="rptProducts_ItemCommand">
                <ItemTemplate>
                    <div class="menu-item-card bg-surface-container-low rounded-lg p-4 border border-outline-variant/10 group flex flex-col justify-between"
                         data-id='<%# Eval("ProductID") %>'
                         data-category='<%# Eval("CategoryID") %>'
                         data-price='<%# Eval("Price") %>'>

                        <div>
                            <div class="aspect-square overflow-hidden rounded mb-4">
                                <img class="w-full h-full object-cover"
                                     src='<%# GetImageUrl(Eval("ImageURL")) %>'
                                     alt='<%#: Eval("ProductName") %>' />
                            </div>

                            <h3 class="text-lg font-bold text-primary">
                                <%#: Eval("ProductName") %>
                            </h3>
                        </div>

                        <div class="flex justify-between items-center mt-4">
                            <span class="text-primary">
                                <%# FormatPrice(Eval("Price")) %> تومان
                            </span>

                            <asp:LinkButton ID="btnAddToCart"
                                            runat="server"
                                            CausesValidation="false"
                                            CommandName="AddToCart"
                                            CommandArgument='<%# Eval("ProductID") %>'
                                            CssClass="add-to-cart-btn material-symbols-outlined bg-primary/10 text-primary p-2 rounded transition-transform"
                                            ToolTip="افزودن به سبد خرید">
                                add_shopping_cart
                            </asp:LinkButton>
                        </div>
                    </div>
                </ItemTemplate>
            </asp:Repeater>

        </div>
    </main>

    <script src="<%= ResolveUrl("~/javascript/menu.js") %>"></script>

</asp:Content>
