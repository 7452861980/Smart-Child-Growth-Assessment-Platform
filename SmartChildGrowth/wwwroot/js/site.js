/* =========================================================
   SMART CHILD GROWTH - CLIENT INTERACTIONS & ANIMATIONS
   ========================================================= */
document.addEventListener("DOMContentLoaded", function () {
    // 1. Mobile Sidebar Toggle & Backdrop
    const toggleBtn = document.getElementById("sidebarToggle");
    const sidebar = document.getElementById("appSidebar");
    const backdrop = document.getElementById("sidebarBackdrop");

    function closeSidebar() {
        sidebar?.classList.remove("show");
        backdrop?.classList.remove("show");
    }

    if (toggleBtn && sidebar) {
        toggleBtn.addEventListener("click", function () {
            sidebar.classList.toggle("show");
            backdrop?.classList.toggle("show");
        });
    }
    backdrop?.addEventListener("click", closeSidebar);

    // 2. Smooth Animated Dashboard Counters ([data-count])
    const counters = document.querySelectorAll("[data-count]");
    counters.forEach(function (el) {
        const target = parseInt(el.getAttribute("data-count") || "0", 10);
        if (isNaN(target) || target <= 0) {
            el.textContent = el.getAttribute("data-count") || "0";
            return;
        }
        const duration = 550;
        const startTime = performance.now();

        function tick(now) {
            const progress = Math.min((now - startTime) / duration, 1);
            const eased = 1 - Math.pow(1 - progress, 3);
            el.textContent = Math.round(eased * target).toString();
            if (progress < 1) {
                requestAnimationFrame(tick);
            } else {
                el.textContent = target.toString();
            }
        }
        requestAnimationFrame(tick);
    });

    // 3. Lightweight Submit Loading State (preserves jQuery unobtrusive validation)
    document.querySelectorAll("form").forEach(function (form) {
        form.addEventListener("submit", function () {
            if (window.jQuery && typeof window.jQuery(form).valid === "function") {
                if (!window.jQuery(form).valid()) return;
            }
            const btn = form.querySelector("button[type='submit']");
            if (btn && !btn.hasAttribute("data-no-loading")) {
                btn.disabled = true;
                const orig = btn.innerHTML;
                btn.setAttribute("data-orig-text", orig);
                btn.innerHTML = '<span class="spinner-border spinner-border-sm me-2" role="status"></span>Saving...';
                setTimeout(function () {
                    btn.disabled = false;
                    btn.innerHTML = orig;
                }, 4000);
            }
        });
    });
});
