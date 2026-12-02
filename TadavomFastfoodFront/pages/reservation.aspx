<%@ Page Title="رزرو میز" Language="C#" MasterPageFile="../Site.Master" AutoEventWireup="true" CodeBehind="reservation.aspx.cs" Inherits="TadavomFastfoodFront.pages.reservation" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
   
    <link rel="stylesheet" href="../styles/reservation.css"/>
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <main class="pt-[100px] min-h-screen px-margin-page max-w-[800px] mx-auto w-full">
        <section class="mt-stack-lg mb-stack-lg text-center">
            <h1 class="font-display-lg text-display-lg-mobile md:text-display-lg text-primary">رزرو آنلاین میز</h1>
            <p class="font-body-lg text-body-lg text-on-surface-variant mt-2">لحظاتی خوش و آرام را در جزییات بی‌نظیر تداوم تجربه کنید</p>
        </section>

       
        <div class="bg-surface-container-high rounded-lg p-stack-lg border border-primary/10 shadow-xl mb-section-gap">
            
            <div class="grid grid-cols-1 md:grid-cols-2 gap-stack-md mb-stack-md">
                <div class="flex flex-col gap-2">
                    <label class="font-label-caps text-label-caps text-on-surface-variant text-right">نام و نام خانوادگی</label>
                    <asp:TextBox ID="txtFullName" runat="server" CssClass="w-full bg-surface-container border border-outline-variant/30 rounded px-4 py-3 text-on-surface focus:border-primary focus:ring-0 text-right" placeholder="مثال: علی محمدی"></asp:TextBox>
                </div>
                <div class="flex flex-col gap-2">
                    <label class="font-label-caps text-label-caps text-on-surface-variant text-right">شماره تماس</label>
                    <asp:TextBox ID="txtPhone" runat="server" type="tel" CssClass="w-full bg-surface-container border border-outline-variant/30 rounded px-4 py-3 text-on-surface focus:border-primary focus:ring-0 text-left" placeholder="0912XXXXXXX" dir="ltr"></asp:TextBox>
                </div>
            </div>

            <div class="grid grid-cols-1 md:grid-cols-2 gap-stack-md mb-stack-lg">
                <div class="flex flex-col gap-2">
                    <label class="font-label-caps text-label-caps text-on-surface-variant text-right">تعداد نفرات</label>
                    <asp:DropDownList ID="ddlGuests" runat="server" CssClass="w-full bg-surface-container border border-outline-variant/30 rounded px-4 py-3 text-on-surface focus:border-primary focus:ring-0 text-right">
                        <asp:ListItem Value="1">۱ نفر</asp:ListItem>
                        <asp:ListItem Value="2" Selected="True">۲ نفر</asp:ListItem>
                        <asp:ListItem Value="4">۴ نفر</asp:ListItem>
                        <asp:ListItem Value="6">۶ نفر</asp:ListItem>
                        <asp:ListItem Value="6+">بیش از ۶ نفر</asp:ListItem>
                    </asp:DropDownList>
                </div>
                <div class="flex flex-col gap-2">
                    <label class="font-label-caps text-label-caps text-on-surface-variant text-right">تاریخ رزرو</label>
                    <asp:TextBox ID="txtDate" runat="server" type="date" CssClass="w-full bg-surface-container border border-outline-variant/30 rounded px-4 py-3 text-on-surface focus:border-primary focus:ring-0 text-center"></asp:TextBox>
                </div>
            </div>

            <div class="flex flex-col gap-2 mb-stack-lg">
                <label class="font-label-caps text-label-caps text-on-surface-variant text-right">ساعت حضور</label>
                <div id="time-slots-container" class="grid grid-cols-1 sm:grid-cols-3 gap-3">
                    <button type="button" data-time="12:00 - 14:00" onclick="setTimeSlot(this)" class="border border-outline-variant rounded p-3 text-on-surface hover:border-primary transition-colors text-center">۱۲:۰۰ الی ۱۴:۰۰</button>
                    <button type="button" data-time="19:00 - 21:00" onclick="setTimeSlot(this)" class="border border-outline-variant rounded p-3 text-on-surface hover:border-primary transition-colors text-center">۱۹:۰۰ الی ۲۱:۰۰</button>
                    <button type="button" data-time="21:00 - 23:00" onclick="setTimeSlot(this)" class="border border-outline-variant rounded p-3 text-on-surface hover:border-primary transition-colors text-center">۲۱:۰۰ الی ۲۳:۰۰</button>
                </div>
            
                <asp:HiddenField ID="hfSelectedTime" runat="server" ClientIDMode="Static" />
            </div>

            <div class="flex flex-col gap-2 mb-stack-lg">
                <label class="font-label-caps text-label-caps text-on-surface-variant text-right">توضیحات بیشتر (اختیاری)</label>
                <asp:TextBox ID="txtNotes" runat="server" TextMode="MultiLine" Rows="4" CssClass="w-full bg-surface-container border border-outline-variant/30 rounded px-4 py-3 text-on-surface focus:border-primary focus:ring-0 text-right" placeholder="اگر درخواست خاصی دارید (مانند صندلی کودک یا جشن تولد) بنویسید..."></asp:TextBox>
            </div>

           
            <asp:Button ID="submit_btn" runat="server" ClientIDMode="Static" OnClick="btnSubmit_Click" Text="ثبت و درخواست رزرو میز" CssClass="w-full py-4 bg-primary text-on-primary-container font-headline-sm rounded hover:bg-surface-tint transition-all active:opacity-80 cursor-pointer" />
        </div>
    </main>

    <script src="../javascript/reservation.js"></script>
</asp:Content>