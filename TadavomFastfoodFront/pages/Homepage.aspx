<%@ Page Title="خانه" Language="C#" MasterPageFile="../Site.Master" AutoEventWireup="true" CodeBehind="Homepage.aspx.cs" Inherits="TadavomFastfoodFront.pages.Homepage" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
    <link rel="stylesheet" href="../styles/Homepage.css"/>
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <main class="w-full overflow-x-hidden">
        
        <section class="relative min-h-screen flex items-center justify-center bg-cover bg-center px-margin-page" style="background-image: linear-gradient(to top, rgba(19,19,19,1), rgba(19,19,19,0.5)), url('https://lh3.googleusercontent.com/aida-public/AB6AXuDxD6WN5xHx4Fez7845KUgax-K7YHRZQUHoqctaYQJqkGWm6WXXqPu_u3sjwBvAaPvhTW-zfbpNfjLzfwVNhUzRp7Bs3ydo1jnnUXwb73bz63EG9ii9JpKZDo4SwTMVX1Pc5b1RtV8xyuzzSLFM387zEkB_a95Sxo6J0hIRV1k1LcEenPxEit2i8P-bE_N8wefxB7xAjS6c8SE-cxaLCfR1--k5NP6KHj61RjhR7SMCBEusYeN2VQTE');">
            <div class="text-center max-w-3xl space-y-stack-md mt-[80px]">
                <span class="font-label-caps text-label-caps text-primary tracking-widest">طعم ماندگار و اصیل</span>
                <h1 class="font-display-lg text-4xl md:text-6xl text-on-surface">به رستوران تداوم خوش آمدید</h1>
                <p class="font-body-lg text-body-lg text-on-surface-variant max-w-xl mx-auto">ما با استفاده از تازه‌ترین مواد اولیه و دستور پخت‌های انحصاری، تجربه‌ای فراموش‌نشدنی از فست‌فود و غذاهای مدرن را برای شما خلق می‌کنیم.</p>
                <div class="flex flex-row-reverse justify-center gap-stack-md pt-4">
                  
                    <a href="menu.aspx" class="px-8 py-3 bg-primary text-on-primary-container font-headline-sm text-body-md rounded hover:bg-surface-tint transition-all">مشاهده منو</a>

                    <a href="reservation.aspx" class="px-8 py-3 border border-outline text-on-surface font-headline-sm text-body-md rounded hover:bg-surface-container-high transition-all">رزرو آنلاین میز</a>
                </div>
            </div>
        </section>

      
        <section class="py-section-gap px-margin-page max-w-[1440px] mx-auto grid grid-cols-1 md:grid-cols-3 gap-gutter-grid">
            <div class="bg-surface-container-low p-stack-lg rounded border border-outline-variant/10 text-center space-y-3">
                <span class="material-symbols-outlined text-primary text-4xl">restaurant</span>
                <h3 class="font-headline-sm text-headline-sm text-primary">کیفیت بی‌نظیر</h3>
                <p class="font-body-md text-body-md text-on-surface-variant">انتخاب روزانه بهترین و مرغوب‌ترین مواد غذایی زیر نظر سرآشپز.</p>
            </div>
            <div class="bg-surface-container-low p-stack-lg rounded border border-outline-variant/10 text-center space-y-3">
                <span class="material-symbols-outlined text-primary text-4xl">local_shipping</span>
                <h3 class="font-headline-sm text-headline-sm text-primary">ارسال سریع</h3>
                <p class="font-body-md text-body-md text-on-surface-variant">تحویل داغ و سریع غذاها در بسته‌بندی‌های کاملاً بهداشتی.</p>
            </div>
            <div class="bg-surface-container-low p-stack-lg rounded border border-outline-variant/10 text-center space-y-3">
                <span class="material-symbols-outlined text-primary text-4xl">local_cafe</span>
                <h3 class="font-headline-sm text-headline-sm text-primary">محیطی آرام</h3>
                <p class="font-body-md text-body-md text-on-surface-variant">فضایی دلنشین، مدرن و استاندارد برای دورهمی‌های صمیمانه شما.</p>
            </div>
        </section>
    </main>
    <script src="../javascript/Homepage.js"></script>
</asp:Content>