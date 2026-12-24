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
        }, { threshold: 0.01, rootMargin: '0px 0px -40px 0px' });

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

    // Verified fallback dates also supply local greetings for later feed years.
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

    // Only known celebrations can select a local message and theme.
    const names = [/^maha shivaratri|^maha shivratri/i, /^(ramzan (id|eid)|(eid|id)[ -]?(ul|al)[ -]?fitr)/i,
        /^holi$/i, /^raksha bandhan/i, /^(krishna )?janmashtami$/i, /^dussehra|^vijayadashami/i,
        /^(diwali|deepavali)/i, /^guru nanak/i];
    const palettes = {
        '🎄': ['#083e36', '#136552', '#d2ece1', '❄'],
        '🎨': ['#8a1755', '#542491', '#f8d9ee', '✦'],
        '🪔': ['#54164f', '#a53a12', '#ffe4bd', '✧'],
        '🔥': ['#682528', '#943c19', '#ffdfbc', '✦'],
        '🌙': ['#11316a', '#085565', '#cef0ee', '✧'],
        '🇮🇳': ['#173568', '#09634c', '#ffe6c7', '✦']
    };
    let events = dated.slice();
    async function syncCalendar() {
        try {
            const response = await fetch('/api/portfolio/festivals', { signal: AbortSignal.timeout(9500) });
            if (!response.ok) return;
            const list = await response.json();
            const merged = new Map(dated.map(row => [row[0].slice(0, 4) + row[1], row]));
            for (const { name, date } of list) {
                const index = names.findIndex(pattern => pattern.test(name));
                if (index < 0 || !/^\d{4}-\d{2}-\d{2}$/.test(date)) continue;
                const [, ...wish] = dated[index];
                const key = date.slice(0, 4) + wish[0];
                if (/tentative/i.test(name)) wish[1] += " Date subject to moon sighting.";
                if (!merged.has(key)) merged.set(key, [date, ...wish]);
            }
            events = Array.from(merged.values());
            refresh();
        } catch { /* Keep built-in dates when the feed is unavailable. */ }
    }

    const theme = document.createElement('style');
    theme.textContent = `
        .pf-hero.pf-festive {background:radial-gradient(ellipse at 86% 0,var(--season),transparent 62%),var(--pf-surface)}
        .pf-season {position:relative;overflow:hidden;isolation:isolate}
        .pf-season::after {content:attr(data-pattern);position:absolute;right:6%;top:8%;font-size:2.3rem;
            letter-spacing:.45em;opacity:.15;z-index:-1;pointer-events:none}
        @media (prefers-reduced-motion:no-preference) {
            .pf-season::after {animation:pf-drift 7s ease-in-out infinite alternate}
            @keyframes pf-drift {from {transform:translateY(-30%)} to {transform:translateY(55%)}}
        }`;
    document.head.append(theme);
    function setTheme(icon) {
        const section = hero.closest('.pf-hero');
        section.classList.toggle('pf-festive', !!icon);
        if (!icon) return section.style.removeProperty('--season');
        const [first, last, tint, mark] = palettes[icon] || ['#152657', '#493881', '#e1dcff', '✧'];
        section.style.setProperty('--season', tint);
        banner.firstElementChild.classList.add('pf-season');
        banner.firstElementChild.style.background = 'linear-gradient(110deg,' + first + ',' + last + ')';
        banner.firstElementChild.dataset.pattern = mark + ' ' + mark + ' ' + mark;
    }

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
        const calendar = events.slice();
        for (const y of [year, year + 1]) {
            for (const [date, ...wish] of annual) calendar.push([y + '-' + date, ...wish]);
        }
        const next = calendar.sort(([a], [b]) => a.localeCompare(b))
            .find(([date]) => Date.parse(date) >= today);
        const [date, title, message, icon] = next;
        const days = (Date.parse(date) - today) / day;
        if (days > 7 || dismissed === date) {
            banner.remove();
            setTheme(null);
            return;
        }

        setTheme(icon);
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
            setTheme(null);
        };
        if (!banner.isConnected) hero.closest('.pf-hero').before(banner);
    }

    refresh();
    syncCalendar();
    setInterval(syncCalendar, day);
    document.addEventListener('visibilitychange', function () {
        if (!document.hidden) refresh();
    });
})();

/** Recent public repositories and contributions, with a profile link even when rate limited. */
(async function () {
    const user = 'nileshshrivastav-dev';
    const profile = 'https://github.com/' + user;
    document.querySelectorAll('.pf-social a[href="https://github.com/"]').forEach(a => a.href = profile);
    const target = document.querySelector('.pf-cta');
    if (!target || !document.querySelector('.pf-hero')) return;
    const section = document.createElement('section');
    section.className = 'pf-section border-top';
    section.innerHTML = `<div class="container">
        <div class="d-flex gap-3 align-items-center justify-content-between flex-wrap mb-3">
            <h2 class="pf-section-title mb-0"><i class="bi bi-github me-2"></i>On GitHub</h2>
            <a class="btn btn-outline-accent btn-sm" target="_blank" rel="noopener noreferrer">All repositories ↗</a>
        </div>
        <p class="text-secondary">Loading public activity…</p><div class="row g-3"></div></div>`;
    section.querySelector('a').href = profile + '?tab=repositories';
    target.before(section);
    const description = section.querySelector('p');
    async function get(path) {
        const result = await fetch('https://api.github.com/users/' + user + '/' + path, {
            credentials: 'omit', referrerPolicy: 'no-referrer', signal: AbortSignal.timeout(6500)
        });
        if (!result.ok) throw new Error('GitHub unavailable');
        return result.json();
    }
    const [repos, activity] = await Promise.allSettled([
        get('repos?sort=pushed&per_page=12'), get('events/public?per_page=100')
    ]);
    const rows = repos.value?.filter(r => !r.fork && !r.archived).slice(0, 3) || [];
    description.textContent = rows.length ? 'Recently updated repositories' : 'Explore my public work on GitHub.';
    const event = activity.value?.find(x => ['PushEvent','PullRequestEvent','PullRequestReviewEvent'].includes(x.type));
    if (event) {
        const verbs = { PushEvent: 'Pushed to', PullRequestEvent: 'Pull request activity in', PullRequestReviewEvent: 'Reviewed code in' };
        description.textContent = verbs[event.type] + ' ' + event.repo.name + ' · ' +
            new Date(event.created_at).toLocaleDateString('en-GB', { day: 'numeric', month: 'short', year: 'numeric' });
    }
    // GitHub's public event feed is a sample, distinct from the profile contribution calendar.
    const graph = document.createElement('div');
    graph.className = 'pf-activity';
    graph.innerHTML = '<div class="d-flex flex-wrap gap-2 justify-content-between"><strong>Public contributions</strong><a>Full GitHub calendar ↗</a></div><p class="small text-secondary my-2" aria-live="polite"></p>';
    graph.querySelector('a').href = profile + '#js-contribution-activity';
    description.before(graph);
    const note = graph.querySelector('p');
    if (Array.isArray(activity.value)) {
        const events = activity.value.filter(e => ['PushEvent', 'PullRequestEvent', 'PullRequestReviewEvent', 'IssuesEvent'].includes(e.type));
        const days = Array.from({length:28}, (_, i) => new Date(Date.now() - (27-i)*86400000).toISOString().slice(0,10));
        const counts = days.map(day => events.filter(e => e.created_at.startsWith(day)).length);
        const total = counts.reduce((a,b) => a+b,0);
        const caption = total + ' public events in the last 28 days · latest 100 events sampled (UTC)';
        note.textContent = caption;
        const strip = document.createElement('div');
        strip.className = 'pf-days';
        const peak = Math.max(1,...counts);
        days.forEach((day,i) => {
            const tile = document.createElement('button');
            tile.type = 'button';
            tile.title = day + ' · ' + counts[i] + ' events';
            tile.setAttribute('aria-label',tile.title);
            tile.style.setProperty('--level', counts[i] ? (30+70*counts[i]/peak)+'%' : '0%');
            tile.onclick = () => {
                const active = strip.querySelector('[aria-pressed=true]');
                active?.setAttribute('aria-pressed','false');
                if (active === tile) { note.textContent = caption; return; }
                tile.setAttribute('aria-pressed','true');
                const names = events.filter(e => e.created_at.startsWith(day)).map(e => e.repo.name);
                note.textContent = tile.title + (names.length ? ' · ' + [...new Set(names)].join(', ') : ' in this sample');
            };
            strip.append(tile);
        });
        graph.append(strip);
    } else {
        note.textContent = 'Public activity is unavailable. Open GitHub for the full calendar.';
    }
    for (const repo of rows) {
        const cell = document.createElement('div');
        cell.className = 'col-md-4';
        cell.innerHTML = `<article class="card h-100 p-4 text-break">
            <h3 class="h5"><a target="_blank" rel="noopener noreferrer"></a></h3>
            <p class="small text-secondary flex-grow-1"></p><small></small></article>`;
        const link = cell.querySelector('a');
        link.href = profile + '/' + encodeURIComponent(repo.name);
        link.textContent = repo.name;
        cell.querySelector('p').textContent = repo.description || 'View source and documentation on GitHub.';
        cell.querySelector('small').textContent = (repo.language || 'Code') + '  ·  ★ ' + repo.stargazers_count +
            '  ·  Updated ' + new Date(repo.pushed_at).toLocaleDateString('en-GB');
        section.querySelector('.row').append(cell);
    }
})();

/** Local nearest-neighbour intent classifier. Only public facts are fetched, never the question. */
(function () {
    if (!document.querySelector('.pf-hero')) return;
    const intents = {
        intro: 'hello hi hey namaste|who is nilesh shrivastav|about yourself introduction profile background|kaun ho apne bare mein batao',
        skills: 'what skills do you have|tech stack programming languages|technologies tools frameworks expertise|kya aata hai skills',
        roles: 'work experience years employer career job history|where do you work company current role|kitna experience hai kaha kaam karte ho',
        projects: 'show featured projects portfolio apps|what did you build examples|projects dikhao banaya',
        education: 'college degree studies qualification education diploma|padhai kaha ki',
        contact: 'how can i contact you email message reach|available for hire interview hiring opportunity|job ke liye sampark',
        resume: 'download resume cv pdf biodata|resume chahiye|cv|resume',
        github: 'github open source repositories repos contributions code link'
    };
    function tokens(text) {
        return [...new Set(text.toLowerCase().match(/[a-z0-9+#.]+/g)?.map(w => w.replace(/\.$/, ''))
            .filter(w => w && !['where','a','the','is','of','to','you','i','hai','your','me','do','what','can','for','how','about'].includes(w)) || [])];
    }
    const examples = Object.entries(intents).flatMap(([key, text]) =>
        text.split('|').map(s => [key, tokens(s)]));
    function classify(query) {
        const words = tokens(query);
        let best = 0, topic;
        for (const [id, terms] of examples) {
            const matches = terms.filter(w => words.includes(w)).length;
            const score = matches / Math.sqrt(terms.length * words.length);
            if (score > best) { best = score; topic = id; }
        }
        return topic;
    }

    const launcher = document.createElement('button');
    launcher.className = 'btn btn-accent rounded-pill position-fixed shadow px-3 py-2 d-print-none';
    launcher.style.cssText = 'bottom:1.2rem;right:4.6rem;z-index:1030';
    launcher.innerHTML = '<i class="bi bi-chat-dots me-2"></i>Ask about Nilesh';
    launcher.setAttribute('aria-haspopup', 'dialog');
    const dialog = document.createElement('dialog');
    dialog.setAttribute('aria-label', 'Portfolio assistant');
    dialog.className = 'border-0 rounded-4 shadow p-0';
    dialog.style.cssText = 'width:min(400px,94vw);margin:auto 3vw 3vh auto;color:var(--pf-ink);background:var(--pf-surface);max-height:90dvh';
    dialog.innerHTML = `<div class="d-flex flex-column" style="height:min(510px,86dvh)">
        <div class="d-flex align-items-center text-white p-3" style="background:#152e54">
            <div class="flex-grow-1"><strong>Portfolio assistant</strong>
            <div class="small">Questions stay in your browser</div></div>
            <button class="btn-close btn-close-white" aria-label="Close chat"></button>
        </div>
        <div class="p-3 overflow-auto flex-grow-1 bg-body-tertiary" role="log" aria-live="polite"></div>
        <div class="px-3 pt-2 d-flex flex-wrap gap-1"></div>
        <form class="d-flex p-3 gap-2">
            <input class="form-control" aria-label="Your question" placeholder="Ask about skills or projects…" maxlength="250" autocomplete="off" required>
            <button class="btn btn-accent" type="submit">Send</button>
        </form></div>`;
    document.body.append(launcher, dialog);
    const log = dialog.querySelector('[role=log]');
    const form = dialog.querySelector('form');
    const input = form.querySelector('input');
    const shortcuts = form.previousElementSibling;
    function bubble(text, href, label, mine = false) {
        const box = document.createElement('div');
        box.className = 'rounded-3 small p-3 mb-2 text-break ' + (mine ? 'bg-primary text-white ms-5' : 'bg-body border me-3');
        box.style.whiteSpace = 'pre-line';
        box.textContent = text;
        if (href) {
            const link = document.createElement('a');
            link.href = href;
            link.textContent = label;
            link.className = 'd-block mt-2 fw-semibold';
            box.append(link);
        }
        log.append(box);
        if (log.children.length > 30) log.firstElementChild.remove();
        log.scrollTop = log.scrollHeight;
    }
    let facts;
    async function answer(query) {
        const topic = classify(query);
        if (topic === 'github') return bubble('Find public repositories and activity here.', 'https://github.com/nileshshrivastav-dev', 'GitHub profile ↗');
        if (topic === 'resume') return document.querySelector('.pf-hero a[href="/resume/download"]')
            ? bubble('Get the latest PDF here.', '/resume/download', 'Download resume')
            : bubble('Please request a copy directly.', '/contact', 'Contact Nilesh');
        if (!facts) {
            const response = await fetch('/api/portfolio/facts', {signal: AbortSignal.timeout(7000)});
            if (!response.ok) throw new Error('Facts unavailable');
            facts = await response.json();
        }
        const f = facts;
        const words = tokens(query);
        const matches = text => tokens(text).some(w => w.length > 1 && words.includes(w));
        const specific = f.projects.filter(p => tokens(p.title).some(w => words.includes(w) && !['portfolio','api','platform'].includes(w)));
        const skills = f.skills.filter(matches);
        if (topic === 'projects' || specific.length || (!topic && skills.length)) {
            const selected = specific.length ? specific : skills.length ? f.projects.filter(p => p.technologies.some(matches)) : f.projects;
            if (selected.length) return bubble(selected.slice(0, 3).map(p => p.title + ' — ' + p.shortDescription).join('\n\n'), '/projects', 'See all projects');
        }
        if (skills.length && !topic) return bubble('Listed skills include ' + skills.join(', ') + '.', '/skills', 'See skills');
        switch (topic) {
            case 'intro': return bubble([f.fullName, f.title, f.shortIntro].filter(Boolean).join('\n'), '/about', 'About Nilesh');
            case 'skills': return bubble(f.skills.join(', ') || 'See the latest skills here.', '/skills', 'Explore skills');
            case 'roles': return bubble(f.yearsOfExperience + '+ years of experience.\n' + f.roles.slice(0, 3).map(r => r.jobTitle + ' at ' + r.companyName + ' · ' + r.dateRange).join('\n'), '/experience', 'Work history');
            case 'education': return bubble(f.education.map(e => e.degree + ' · ' + e.institution).join('\n') || 'See the education section.', '/experience', 'Education');
            case 'contact': return bubble(f.availableForHire ? 'Nilesh is open to new opportunities. Share your role or question here.' : 'Send a message via the contact page.', '/contact', 'Contact Nilesh');
            default: return bubble('I don’t have a verified answer for that. Try skills, projects, experience, education or contact.', '/contact', 'Ask Nilesh directly');
        }
    }
    async function ask(query) {
        if (!query || form.ariaBusy === 'true') return;
        form.ariaBusy = 'true';
        input.value = '';
        bubble(query, null, null, true);
        try { await answer(query); }
        catch { bubble('The profile is temporarily unavailable. You can still browse the portfolio.', '/about', 'About Nilesh'); }
        finally { form.ariaBusy = 'false'; }
    }
    for (const label of ['Skills', 'Projects', 'Experience', 'Resume', 'Contact']) {
        const button = document.createElement('button');
        button.className = 'btn btn-sm btn-outline-accent rounded-pill';
        button.textContent = label;
        button.onclick = () => ask(label);
        shortcuts.append(button);
    }
    launcher.onclick = () => { dialog.showModal(); input.focus(); };
    dialog.querySelector('.btn-close').onclick = () => dialog.close();
    form.onsubmit = event => { event.preventDefault(); ask(input.value.trim()); };
    bubble('Hi! I can help you explore Nilesh’s portfolio. What would you like to know?');
})();

// Public pages only. Keep every admin-authored value in the server-rendered markup.
(function enhancePortfolio() {
    const nav = document.querySelector('.pf-navbar .navbar-toggler');
    if (!nav) return;
    function element(tag, className, label) {
        const node = document.createElement(tag);
        node.className = className;
        if (label) node.textContent = label;
        return node;
    }

    const theme = element('button', 'pf-theme');
    theme.type = 'button';
    nav.before(theme);
    const system = matchMedia('(prefers-color-scheme: dark)');
    let saved;
    try { saved = localStorage.getItem('pf-theme'); } catch { /* Private browsing */ }
    function paint() {
        const dark = saved === 'dark' || (saved !== 'light' && system.matches);
        document.documentElement.dataset.bsTheme = dark ? 'dark' : 'light';
        theme.textContent = dark ? '☀' : '☾';
        theme.title = dark ? 'Switch to light mode' : 'Switch to dark mode';
        theme.setAttribute('aria-label', theme.title);
    }
    paint();
    system.addEventListener?.('change', paint);
    theme.onclick = () => {
        saved = document.documentElement.dataset.bsTheme === 'dark' ? 'light' : 'dark';
        paint();
        try { localStorage.setItem('pf-theme', saved); } catch { /* Session only */ }
    };

    // One selector per group. Keep the original order and values for screen readers.
    function selector(parent, labels, apply) {
        const bar = element('div', 'pf-options');
        bar.setAttribute('role', 'group');
        bar.setAttribute('aria-label', 'Filter ' + document.querySelector('h1').textContent.trim());
        labels.forEach((label, i) => {
            const button = element('button', '', label);
            button.type = 'button';
            button.setAttribute('aria-pressed', String(i === 0));
            button.onclick = () => {
                for (const other of bar.children) other.setAttribute('aria-pressed', String(other === button));
                apply(i);
            };
            bar.append(button);
        });
        parent.before(bar);
    }

    const cards = [...document.querySelectorAll('.pf-skill-card')];
    if (cards.length) {
        const grid = cards[0].closest('.row');
        const labels = cards.map(card => card.querySelector('h2').textContent.trim());
        const groups = cards.map(card => [...card.querySelectorAll('.pf-skill-row')]);
        const total = groups.flat().length;
        if (grid && total) {
            const chart = element('div', 'pf-distribution');
            chart.setAttribute('aria-hidden', 'true');
            groups.forEach((rows, i) => {
                const part = element('span', '');
                part.style.flex = rows.length;
                part.title = labels[i] + ' · ' + rows.length;
                chart.append(part);
            });
            grid.before(chart);
            selector(grid, ['All skills (' + total + ')', ...labels], index => {
                cards.forEach((card, i) => {
                    card.parentElement.hidden = index !== 0 && i !== index - 1;
                    card.parentElement.classList.toggle('col-lg-6', index === 0);
                    chart.children[i].style.opacity = index && i !== index - 1 ? '.18' : '1';
                });
            });
            for (const row of groups.flat()) {
                const score = row.querySelector('[aria-valuenow]')?.getAttribute('aria-valuenow');
                if (score) row.querySelector('.text-secondary').append(element('b', 'text-accent', ' · ' + score + '%'));
            }
        }
    }

    const timeline = document.querySelector('.pf-timeline .text-lg-end .fw-medium')?.closest('.pf-timeline');
    const jobs = [...(timeline?.querySelectorAll('.pf-timeline-content') || [])];
    if (jobs.length) {
        const rail = element('div', 'pf-roles');
        jobs.forEach((job, i) => {
            const title = job.querySelector('h3').textContent.trim();
            const date = job.querySelector('.text-lg-end .fw-medium')?.textContent.trim();
            const parts = [...job.children].slice(1);
            const details = element('details', 'pf-role');
            if (parts.length) {
                details.open = i === 0 || !!job.querySelector('.pf-badge-current');
                details.append(element('summary', '', 'Role highlights'), ...parts);
                job.append(details);
            }
            const button = element('button', '');
            button.type = 'button';
            button.append(element('small', '', date), element('strong', '', title),
                element('span', '', job.querySelector('.text-accent')?.textContent.trim()));
            button.onclick = () => {
                details.open = true;
                job.tabIndex = -1;
                job.focus({preventScroll:true});
                job.scrollIntoView({block:'center', behavior:matchMedia('(prefers-reduced-motion: reduce)').matches ? 'instant' : 'smooth'});
            };
            rail.append(button);
        });
        timeline.before(rail);
    }

    // Give projects without an uploaded screenshot their own typographic cover.
    document.querySelectorAll('.pf-project-thumb img[src$="project-placeholder.svg"]').forEach(img => {
        const title = img.alt.split('(')[0].trim();
        const words = title.split(/\s+/);
        const mark = words.length > 1 ? words.map(w => w[0]).join('').slice(0,4) : title.slice(0,4);
        const cover = element('span', 'pf-cover', mark.toUpperCase());
        cover.setAttribute('aria-hidden','true');
        img.replaceWith(cover);
    });
    document.querySelectorAll('.pf-project-card .mt-auto a:first-child').forEach(a => {
        a.textContent = 'View case study →';
    });
    const image = document.querySelector('.pf-project-hero');
    if (image) {
        if (image.src.endsWith('project-placeholder.svg')) image.hidden = true;
        document.querySelector('.pf-page-title').before(element('div', 'pf-kicker', 'Project case study'));
        const story = image.parentElement.querySelector('.pf-prose');
        const intro = document.querySelector('.pf-page-subtitle').textContent.trim();
        const points = [...(story?.querySelectorAll('p') || [])].filter(p => p.textContent.trim() !== intro);
        if (points.length) {
            const list = element('ol', 'pf-case');
            for (const p of points) {
                const item = element('li', '');
                item.append(p);
                list.append(item);
            }
            story.replaceChildren(element('h2', 'h4 mb-4', 'Implementation'), list);
        } else if (intro) {
            const summary = story || image.nextElementSibling;
            if (summary?.textContent.trim() === intro) summary.hidden = true;
        }
        const tech = image.closest('.row').querySelector('.pf-side-card');
        if (tech) tech.querySelector('h2').textContent = 'Project at a glance';
    }
})();

// Keep click-to-chat in the current browsing context, including embedded browsers
// that discard new windows. Give visitors a fallback without reading the clipboard.
(function enhanceWhatsApp() {
    const link = document.querySelector('#recruiters a[href^="https://wa.me/"]');
    if (!link) return;
    const number = new URL(link.href).pathname.slice(1);
    if (!/^[1-9][0-9]{9,14}$/.test(number)) return;

    // Always pass an international recipient and an editable, unsent message.
    const chat = new URL('https://api.whatsapp.com/send');
    chat.searchParams.set('phone', number);
    chat.searchParams.set('text', 'Hi, I saw your portfolio and would like to connect.');
    link.href = chat.href;
    link.removeAttribute('target');
    link.setAttribute('aria-label', 'Open WhatsApp chat');
    const copy = document.createElement('button');
    copy.type = 'button';
    copy.className = 'btn btn-outline-secondary';
    copy.textContent = 'Copy number';
    const hint = document.createElement('div');
    hint.className = 'small mt-2 text-secondary';
    hint.setAttribute('role', 'status');
    link.after(copy);
    link.parentElement.after(hint);
    const international = '+' + number;
    copy.addEventListener('click', async () => {
        try {
            await navigator.clipboard.writeText(international);
            hint.textContent = 'Copied ' + international + '. Paste it into WhatsApp → New chat.';
        } catch {
            hint.textContent = 'Select and copy this WhatsApp number: ' + international;
            const range = document.createRange();
            range.selectNodeContents(hint);
            range.setStart(hint.firstChild, hint.textContent.length - international.length);
            const selection = window.getSelection();
            selection.removeAllRanges();
            selection.addRange(range);
        }
    });
})();
