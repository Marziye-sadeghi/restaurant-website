document.addEventListener('DOMContentLoaded', () => {
    const drawer = document.getElementById('nav-drawer');
    const overlay = document.getElementById('drawer-overlay');
    const menuBtn = document.getElementById('menu-btn') || document.getElementById('menu-toggle');
    const closeDrawerBtn = document.getElementById('close-drawer-btn') || document.getElementById('close-drawer');
    const header = document.querySelector('header');

   
    function toggleDrawer() {
        if (!drawer || !overlay) return;
        const isOpen = !drawer.classList.contains('translate-x-full');

        if (isOpen) {
            drawer.classList.add('translate-x-full');
            overlay.classList.add('hidden');
            overlay.classList.remove('opacity-100');
            overlay.classList.add('opacity-0');
        } else {
            drawer.classList.remove('translate-x-full');
            overlay.classList.remove('hidden');
            setTimeout(() => {
                overlay.classList.remove('opacity-0');
                overlay.classList.add('opacity-100');
            }, 10);
        }
    }

    if (menuBtn) menuBtn.addEventListener('click', toggleDrawer);
    if (closeDrawerBtn) closeDrawerBtn.addEventListener('click', toggleDrawer);
    if (overlay) overlay.addEventListener('click', toggleDrawer);

   
    if (header) {
        window.addEventListener('scroll', () => {
            if (window.scrollY > 50) {
                header.classList.add('py-2', 'shadow-lg');
                header.classList.remove('py-4');
            } else {
                header.classList.remove('py-2', 'shadow-lg');
                header.classList.add('py-4');
            }
        });
    }

    const aboutBtn = document.getElementById('nav-aboutus') || document.getElementById('nav-about');
    if (aboutBtn) aboutBtn.classList.add('nav-link-active');
});


function showPage(pageId) {
 
    const drawer = document.getElementById('nav-drawer');
    if (drawer) drawer.classList.add('translate-x-full');

    const overlay = document.getElementById('drawer-overlay');
    if (overlay) {
        overlay.classList.add('hidden', 'opacity-0');
        overlay.classList.remove('opacity-100');
    }

  
    switch (pageId) {
        case 'home':
            window.location.href = 'Homepage.aspx';
            break;
        case 'menu':
            window.location.href = 'menu.aspx';
            break;
        case 'reservation':
            window.location.href = 'reservation.aspx';
            break;
        case 'aboutus':
            window.location.href = 'aboutus.aspx';
            break;
        case 'shoppingcard':
            window.location.href = 'shoppingcard.aspx';
            break;
        case 'login':
            window.location.href = 'login.aspx';
            break;
        default:
            console.log('صفحه مورد نظر یافت نشد.');
    }
}