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
