/**
 * Portfolio — public site behaviour.
 *
 * Everything here is progressive enhancement: with JavaScript disabled the site
 * still renders, navigates and submits forms. jQuery is loaded by the layout for
 * jQuery Validation, so it is used where it genuinely shortens the code and plain
 * DOM APIs are used elsewhere.
 */
(function () {
    'use strict';

    var prefersReducedMotion = window.matchMedia('(prefers-reduced-motion: reduce)').matches;

    /**
     * Marks the nav item matching the current path so visitors can see where they are.
     * Compared on the path only — query strings must not break the match.
     */
    function highlightActiveNav() {
        var currentPath = window.location.pathname.replace(/\/+$/, '') || '/';

        document.querySelectorAll('.pf-navbar .nav-link').forEach(function (link) {
            var linkPath = (link.getAttribute('href') || '').replace(/\/+$/, '') || '/';

            // The home link would otherwise match every page via startsWith.
            var isMatch = linkPath === '/'
                ? currentPath === '/'
                : currentPath === linkPath || currentPath.indexOf(linkPath + '/') === 0;

            if (isMatch) {
                link.classList.add('active');
                link.setAttribute('aria-current', 'page');
            }
        });
    }

    /**
     * Animates the skill proficiency bars to their stored width once they scroll
     * into view. Without IntersectionObserver they are simply set immediately.
     */
    function animateSkillBars() {
        var bars = document.querySelectorAll('.pf-skill-bar[data-target-width]');
        if (!bars.length) {
            return;
        }

        var fill = function (bar) {
            bar.style.width = bar.getAttribute('data-target-width') + '%';
        };

        if (prefersReducedMotion || !('IntersectionObserver' in window)) {
            bars.forEach(fill);
            return;
        }

        var observer = new IntersectionObserver(function (entries) {
            entries.forEach(function (entry) {
                if (entry.isIntersecting) {
                    fill(entry.target);
                    observer.unobserve(entry.target);
                }
            });
        }, { threshold: 0.25 });

        bars.forEach(function (bar) {
            observer.observe(bar);
        });
    }

    /** Fades sections in as they enter the viewport. */
    function revealOnScroll() {
        if (prefersReducedMotion || !('IntersectionObserver' in window)) {
            return;
        }

        var targets = document.querySelectorAll('.pf-section .card, .pf-timeline-item, .pf-stat');
        if (!targets.length) {
            return;
        }

        var observer = new IntersectionObserver(function (entries) {
            entries.forEach(function (entry) {
                if (entry.isIntersecting) {
                    entry.target.classList.add('is-visible');
                    observer.unobserve(entry.target);
                }
            });
        }, { threshold: 0.1, rootMargin: '0px 0px -40px 0px' });

        targets.forEach(function (target) {
            target.classList.add('pf-reveal');
            observer.observe(target);
        });
    }

    /** Shows the back-to-top button once the page has scrolled a screenful. */
    function backToTop() {
        var button = document.getElementById('backToTop');
        if (!button) {
            return;
        }

        var toggle = function () {
            button.hidden = window.scrollY < 400;
        };

        window.addEventListener('scroll', toggle, { passive: true });
        toggle();

        button.addEventListener('click', function () {
            window.scrollTo({
                top: 0,
                behavior: prefersReducedMotion ? 'auto' : 'smooth'
            });
        });
    }

    /** Live character count for any textarea carrying data-char-counter. */
    function characterCounters() {
        document.querySelectorAll('[data-char-counter]').forEach(function (field) {
            var output = document.getElementById(field.getAttribute('data-char-counter'));
            if (!output) {
                return;
            }

            var update = function () {
                output.textContent = field.value.length;
            };

            field.addEventListener('input', update);
            update();
        });
    }

    /** Show/hide toggle for password inputs, wired by data-toggle-password. */
    function passwordToggles() {
        document.querySelectorAll('[data-toggle-password]').forEach(function (button) {
            var field = document.getElementById(button.getAttribute('data-toggle-password'));
            if (!field) {
                return;
            }

            button.addEventListener('click', function () {
                var showing = field.type === 'text';
                field.type = showing ? 'password' : 'text';
                button.setAttribute('aria-label', showing ? 'Show password' : 'Hide password');

                var icon = button.querySelector('i');
                if (icon) {
                    icon.className = showing ? 'bi bi-eye' : 'bi bi-eye-slash';
                }
            });
        });
    }

    /** Auto-dismisses success and info flashes; errors stay until dismissed. */
    function autoDismissAlerts() {
        document.querySelectorAll('.alert-success, .alert-info').forEach(function (alert) {
            window.setTimeout(function () {
                if (window.bootstrap && window.bootstrap.Alert) {
                    window.bootstrap.Alert.getOrCreateInstance(alert).close();
                }
            }, 6000);
        });
    }

    document.addEventListener('DOMContentLoaded', function () {
        highlightActiveNav();
        animateSkillBars();
        revealOnScroll();
        backToTop();
        characterCounters();
        passwordToggles();
        autoDismissAlerts();
    });
})();

/** Home page wishes. Keep annual dates separate from year-specific observances. */
(function () {
    'use strict';

    const hero = document.querySelector('.pf-hero .pf-hero-name');
    if (!hero) return;

    const annual = [
        ['01-01', 'Happy New Year', 'May this year bring you new friendships and the courage to try something new.', '✨'],
        ['01-13', 'Happy Lohri', 'Wishing you a warm bonfire, good company and plenty of laughter.', '🔥'],
        ['01-26', 'Happy Republic Day', 'Celebrating the many voices that make India home.', '🇮🇳'],
        ['08-15', 'Happy Independence Day', 'Here’s to freedom and a bright future for everyone in India.', '🇮🇳'],
        ['12-25', 'Merry Christmas', 'Wishing you and your family a season filled with warmth and joy.', '🎄']
    ];

    // Update from the Indian festival calendar each year. Never repeat a lunar date by default.
    const dated = [
        ['2027-03-06', 'Happy Maha Shivratri', 'May you find peace, strength and clarity.', '🪷'],
        ['2027-03-10', 'Eid Mubarak', 'Wishing you and your loved ones peace and a table full of joy.', '🌙'],
        ['2027-03-22', 'Happy Holi', 'May your day be full of colour, gujiya and laughter with friends.', '🎨'],
        ['2027-08-17', 'Happy Raksha Bandhan', 'Celebrating the siblings who always have our backs.', '💛'],
        ['2027-08-25', 'Happy Janmashtami', 'May Krishna bring joy and harmony to your home.', '🪈'],
        ['2027-10-09', 'Happy Dussehra', 'May the victory of good over evil inspire courage in us all.', '🏹'],
        ['2027-10-29', 'Happy Diwali', 'May every diya light the way to a wonderful new beginning.', '🪔'],
        ['2027-11-14', 'Happy Gurpurab', 'Wishing you a day filled with kindness, service and gratitude.', '🙏']
    ];

    const day = 86400000;
    const indiaOffset = 330 * 60000; // IST is UTC+05:30 year-round.
    const banner = document.createElement('aside');
    banner.setAttribute('aria-label', 'Festival wishes');
    banner.className = 'container py-3';
    banner.innerHTML = `
        <div class="d-flex align-items-center gap-3 px-3 px-md-4 py-3 rounded-4"
             style="background:linear-gradient(110deg,#122846,#18486a);color:#fff">
            <span aria-hidden="true" class="fs-2"></span>
            <div class="flex-grow-1">
                <div class="d-flex align-items-center flex-wrap column-gap-3">
                    <strong class="fs-5"></strong>
                    <time class="small fw-semibold" style="color:#ffe099"></time>
                </div>
                <div class="small" style="color:#e0eef8"></div>
            </div>
            <button type="button" class="btn-close btn-close-white p-2 flex-shrink-0"
                    aria-label="Dismiss festival greeting"></button>
        </div>`;

    let dismissed;
    let timer;
    function refresh() {
        clearTimeout(timer);
        const now = Date.now() + indiaOffset;
        const today = now - now % day;
        timer = setTimeout(refresh, today + day - now);
        const year = new Date(today).getUTCFullYear();
        const calendar = dated.slice();
        for (const y of [year, year + 1]) {
            for (const [date, ...wish] of annual) calendar.push([y + '-' + date, ...wish]);
        }
        const next = calendar.sort(([a], [b]) => a.localeCompare(b))
            .find(([date]) => Date.parse(date) >= today);
        const [date, title, message, icon] = next;
        const days = (Date.parse(date) - today) / day;
        if (days > 7 || dismissed === date) {
            banner.remove();
            return;
        }

        banner.querySelector('span').textContent = icon;
        banner.querySelector('strong').textContent = title + '!';
        banner.querySelector('div.small').textContent = message;
        const time = banner.querySelector('time');
        time.dateTime = date;
        const label = new Date(date).toLocaleDateString('en-GB', {
            day: 'numeric', month: 'short', timeZone: 'UTC'
        });
        time.textContent = label + ' · ' + (days === 0 ? 'Today' : days === 1 ? 'Tomorrow' : 'In ' + days + ' days');
        banner.querySelector('button').onclick = function () {
            dismissed = date;
            banner.remove();
        };
        if (!banner.isConnected) hero.closest('.pf-hero').before(banner);
    }

    refresh();
    document.addEventListener('visibilitychange', function () {
        if (!document.hidden) refresh();
    });
})();
