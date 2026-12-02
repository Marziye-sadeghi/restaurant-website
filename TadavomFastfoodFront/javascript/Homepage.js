const menuToggle = document.getElementById('menu-toggle');
const closeDrawer = document.getElementById('close-drawer');
const navDrawer = document.getElementById('nav-drawer');
const drawerOverlay = document.getElementById('drawer-overlay');

function openMenu() {
    navDrawer.classList.remove('translate-x-full');
    drawerOverlay.classList.remove('hidden');
    setTimeout(() => { drawerOverlay.classList.remove('opacity-0'); }, 10);
}

function closeMenu() {
    navDrawer.classList.add('translate-x-full');
    drawerOverlay.classList.add('opacity-0');
    setTimeout(() => { drawerOverlay.classList.add('hidden'); }, 300);
}

if (menuToggle) menuToggle.addEventListener('click', openMenu);
if (closeDrawer) closeDrawer.addEventListener('click', closeMenu);
if (drawerOverlay) drawerOverlay.addEventListener('click', closeMenu);


function showPage(pageId) {
    closeMenu();

    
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
            console.log('صفحه پیدا نشد');
    }
}

window.addEventListener('scroll', () => {
    const header = document.querySelector('header');
    if (header) {
        if (window.scrollY > 50) {
            header.classList.add('bg-background/95', 'py-2');
            header.classList.remove('py-4');
        } else {
            header.classList.remove('bg-background/95', 'py-2');
            header.classList.add('py-4');
        }
    }
});

document.addEventListener("DOMContentLoaded", function () {
    const homeBtn = document.getElementById('nav-home');
    if (homeBtn) homeBtn.classList.add('nav-link-active');
});