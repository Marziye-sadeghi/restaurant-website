
function setTimeSlot(btn) {
    const timeButtons = document.querySelectorAll('#time-slots-container button[type="button"]');
    const hiddenTimeField = document.getElementById('hfSelectedTime');

    if (!btn || btn.classList.contains('cursor-not-allowed')) return;

    
    timeButtons.forEach(b => {
        b.classList.remove('bg-primary-container', 'text-on-primary-container', 'border-primary-container');
        if (!b.classList.contains('cursor-not-allowed')) {
            b.classList.add('border-outline-variant');
        }
    });

    
    btn.classList.add('bg-primary-container', 'text-on-primary-container', 'border-primary-container');
    btn.classList.remove('border-outline-variant');

    
    if (hiddenTimeField) {
        hiddenTimeField.value = btn.getAttribute('data-time');
    }
}


document.addEventListener('DOMContentLoaded', () => {
    
    const menuBtn = document.getElementById('menu-btn');
    const closeBtn = document.getElementById('close-btn');
    const drawer = document.getElementById('nav-drawer');
    const overlay = document.getElementById('nav-overlay');

    function toggleDrawer() {
        if (!drawer || !overlay) return;
        const isOpen = !drawer.classList.contains('translate-x-full');
        if (isOpen) {
            drawer.classList.add('translate-x-full');
            drawer.classList.remove('translate-x-0');
            overlay.classList.add('opacity-0', 'pointer-events-none');
        } else {
            drawer.classList.remove('translate-x-full');
            drawer.classList.add('translate-x-0');
            overlay.classList.remove('opacity-0', 'pointer-events-none');
        }
    }

    if (menuBtn) menuBtn.addEventListener('click', toggleDrawer);
    if (closeBtn) closeBtn.addEventListener('click', toggleDrawer);
    if (overlay) overlay.addEventListener('click', toggleDrawer);


    
    const submitBtn = document.getElementById('submit_btn');
    const form = document.querySelector('form');

   
    const dateInput = document.querySelector('input[type="date"]');
    const hiddenTimeField = document.getElementById('hfSelectedTime');

    if (form && submitBtn) {
        form.addEventListener('submit', (e) => {

            
            const hasDate = dateInput && dateInput.value.trim() !== '';
            const hasTime = hiddenTimeField && hiddenTimeField.value.trim() !== '';

            if (!hasDate || !hasTime) {
                
                e.preventDefault();
                alert('لطفاً تاریخ و ساعت رزرو را مشخص کنید.');
                return false;
            }

            
            submitBtn.value = 'در حال ثبت و ارسال اطلاعات...';
            submitBtn.classList.add('pointer-events-none', 'opacity-80');
        });
    }
});