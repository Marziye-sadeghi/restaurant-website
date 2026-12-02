<%@ Page Title="درباره ما" Language="C#" MasterPageFile="../Site.Master" AutoEventWireup="true" CodeBehind="aboutus.aspx.cs" Inherits="TadavomFastfoodFront.pages.aboutus" %>

<asp:Content ID="HeadContent" ContentPlaceHolderID="HeadContent" runat="server">
    
    <link rel="stylesheet" href="../styles/aboutus.css"/>
</asp:Content>

<asp:Content ID="MainContent" ContentPlaceHolderID="MainContent" runat="server">
    <main class="pt-[100px] min-h-screen px-margin-page max-w-[1440px] mx-auto w-full">
       
        <section class="mt-stack-lg mb-section-gap text-center max-w-2xl mx-auto">
            <h1 class="font-display-lg text-display-lg-mobile md:text-display-lg text-primary">داستان اصالت تداوم</h1>
            <p class="font-body-lg text-body-lg text-on-surface-variant mt-4 leading-relaxed">
                رستوران تداوم از سال‌ها پیش با هدف ارتقای سطح کیفی فست‌فود و غذاهای مدرن، با تکیه بر طعم‌های انحصاری و استفاده از مرغوب‌ترین مواد اولیه روز، فعالیت خود را آغاز نمود. هنر ما، تداوم بخشیدن به کیفیت است.
            </p>
        </section>

       
        <section class="grid grid-cols-1 md:grid-cols-2 gap-stack-lg items-center mb-section-gap">
            <div class="space-y-stack-md order-2 md:order-1">
                <h2 class="font-display-lg text-headline-md text-primary text-right">چرا رستوران تداوم؟</h2>
                <p class="font-body-md text-body-md text-on-surface-variant leading-relaxed text-right">
                    در تداوم، تمامی زنجیره تأیید و آماده‌سازی مواد اولیه با نظارت مستقیم سرآشپزهای بین‌المللی انجام می‌گیرد. ما معتقدیم مشتریان ما شایسته چشیدن بهترین‌ها هستند، از این رو محیطی آرام، مجلل و مطابق با بالاترین استانداردهای بهداشتی جهانی فراهم آورده‌ایم تا لحظاتی فراموش‌نشدنی را برای شما رقم بزنیم.
                </p>
                <div class="pt-4 flex flex-row-reverse gap-4">
                    <div class="flex items-center gap-2 text-primary">
                        <span class="material-symbols-outlined">verified</span>
                        <span class="font-label-caps text-label-caps">تضمین کیفیت مواد</span>
                    </div>
                    <div class="flex items-center gap-2 text-primary">
                        <span class="material-symbols-outlined">workspace_premium</span>
                        <span class="font-label-caps text-label-caps">سرآشپزهای مجرب</span>
                    </div>
                </div>
            </div>
           
            <div class="gallery-frame overflow-hidden rounded-lg order-1 md:order-2 h-[350px]">
                <img class="w-full h-full object-cover hover:scale-105 transition-transform duration-700" src="https://lh3.googleusercontent.com/aida-public/AB6AXuDxD6WN5xHx4Fez7845KUgax-K7YHRZQUHoqctaYQJqkGWm6WXXqPu_u3sjwBvAaPvhTW-zfbpNfjLzfwVNhUzRp7Bs3ydo1jnnUXwb73bz63EG9ii9JpKZDo4SwTMVX1Pc5b1RtV8xyuzzSLFM387zEkB_a95Sxo6J0hIRV1k1LcEenPxEit2i8P-bE_N8wefxB7xAjS6c8SE-cxaLCfR1--k5NP6KHj61RjhR7SMCBEusYeN2VQTE" alt="فضای رستوران تداوم"/>
            </div>
        </section>

       
        <section class="bg-surface-container-low rounded-lg p-stack-lg border border-outline-variant/10 grid grid-cols-1 md:grid-cols-3 gap-gutter-grid text-center mb-section-gap">
            <div class="space-y-2">
                <span class="material-symbols-outlined text-primary text-3xl">schedule</span>
                <h4 class="font-headline-sm text-body-lg text-primary">ساعات کاری رستوران</h4>
                <p class="font-body-md text-body-md text-on-surface-variant">همه روزه از ساعت ۱۲:۰۰ ظهر الی ۲۴:۰۰ بامداد</p>
            </div>
            <div class="space-y-2 border-y md:border-y-0 md:border-x border-outline-variant/20 py-4 md:py-0">
                <span class="material-symbols-outlined text-primary text-3xl">pin_drop</span>
                <h4 class="font-headline-sm text-body-lg text-primary">موقعیت مکانی</h4>
                <p class="font-body-md text-body-md text-on-surface-variant">تهران، خیابان ولیعصر، بالاتر از میدان ونک، پلاک ۱۲۰</p>
            </div>
            <div class="space-y-2">
                <span class="material-symbols-outlined text-primary text-3xl">call</span>
                <h4 class="font-headline-sm text-body-lg text-primary">خطوط ارتباطی</h4>
                <p class="font-body-md text-body-md text-on-surface-variant">۰۲۱-۸۸۸۸XXXX | ۰۲۱-۸۸۸۹XXXX</p>
            </div>
        </section>
    </main>
    <script src="../javascript/aboutus.js"></script>
</asp:Content>