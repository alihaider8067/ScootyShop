// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.


document.addEventListener("DOMContentLoaded", () => {
    const boxes = document.querySelectorAll(".stat-box");

  
    function animateCounter(el) {
        const target = +el.dataset.count;
        const duration = 1800;                 
        const start = performance.now();

        function update(now) {
            const progress = Math.min((now - start) / duration, 1);
            const eased = 1 - Math.pow(1 - progress, 3);  
            el.textContent = Math.floor(eased * target);
            if (progress < 1) requestAnimationFrame(update);
            else el.textContent = target;
        }
        requestAnimationFrame(update);
    }


    const observer = new IntersectionObserver((entries) => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                const box = entry.target;
                box.classList.add("show");
                box.querySelectorAll(".counter").forEach(animateCounter);
                observer.unobserve(box);       
            }
        });
    }, { threshold: 0.3 });

    boxes.forEach(box => observer.observe(box));
});

        document.addEventListener("DOMContentLoaded", () => {
    const items = document.querySelectorAll(".slide-left, .slide-right, .slide-up");

    const observer = new IntersectionObserver((entries) => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                entry.target.classList.add("show");
                observer.unobserve(entry.target);   
            }
        });
    }, { threshold: 0.2 });

    items.forEach(el => observer.observe(el));
});


        // wwwroot/js/site.js ke aakhir me paste karein
// (ya layout me Bootstrap ke script ke BAAD alag script tag me)

document.addEventListener('DOMContentLoaded', function () {
    var desktop = window.matchMedia('(min-width: 992px)');   // navbar-expand-lg ke mutabiq

    document.querySelectorAll('.mega-dropdown').forEach(function (item) {
        var toggle = item.querySelector('.dropdown-toggle');
        var menu = item.querySelector('.dropdown-menu');
        var closeTimer;

        function open() {
            clearTimeout(closeTimer);
            item.classList.add('show');
            toggle.classList.add('show');
            menu.classList.add('show');
            toggle.setAttribute('aria-expanded', 'true');
        }

        function close() {
            closeTimer = setTimeout(function () {
                item.classList.remove('show');
                toggle.classList.remove('show');
                menu.classList.remove('show');
                toggle.setAttribute('aria-expanded', 'false');
            }, 120);  
        }

        item.addEventListener('mouseenter', function () { if (desktop.matches) open(); });
        item.addEventListener('mouseleave', function () { if (desktop.matches) close(); });

       
        toggle.addEventListener('click', function (e) {
            if (desktop.matches) {
                e.preventDefault();
                e.stopPropagation();
            }
        });
    });
});