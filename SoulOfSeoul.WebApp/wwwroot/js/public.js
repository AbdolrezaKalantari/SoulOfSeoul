(function () {
    'use strict';

    const $ = (selector, scope) => (scope || document).querySelector(selector);
    const $$ = (selector, scope) => Array.from((scope || document).querySelectorAll(selector));
    const on = (element, type, handler, options) => {
        if (element) element.addEventListener(type, handler, options);
    };
    const reducedMotion = window.matchMedia('(prefers-reduced-motion: reduce)').matches;
    const pageCleanups = [];
    let closeMusicPlayer = () => {};
    let syncSiteNavigation = () => {};

    function initPublicPage() {
        const cleanups = [
            initHeroPointer(),
            initHeroFilmstrip(),
            initHeroMusicalNotes(),
            initHomeBackground(),
            initVinylPlayers(),
            initCollectionFilters('#artistsGrid', '.artist-card', {
                searchId: 'artistSearch',
                filterId: 'countryFilter',
                filterKey: 'country',
                emptyId: 'artistsEmpty',
                searchFields: ['name', 'country'],
                dateKey: 'created',
                titleKey: 'name'
            }),
            initCollectionFilters('#albumsGrid', '.album-card', {
                searchId: 'albumSearch',
                filterId: 'yearFilter',
                filterKey: 'year',
                emptyId: 'albumsEmpty',
                searchFields: ['search'],
                dateKey: 'released',
                titleKey: 'title'
            }),
            initArtistDetails(),
            initContactPage(),
            initPoliciesPage(),
            initStories(),
            initAuthForms()
        ];
        cleanups.forEach(cleanup => {
            if (typeof cleanup === 'function') pageCleanups.push(cleanup);
        });
    }

    function initSiteChrome() {
        const mobileMenu = $('.site-mobile-menu');

        function sync() {
            const currentPath = (window.location.pathname.replace(/\/+$/, '') || '/').toLowerCase();
            $$('[data-nav-path]').forEach(link => {
                const targetPath = (link.dataset.navPath || '/').replace(/\/+$/, '').toLowerCase() || '/';
                const active = targetPath === '/'
                    ? currentPath === '/'
                    : currentPath === targetPath || currentPath.startsWith(`${targetPath}/`);
                link.classList.toggle('is-active', active);
                if (active) link.setAttribute('aria-current', 'page');
                else link.removeAttribute('aria-current');
            });
        }

        on(document, 'click', event => {
            const menu = event.target.closest('.site-mobile-menu');
            const profile = event.target.closest('.site-profile-menu');

            if (mobileMenu?.open && !menu) mobileMenu.open = false;
            if (event.target.closest('.site-mobile-links a, .site-mobile-actions a')) mobileMenu.open = false;

            $$('.site-profile-menu[open]').forEach(item => {
                if (item !== profile) item.open = false;
            });
        });

        on(document, 'keydown', event => {
            if (event.key !== 'Escape') return;
            const mobileWasOpen = Boolean(mobileMenu?.open);
            const openProfile = $$('.site-profile-menu[open]')[0];
            const profileHadFocus = openProfile?.contains(document.activeElement);
            $$('.site-profile-menu[open]').forEach(item => { item.open = false; });
            if (profileHadFocus) $('summary', openProfile)?.focus();
            if (mobileWasOpen) {
                mobileMenu.open = false;
                $('summary', mobileMenu)?.focus();
            }
        });

        sync();
        return sync;
    }

    function initBackToTop() {
        const button = $('#backToTop');
        if (!button) return;

        let ticking = false;
        function toggle() {
            button.classList.toggle('is-visible', window.scrollY > 300);
            ticking = false;
        }

        on(window, 'scroll', () => {
            if (ticking) return;
            requestAnimationFrame(toggle);
            ticking = true;
        }, { passive: true });

        on(button, 'click', () => {
            window.scrollTo({ top: 0, behavior: reducedMotion ? 'auto' : 'smooth' });
        });

        toggle();
    }

    function initSearchForms() {
        on(document, 'submit', event => {
            if (event.target.matches('form[data-prevent-submit]')) event.preventDefault();
        });
    }

    function initHeroPointer() {
        if (reducedMotion || !window.matchMedia('(pointer: fine)').matches) return;

        const heroes = $$('.artists-hero');
        const controller = new AbortController();
        const animationFrames = new Set();

        heroes.forEach(hero => {
            let animationFrame = 0;

            on(hero, 'pointermove', event => {
                if (animationFrame) return;
                const clientX = event.clientX;
                const clientY = event.clientY;
                animationFrame = requestAnimationFrame(() => {
                    animationFrames.delete(animationFrame);
                    const rect = hero.getBoundingClientRect();
                    hero.style.setProperty('--mouse-x', `${clientX - rect.left}px`);
                    hero.style.setProperty('--mouse-y', `${clientY - rect.top}px`);
                    animationFrame = 0;
                });
                animationFrames.add(animationFrame);
            }, { passive: true, signal: controller.signal });

            on(hero, 'pointerleave', () => {
                cancelAnimationFrame(animationFrame);
                animationFrames.delete(animationFrame);
                animationFrame = 0;
                hero.style.setProperty('--mouse-x', '-1000px');
                hero.style.setProperty('--mouse-y', '-1000px');
            }, { signal: controller.signal });
        });

        return () => {
            controller.abort();
            animationFrames.forEach(frame => cancelAnimationFrame(frame));
            animationFrames.clear();
        };
    }

    function initHeroFilmstrip() {
        const carousel = $('.home-hero--filmstrip');
        const viewport = $('.home-hero__viewport', carousel);
        const track = $('#heroFilmstrip');
        if (!carousel || !viewport || !track) return;

        if (reducedMotion) return;

        const originalItems = Array.from(track.children);
        originalItems.forEach(item => track.appendChild(item.cloneNode(true)));
        const cards = $$('.home-hero__frame', track);
        const controller = new AbortController();
        let currentX = 0;
        let setWidth = 0;
        let animationFrame = 0;
        let lastTime = 0;
        let initialized = false;

        function measure() {
            const styles = getComputedStyle(track);
            const gap = parseFloat(styles.columnGap || styles.gap) || 0;
            setWidth = originalItems.reduce((total, item) => total + item.offsetWidth + gap, 0);
            if (!setWidth) return;

            if (!initialized) {
                const featured = originalItems[3] || originalItems[0];
                currentX = viewport.clientWidth / 2 - featured.offsetLeft - featured.offsetWidth / 2;
                initialized = true;
            } else {
                currentX = -(Math.abs(currentX) % setWidth);
            }

            track.style.transform = `translate3d(${currentX}px, 0, 0)`;
            updateCards();
        }

        function updateCards() {
            const viewportCenter = viewport.clientWidth / 2;
            cards.forEach(card => {
                const cardCenter = card.offsetLeft + currentX + card.offsetWidth / 2;
                const distance = Math.max(-1, Math.min(1, (cardCenter - viewportCenter) / viewportCenter));
                const absoluteDistance = Math.abs(distance);
                card.style.transform = `perspective(1100px) translateZ(${-absoluteDistance * 38}px) rotateY(${distance * -18}deg) scale(${1 - absoluteDistance * 0.07})`;
                card.style.opacity = String(1 - Math.pow(absoluteDistance, 2) * 0.28);
            });
        }

        function animate(time) {
            animationFrame = 0;
            if (!lastTime) lastTime = time;
            const delta = Math.min((time - lastTime) / 1000, 0.05);
            lastTime = time;
            const speed = Math.max(26, Math.min(52, viewport.clientWidth * 0.035));
            currentX -= speed * delta;
            if (currentX <= -setWidth) currentX += setWidth;
            track.style.transform = `translate3d(${currentX}px, 0, 0)`;
            updateCards();
            animationFrame = requestAnimationFrame(animate);
        }

        function syncAnimation() {
            if (document.hidden) {
                cancelAnimationFrame(animationFrame);
                animationFrame = 0;
                lastTime = 0;
            } else if (!animationFrame) {
                lastTime = 0;
                animationFrame = requestAnimationFrame(animate);
            }
        }

        on(document, 'visibilitychange', syncAnimation, { signal: controller.signal });

        const observer = new ResizeObserver(measure);
        observer.observe(viewport);
        observer.observe(originalItems[0]);
        measure();
        syncAnimation();

        return () => {
            controller.abort();
            observer.disconnect();
            cancelAnimationFrame(animationFrame);
        };
    }

    function initHeroMusicalNotes() {
        const layer = $('.home-hero__notes');
        if (!layer || layer.dataset.initialized) return;
        layer.dataset.initialized = 'true';

        const symbols = ['♪', '♫', '♩', '♬'];
        const colors = ['#e11d48', '#7c3aed', '#f97316'];
        const count = window.matchMedia('(max-width: 639px)').matches ? 7 : 12;
        const fragment = document.createDocumentFragment();

        for (let index = 0; index < count; index++) {
            const note = document.createElement('span');
            note.className = 'home-hero__note';
            note.textContent = symbols[Math.floor(Math.random() * symbols.length)];
            note.style.setProperty('--note-x', `${4 + Math.random() * 92}%`);
            note.style.setProperty('--note-y', `${8 + Math.random() * 82}%`);
            note.style.setProperty('--note-size', `${16 + Math.random() * 18}px`);
            note.style.setProperty('--note-duration', `${8 + Math.random() * 7}s`);
            note.style.setProperty('--note-delay', `${-Math.random() * 12}s`);
            note.style.setProperty('--note-color', colors[index % colors.length]);
            fragment.appendChild(note);
        }

        layer.appendChild(fragment);
    }

    function initHomeBackground() {
        const section = $('.top-albums-section');
        if (!section || !window.matchMedia('(min-width: 768px)').matches) return;

        const container = document.createElement('div');
        container.className = 'bars-bg-container';
        container.setAttribute('aria-hidden', 'true');

        const barsConfig = [
            { dur: '2.8s', min: 0.35, max: 0.75 },
            { dur: '3.4s', min: 0.25, max: 0.65 },
            { dur: '2.1s', min: 0.40, max: 0.90 },
            { dur: '3.8s', min: 0.20, max: 0.55 },
            { dur: '2.5s', min: 0.50, max: 1.00 },
            { dur: '3.1s', min: 0.30, max: 0.70 },
            { dur: '2.9s', min: 0.35, max: 0.80 },
            { dur: '3.6s', min: 0.45, max: 0.95 },
            { dur: '2.3s', min: 0.25, max: 0.60 },
            { dur: '3.2s', min: 0.35, max: 0.75 },
            { dur: '2.7s', min: 0.20, max: 0.50 },
            { dur: '3.5s', min: 0.30, max: 0.65 }
        ];

        const fragment = document.createDocumentFragment();
        barsConfig.forEach((config, index) => {
            const bar = document.createElement('span');
            bar.className = 'eq-bar';
            bar.style.setProperty('--i', index + 1);
            bar.style.setProperty('--dur', config.dur);
            bar.style.setProperty('--min-h', config.min);
            bar.style.setProperty('--max-h', config.max);
            fragment.appendChild(bar);
        });

        container.appendChild(fragment);
        section.prepend(container);
    }

    function initVinylPlayers() {
        const timers = [];
        $$('.vinyl-player-card').forEach(card => {
            const playButton = $('.play-pause-btn', card);
            const iconPlay = $('.icon-play', card);
            const iconPause = $('.icon-pause', card);
            const progressFill = $('.progress-bar-fill', card);
            const timeCurrent = $('.time.current', card);
            if (!playButton || !iconPlay || !iconPause || !progressFill || !timeCurrent) return;

            let isPlaying = false;
            let timer = null;
            let seconds = 0;
            const totalSeconds = 225;

            on(playButton, 'click', () => {
                isPlaying = !isPlaying;
                card.classList.toggle('is-playing', isPlaying);
                iconPlay.style.display = isPlaying ? 'none' : 'block';
                iconPause.style.display = isPlaying ? 'block' : 'none';

                if (!isPlaying) {
                    clearInterval(timer);
                    return;
                }

                timer = setInterval(() => {
                    if (seconds >= totalSeconds) return;
                    seconds++;
                    progressFill.style.width = `${(seconds / totalSeconds) * 100}%`;
                    const minutes = Math.floor(seconds / 60);
                    const remainder = seconds % 60;
                    timeCurrent.textContent = `${minutes}:${remainder < 10 ? '0' : ''}${remainder}`;
                }, 1000);
                timers.push(timer);
            });
        });

        return () => timers.forEach(timer => clearInterval(timer));
    }

    function initCollectionFilters(gridSelector, cardSelector, options) {
        const grid = $(gridSelector);
        const bar = $('.filter-bar');
        if (!grid || !bar) return;

        const searchInput = $(`#${options.searchId}`);
        const filterSelect = $(`#${options.filterId}`);
        const sortSelect = $('#sortSelect');
        const resetButton = $('#resetFilters');
        const countElement = $('#resultCount');
        const emptyElement = $(`#${options.emptyId}`);
        const cards = $$(cardSelector, grid);
        const state = { query: '', type: 'all', filter: '', sort: 'newest' };
        let searchTimer;

        function matches(card) {
            const data = card.dataset;
            if (state.query) {
                const searchable = options.searchFields.map(field => data[field] || '').join(' ').toLowerCase();
                if (!searchable.includes(state.query)) return false;
            }
            if (state.type !== 'all' && data.type !== state.type) return false;
            if (state.filter && data[options.filterKey] !== state.filter) return false;
            return true;
        }

        function compare(a, b) {
            const first = a.dataset;
            const second = b.dataset;
            switch (state.sort) {
                case 'oldest': return first[options.dateKey].localeCompare(second[options.dateKey]);
                case 'name-asc':
                case 'title-asc': return first[options.titleKey].localeCompare(second[options.titleKey], 'fa');
                case 'name-desc':
                case 'title-desc': return second[options.titleKey].localeCompare(first[options.titleKey], 'fa');
                default: return second[options.dateKey].localeCompare(first[options.dateKey]);
            }
        }

        function apply() {
            const visible = [];
            cards.forEach(card => {
                const show = matches(card);
                card.hidden = !show;
                if (show) visible.push(card);
            });

            visible.sort(compare).forEach(card => grid.appendChild(card));
            cards.filter(card => card.hidden).forEach(card => grid.appendChild(card));

            visible.forEach(card => {
                card.classList.remove('is-entering');
                void card.offsetWidth;
                card.classList.add('is-entering');
            });

            if (countElement) countElement.textContent = visible.length.toLocaleString('fa-IR');
            if (emptyElement) emptyElement.hidden = visible.length > 0;
            if (resetButton) {
                resetButton.hidden = !state.query && state.type === 'all' && !state.filter && state.sort === 'newest';
            }
        }

        on(searchInput, 'input', event => {
            clearTimeout(searchTimer);
            searchTimer = setTimeout(() => {
                state.query = event.target.value.trim().toLowerCase();
                apply();
            }, 150);
        });

        on(bar, 'click', event => {
            const button = event.target.closest('.chip');
            if (!button) return;
            state.type = button.dataset.value;
            $$('.chip', bar).forEach(chip => chip.classList.toggle('is-active', chip === button));
            apply();
        });

        on(filterSelect, 'change', event => {
            state.filter = event.target.value;
            apply();
        });

        on(sortSelect, 'change', event => {
            state.sort = event.target.value;
            apply();
        });

        on(resetButton, 'click', () => {
            state.query = '';
            state.type = 'all';
            state.filter = '';
            state.sort = 'newest';
            if (searchInput) searchInput.value = '';
            if (filterSelect) filterSelect.value = '';
            if (sortSelect) sortSelect.value = 'newest';
            $$('.chip', bar).forEach(chip => chip.classList.toggle('is-active', chip.dataset.value === 'all'));
            apply();
        });

        apply();
        return () => clearTimeout(searchTimer);
    }

    function initArtistDetails() {
        const page = $('.ad-page');
        if (!page) return;
        const controller = new AbortController();
        const section = $('#artistAlbums');
        if (!section) return () => controller.abort();
        const slot = $('[data-albums-slot]', section);
        const skeleton = $('[data-albums-skeleton]', section);
        const message = $('[data-albums-message]', section);
        const retry = $('[data-albums-retry]', section);
        const count = $('[data-albums-count]', section);
        if (!slot || !skeleton || !message || !retry || !count) return () => controller.abort();

        let loaded = false;
        let loading = false;
        let observer;

        function showEmpty() {
            loaded = true;
            section.dataset.state = 'empty';
            skeleton.hidden = true;
            slot.hidden = true;
            slot.replaceChildren();
            message.textContent = 'هنوز آلبومی برای این هنرمند ثبت نشده است.';
            message.hidden = false;
            retry.hidden = true;
            count.hidden = true;
        }

        async function loadAlbums() {
            if (loaded || loading || controller.signal.aborted) return;

            loading = true;
            observer?.disconnect();
            section.dataset.state = 'loading';
            section.setAttribute('aria-busy', 'true');
            skeleton.hidden = false;
            slot.hidden = true;
            message.hidden = true;
            retry.hidden = true;
            count.hidden = true;

            try {
                const response = await fetch(section.dataset.albumsUrl, {
                    headers: { Accept: 'text/html' },
                    credentials: 'same-origin',
                    signal: controller.signal
                });
                if (!response.ok) throw new Error(response.statusText);

                const html = (await response.text()).trim();
                if (controller.signal.aborted) return;
                if (!html) {
                    showEmpty();
                    return;
                }

                const template = document.createElement('template');
                template.innerHTML = html;
                const albumCount = template.content.querySelectorAll('.ad-album').length;
                if (!albumCount) {
                    showEmpty();
                    return;
                }

                slot.replaceChildren(template.content.cloneNode(true));
                skeleton.hidden = true;
                slot.hidden = false;
                count.textContent = `${albumCount.toLocaleString('fa-IR')} آلبوم`;
                count.hidden = false;
                loaded = true;
                section.dataset.state = 'loaded';
            } catch {
                if (controller.signal.aborted) return;
                section.dataset.state = 'error';
                skeleton.hidden = true;
                slot.hidden = true;
                message.textContent = 'بارگذاری آلبوم‌ها ممکن نشد. لطفاً دوباره تلاش کنید.';
                message.hidden = false;
                retry.hidden = false;
            } finally {
                loading = false;
                if (!controller.signal.aborted) section.setAttribute('aria-busy', 'false');
            }
        }

        on(retry, 'click', loadAlbums);

        if ('IntersectionObserver' in window) {
            observer = new IntersectionObserver(entries => {
                if (!entries[0].isIntersecting) return;
                observer.disconnect();
                loadAlbums();
            }, { rootMargin: '240px 0px' });
            observer.observe(section);
        } else {
            loadAlbums();
        }

        return () => {
            observer?.disconnect();
            controller.abort();
        };
    }

    function initMusicPlayer() {
        const player = $('#musicPlayer');
        const audio = $('#audio');
        if (!player || !audio) return () => {};

        const titleElement = $('#apTitle');
        const artistElement = $('#apSub');
        const coverElement = $('#apCover');
        const toggle = $('#apToggle');
        const previousButton = $('#apPrev');
        const nextButton = $('#apNext');
        const closeButton = $('#apClose');
        const seek = $('#apSeek');
        const currentTime = $('#apCur');
        const duration = $('#apDur');
        const fill = $('#apFill');
        let queue = [];
        let currentSrc = '';
        let metadata = { artist: '', album: '', cover: '' };
        let closeTimer;

        const formatTime = seconds => Number.isFinite(seconds)
            ? `${Math.floor(seconds / 60)}:${String(Math.floor(seconds % 60)).padStart(2, '0')}`
            : '0:00';

        function safePlay() {
            if (!audio.src) return;
            const promise = audio.play();
            if (promise && typeof promise.catch === 'function') promise.catch(() => {});
        }

        function togglePlayback() {
            if (audio.paused) safePlay();
            else audio.pause();
        }

        function closePlayer() {
            player.hidden = true;
            player.classList.remove('is-loading');
            audio.pause();
            if (audio.readyState > 0) audio.currentTime = 0;
            currentSrc = '';
            queue = [];
            metadata = { artist: '', album: '', cover: '' };
            audio.removeAttribute('src');
            audio.load();
            setProgress(0);
            setCover('');
            if (titleElement) titleElement.textContent = '';
            if (artistElement) artistElement.textContent = '';
            if (currentTime) currentTime.textContent = '0:00';
            if (duration) duration.textContent = '0:00';
            sync();
            closeLyrics(true);
            if ('mediaSession' in navigator) {
                navigator.mediaSession.metadata = null;
                navigator.mediaSession.playbackState = 'none';
            }
        }

        function setProgress(percent) {
            if (seek) {
                seek.value = percent;
                seek.style.setProperty('--p', `${percent}%`);
            }
            if (fill) fill.style.width = `${percent}%`;
        }

        function setCover(url) {
            if (!coverElement) return;
            coverElement.replaceChildren();
            if (url) {
                const image = document.createElement('img');
                image.src = url;
                image.alt = '';
                coverElement.appendChild(image);
            } else {
                const placeholder = document.createElement('span');
                placeholder.textContent = '♪';
                placeholder.setAttribute('aria-hidden', 'true');
                coverElement.appendChild(placeholder);
            }
        }

        function sync() {
            const playing = !audio.paused;
            player.classList.toggle('is-playing', playing);
            $$('[data-track-src]').forEach(item => {
                const active = item.dataset.trackSrc === currentSrc;
                item.classList.toggle('is-active', active);
                item.classList.toggle('is-playing', active && playing);
            });
        }

        function load(item, nextQueue, autoplay = true) {
            if (!item || !item.dataset.trackSrc) return;
            const list = item.closest('[data-track-list]');
            queue = nextQueue.length ? nextQueue : [item];
            currentSrc = item.dataset.trackSrc;
            metadata = {
                artist: list?.dataset.artist || '',
                album: list?.dataset.album || '',
                cover: list?.dataset.cover || ''
            };
            audio.src = currentSrc;

            if (titleElement) {
                titleElement.textContent = item.dataset.title || '';
                titleElement.classList.remove('swap');
                void titleElement.offsetWidth;
                titleElement.classList.add('swap');
            }
            if (artistElement) artistElement.textContent = metadata.artist;
            setCover(metadata.cover);
            setProgress(0);
            if (currentTime) currentTime.textContent = '0:00';
            if (duration) duration.textContent = '0:00';
            player.hidden = false;
            sync();

            if ('mediaSession' in navigator && typeof MediaMetadata !== 'undefined') {
                navigator.mediaSession.metadata = new MediaMetadata({
                    title: item.dataset.title || '',
                    artist: metadata.artist,
                    album: metadata.album,
                    artwork: metadata.cover ? [{ src: metadata.cover }] : []
                });
            }

            if (autoplay) safePlay();
        }

        on(document, 'click', event => {
            const button = event.target.closest('[data-track-play]');
            if (!button) return;
            const item = button.closest('[data-track-src]');
            if (!item) return;
            const list = item.closest('[data-track-list]');
            const nextQueue = list ? $$('[data-track-src]', list).filter(track => track.dataset.trackSrc) : [item];
            if (item.dataset.trackSrc === currentSrc) togglePlayback();
            else load(item, nextQueue);
        });

        on(toggle, 'click', () => {
            if (currentSrc) togglePlayback();
        });

        on(previousButton, 'click', () => {
            const index = queue.findIndex(item => item.dataset.trackSrc === currentSrc);
            if (audio.currentTime > 3) audio.currentTime = 0;
            else if (index > 0) load(queue[index - 1], queue);
        });

        on(nextButton, 'click', () => {
            const index = queue.findIndex(item => item.dataset.trackSrc === currentSrc);
            if (index >= 0 && index < queue.length - 1) load(queue[index + 1], queue);
        });

        on(closeButton, 'click', closePlayer);

        on(audio, 'play', sync);
        on(audio, 'pause', sync);
        on(audio, 'waiting', () => player.classList.add('is-loading'));
        on(audio, 'playing', () => player.classList.remove('is-loading'));
        on(audio, 'ended', () => {
            const index = queue.findIndex(item => item.dataset.trackSrc === currentSrc);
            if (index >= 0 && index < queue.length - 1) load(queue[index + 1], queue);
            else closePlayer();
        });
        on(audio, 'loadedmetadata', () => {
            if (duration) duration.textContent = formatTime(audio.duration);
        });
        on(audio, 'timeupdate', () => {
            if (currentTime) currentTime.textContent = formatTime(audio.currentTime);
            if (audio.duration) setProgress((audio.currentTime / audio.duration) * 100);
        });
        on(seek, 'input', () => {
            if (!audio.duration) return;
            audio.currentTime = (seek.value / 100) * audio.duration;
            setProgress(Number(seek.value));
        });

        const modal = $('#lyricsModal');
        const modalTitle = $('#lmTitle');
        const modalBody = $('#lmBody');
        let lastFocus = null;

        function openLyrics() {
            if (!modal) return;
            clearTimeout(closeTimer);
            lastFocus = document.activeElement;
            modal.hidden = false;
            requestAnimationFrame(() => modal.classList.add('is-open'));
            document.body.style.overflow = 'hidden';
            if (modalBody) modalBody.focus();
        }

        function closeLyrics(immediate = false) {
            if (!modal) return;
            clearTimeout(closeTimer);
            modal.classList.remove('is-open');
            document.body.style.overflow = '';
            if (immediate) {
                modal.hidden = true;
                return;
            }
            closeTimer = setTimeout(() => {
                modal.hidden = true;
                if (lastFocus?.isConnected) lastFocus.focus();
            }, 250);
        }

        on(document, 'click', event => {
            const button = event.target.closest('[data-track-lyrics]');
            if (!button || !modal) return;
            const item = button.closest('[data-track-src]');
            if (!item) return;
            const template = $('[data-track-lyrics-template]', item);
            const text = template?.content ? template.content.textContent.trim() : '';
            if (modalTitle) modalTitle.textContent = item.dataset.title || '';
            if (modalBody) {
                modalBody.textContent = text || 'متنی ثبت نشده است.';
                modalBody.scrollTop = 0;
            }
            openLyrics();
        });

        on(modal, 'click', event => {
            if (event.target.closest('[data-close]')) closeLyrics();
        });

        const ignoredTags = ['INPUT', 'TEXTAREA', 'SELECT', 'BUTTON', 'A'];
        on(document, 'keydown', event => {
            if (event.code !== 'Space' || !currentSrc || ignoredTags.includes(event.target.tagName)) return;
            if (modal && !modal.hidden) return;
            event.preventDefault();
            togglePlayback();
        });

        on(document, 'keydown', event => {
            if (modal && event.key === 'Escape' && !modal.hidden) closeLyrics();
        });

        if ('mediaSession' in navigator) {
            const mediaSession = navigator.mediaSession;
            const setHandler = (action, handler) => {
                try { mediaSession.setActionHandler(action, handler); } catch {}
            };
            setHandler('play', safePlay);
            setHandler('pause', () => audio.pause());
            setHandler('previoustrack', () => previousButton.click());
            setHandler('nexttrack', () => nextButton.click());
        }

        return () => closeLyrics(true);
    }

    function initPublicNavigation() {
        const content = $('#publicContent');
        if (!content) return;
        content.style.overflowAnchor = 'none';

        let latestRequest = 0;
        let controller;
        let currentPage = `${window.location.pathname}${window.location.search}`;
        const scrollPositions = new Map();
        if ('scrollRestoration' in history) history.scrollRestoration = 'manual';

        function canNavigate(link) {
            if (!link || link.hasAttribute('download') || link.getAttribute('target') === '_blank') return false;
            if (link.getAttribute('href')?.startsWith('#')) return false;
            if (link.getAttribute('target') && link.getAttribute('target') !== '_self') return false;
            if (link.rel.split(/\s+/).includes('external')) return false;
            const url = new URL(link.href);
            if (url.pathname === window.location.pathname && url.search === window.location.search && url.hash) return false;
            return (url.protocol === 'http:' || url.protocol === 'https:')
                && url.origin === window.location.origin
                && url.href !== window.location.href;
        }

        function preparePageStyles(nextDocument) {
            const currentLinks = $$('link[data-page-style]', document.head);
            const nextLinks = $$('link[data-page-style]', nextDocument.head);
            const desiredHrefs = new Set(nextLinks.map(link => new URL(link.getAttribute('href'), window.location.origin).href));
            const pending = nextLinks.map(source => {
                const href = new URL(source.getAttribute('href'), window.location.origin).href;
                let link = currentLinks.find(candidate => candidate.href === href);
                if (!link) {
                    link = source.cloneNode(true);
                    document.head.appendChild(link);
                }
                if (link.sheet) return Promise.resolve();
                return new Promise(resolve => {
                    const done = () => {
                        link.removeEventListener('load', done);
                        link.removeEventListener('error', done);
                        resolve();
                    };
                    link.addEventListener('load', done, { once: true });
                    link.addEventListener('error', done, { once: true });
                });
            });

            return Promise.all(pending).then(() => () => {
                $$('link[data-page-style]', document.head).forEach(link => {
                    if (!desiredHrefs.has(link.href)) link.remove();
                });
            });
        }

        function scrollToTarget(target) {
            const headerHeight = $('.site-header')?.getBoundingClientRect().height || 0;
            const top = target.getBoundingClientRect().top + window.scrollY - headerHeight - 16;
            window.scrollTo({ top: Math.max(0, top), behavior: 'instant' });
        }

        async function navigate(url, options) {
            const requestId = ++latestRequest;
            if (controller) controller.abort();
            controller = new AbortController();
            content.setAttribute('aria-busy', 'true');

            try {
                const response = await fetch(url, {
                    headers: { Accept: 'text/html' },
                    credentials: 'same-origin',
                    signal: controller.signal
                });
                if (!response.ok || !response.headers.get('content-type')?.includes('text/html')) {
                    throw new Error('Page navigation failed');
                }
                if (response.redirected) {
                    content.setAttribute('aria-busy', 'false');
                    window.location.assign(response.url);
                    return;
                }

                const documentHtml = await response.text();
                if (requestId !== latestRequest) return;
                const nextDocument = new DOMParser().parseFromString(documentHtml, 'text/html');
                const nextContent = nextDocument.querySelector('#publicContent');
                if (!nextContent) throw new Error('Page content is missing');

                const removeOldPageStyles = await preparePageStyles(nextDocument);
                if (requestId !== latestRequest) return;
                closeMusicPlayer();
                pageCleanups.splice(0).forEach(cleanup => cleanup());
                document.body.style.overflow = '';
                removeOldPageStyles();
                content.innerHTML = nextContent.innerHTML;
                content.setAttribute('aria-busy', 'false');
                document.title = nextDocument.title;
                const description = nextDocument.querySelector('meta[name="description"]');
                document.querySelector('meta[name="description"]')?.setAttribute('content', description?.content || '');

                if (options.history === 'push') {
                    scrollPositions.set(window.location.href, window.scrollY);
                    history.pushState({ publicNavigation: true }, '', url);
                }
                const destination = new URL(url);
                currentPage = `${destination.pathname}${destination.search}`;

                syncSiteNavigation();
                initPublicPage();
                if (window.jQuery?.validator?.unobtrusive) jQuery.validator.unobtrusive.parse(content);
                const target = destination.hash ? document.getElementById(decodeURIComponent(destination.hash.slice(1))) : null;
                if (target) scrollToTarget(target);
                else window.scrollTo({ top: options.scroll || 0, behavior: 'instant' });
                content.focus({ preventScroll: true });
            } catch (error) {
                if (error.name === 'AbortError' || requestId !== latestRequest) return;
                content.setAttribute('aria-busy', 'false');
                window.location.assign(url);
            }
        }

        on(document, 'click', event => {
            if (event.defaultPrevented || event.button !== 0 || event.metaKey || event.ctrlKey || event.shiftKey || event.altKey) return;
            const link = event.target.closest('a[href]');
            if (!canNavigate(link)) return;
            event.preventDefault();
            navigate(link.href, { history: 'push', scroll: 0 });
        });

        on(window, 'scroll', () => {
            scrollPositions.set(window.location.href, window.scrollY);
        }, { passive: true });

        on(window, 'popstate', () => {
            const url = new URL(window.location.href);
            if (`${url.pathname}${url.search}` === currentPage) {
                const target = url.hash ? document.getElementById(decodeURIComponent(url.hash.slice(1))) : null;
                if (target) scrollToTarget(target);
                return;
            }
            const scroll = scrollPositions.get(url.href) || 0;
            navigate(url.href, { history: 'none', scroll });
        });
    }

    function initContactPage() {
        const counter = $('#charCounter');
        const messageField = $('#TextMessage');
        const form = $('#contactForm');
        const submitButton = $('#submitBtn');
        const submitLabel = $('.contact-submit__label', submitButton);
        const maxLength = 1000;

        function updateCounter() {
            if (!counter || !messageField) return;
            const length = messageField.value.length;
            counter.textContent = `${length.toLocaleString('fa-IR')} / ${maxLength.toLocaleString('fa-IR')}`;
            counter.classList.toggle('is-over', length > maxLength);
        }

        on(messageField, 'input', updateCounter);
        on(form, 'submit', () => {
            if (!form.checkValidity() || submitButton.disabled) return;
            submitButton.disabled = true;
            submitButton.classList.add('is-loading');
            submitButton.setAttribute('aria-busy', 'true');
            form.setAttribute('aria-busy', 'true');
            if (submitLabel) submitLabel.textContent = 'در حال ارسال...';
        });

        const faqItems = $$('.faq-item');
        const duration = reducedMotion ? 0 : 350;
        const easing = 'cubic-bezier(0.4, 0, 0.2, 1)';

        function openItem(item) {
            const content = $('.faq-content', item);
            if (!content) return;
            item.open = true;
            item.classList.add('is-open');
            if (item.animation) item.animation.cancel();
            const height = content.offsetHeight;
            item.animation = content.animate(
                [{ height: '0px', opacity: 0 }, { height: `${height}px`, opacity: 1 }],
                { duration, easing }
            );
            item.animation.onfinish = () => { item.animation = null; };
        }

        function closeItem(item) {
            const content = $('.faq-content', item);
            if (!content) return;
            item.classList.remove('is-open');
            if (item.animation) item.animation.cancel();
            const height = content.offsetHeight;
            item.animation = content.animate(
                [{ height: `${height}px`, opacity: 1 }, { height: '0px', opacity: 0 }],
                { duration, easing }
            );
            item.animation.onfinish = () => {
                item.open = false;
                item.animation = null;
            };
        }

        faqItems.forEach(item => {
            if (item.open) item.classList.add('is-open');
            const summary = $('summary', item);
            on(summary, 'click', event => {
                event.preventDefault();
                if (item.classList.contains('is-open')) {
                    closeItem(item);
                    return;
                }
                faqItems.forEach(other => {
                    if (other !== item && other.classList.contains('is-open')) closeItem(other);
                });
                openItem(item);
            });
        });

        updateCounter();
    }

    function initPoliciesPage() {
        const page = $('.policies-page');
        if (!page) return;
        const progress = $('#policiesProgress');
        const links = $$('.policies-toc a', page);
        const sections = links.map(link => document.getElementById(link.hash.slice(1))).filter(Boolean);
        const controller = new AbortController();
        let ticking = false;

        function update() {
            const scrollable = document.documentElement.scrollHeight - window.innerHeight;
            if (progress) progress.style.transform = `scaleX(${scrollable > 0 ? Math.min(window.scrollY / scrollable, 1) : 0})`;

            const marker = window.scrollY + Math.min(window.innerHeight * 0.3, 180);
            let active = sections[0];
            sections.forEach(section => {
                if (section.getBoundingClientRect().top + window.scrollY <= marker) active = section;
            });
            links.forEach(link => {
                const current = active && link.hash === `#${active.id}`;
                link.classList.toggle('is-active', Boolean(current));
                if (current) link.setAttribute('aria-current', 'location');
                else link.removeAttribute('aria-current');
            });
            ticking = false;
        }

        on(window, 'scroll', () => {
            if (ticking) return;
            ticking = true;
            requestAnimationFrame(update);
        }, { passive: true, signal: controller.signal });
        on(window, 'resize', update, { passive: true, signal: controller.signal });
        on($('#policiesPrint'), 'click', () => window.print(), { signal: controller.signal });
        update();

        return () => controller.abort();
    }

    function initStories() {
        const dataElement = $('#storiesData');
        const viewer = $('#storyViewer');
        if (!dataElement || !viewer) return;

        let stories;
        try {
            stories = JSON.parse(dataElement.textContent);
        } catch {
            return;
        }
        if (!Array.isArray(stories) || stories.length === 0) return;

        const media = $('#svMedia', viewer);
        const titleElement = $('#svTitle', viewer);
        const avatar = $('#svAvatar', viewer);
        const caption = $('#svCaption', viewer);
        const progress = $('#svProgress', viewer);
        const muteButton = $('#svMute', viewer);
        const previousButton = $('#svPrev', viewer);
        const nextButton = $('#svNext', viewer);
        const track = $('.stories-bar-track');
        if (!media || !titleElement || !avatar || !caption || !progress || !muteButton || !previousButton || !nextButton || !track) return;

        const imageDuration = 5000;
        const holdDelay = 200;
        const soundCookie = 'story_sound';
        const mutedIcon = '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M11 5 6 9H3v6h3l5 4V5z" fill="currentColor"/><line x1="23" y1="9" x2="17" y2="15"/><line x1="17" y1="9" x2="23" y2="15"/></svg>';
        const soundIcon = '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M11 5 6 9H3v6h3l5 4V5z" fill="currentColor"/><path d="M15.5 8.5a5 5 0 0 1 0 7"/><path d="M18.5 5.5a9 9 0 0 1 0 13"/></svg>';
        let current = -1;
        let timer = null;
        let animationFrame = null;
        let holdTimer = null;
        let held = false;
        let paused = false;
        let remaining = 0;
        let startedAt = 0;
        const controller = new AbortController();

        function getSound() {
            return document.cookie.split('; ').some(cookie => cookie === `${soundCookie}=on`);
        }

        function setSound(enabled) {
            document.cookie = `${soundCookie}=${enabled ? 'on' : 'off'}; path=/; max-age=31536000; SameSite=Lax`;
        }

        function setMuteIcon(muted) {
            muteButton.innerHTML = muted ? mutedIcon : soundIcon;
            muteButton.setAttribute('aria-label', muted ? 'پخش با صدا' : 'بی‌صدا');
        }

        function buildProgress() {
            progress.replaceChildren();
            stories.forEach(() => {
                const segment = document.createElement('div');
                segment.className = 'sv-seg';
                segment.appendChild(document.createElement('i'));
                progress.appendChild(segment);
            });
        }

        function setProgress(index, ratio) {
            Array.from(progress.children).forEach((segment, segmentIndex) => {
                segment.classList.toggle('done', segmentIndex < index);
                segment.firstElementChild.style.width = segmentIndex === index ? `${ratio * 100}%` : '';
            });
        }

        function stopTimers() {
            clearTimeout(timer);
            cancelAnimationFrame(animationFrame);
            timer = animationFrame = null;
        }

        function runImageTimer(index, milliseconds) {
            startedAt = performance.now() - (imageDuration - milliseconds);
            (function tick(now) {
                const ratio = Math.min((now - startedAt) / imageDuration, 1);
                setProgress(index, ratio);
                if (ratio < 1) animationFrame = requestAnimationFrame(tick);
            })(performance.now());
            timer = setTimeout(() => show(index + 1), milliseconds);
        }

        function pauseStory() {
            if (paused || current < 0) return;
            paused = true;
            viewer.classList.add('paused');
            const video = $('video', media);
            if (video) {
                video.pause();
                return;
            }
            if (timer) {
                remaining = Math.max(imageDuration - (performance.now() - startedAt), 0);
                stopTimers();
            }
        }

        function resumeStory() {
            if (!paused) return;
            paused = false;
            viewer.classList.remove('paused');
            const video = $('video', media);
            if (video) {
                video.play().catch(() => {});
                return;
            }
            if (remaining > 0 && current >= 0) runImageTimer(current, remaining);
        }

        function show(index) {
            if (index < 0 || index >= stories.length) {
                close();
                return;
            }

            stopTimers();
            paused = false;
            held = false;
            viewer.classList.remove('paused');
            current = index;
            const story = stories[index];
            titleElement.textContent = story.title || '';
            avatar.src = story.coverUrl || '';
            avatar.alt = story.title || '';
            caption.textContent = story.description || '';
            caption.hidden = !story.description;

            const oldVideo = $('video', media);
            if (oldVideo) {
                oldVideo.pause();
                oldVideo.removeAttribute('src');
                oldVideo.load();
            }

            media.replaceChildren();
            setProgress(index, 0);

            if (story.isVideo) {
                const video = document.createElement('video');
                video.preload = 'auto';
                video.playsInline = true;
                video.autoplay = true;
                video.muted = !getSound();
                video.src = story.contentUrl;
                muteButton.hidden = false;
                setMuteIcon(video.muted);
                on(video, 'timeupdate', () => {
                    if (video.duration) setProgress(index, video.currentTime / video.duration);
                });
                on(video, 'ended', () => show(index + 1));
                media.appendChild(video);
                const promise = video.play();
                if (promise && promise.catch) {
                    promise.catch(() => {
                        video.muted = true;
                        setMuteIcon(true);
                        video.play().catch(() => {});
                    });
                }
            } else {
                muteButton.hidden = true;
                const image = document.createElement('img');
                image.decoding = 'async';
                image.alt = story.title || '';
                on(image, 'load', () => {
                    if (current !== index) return;
                    remaining = imageDuration;
                    if (!paused) runImageTimer(index, imageDuration);
                });
                media.appendChild(image);
                image.src = story.contentUrl;
            }
        }

        function close() {
            stopTimers();
            paused = false;
            held = false;
            clearTimeout(holdTimer);
            viewer.classList.remove('paused');
            const video = $('video', media);
            if (video) {
                video.pause();
                video.removeAttribute('src');
                video.load();
            }
            media.replaceChildren();
            avatar.removeAttribute('src');
            viewer.hidden = true;
            document.body.style.overflow = '';
            current = -1;
        }

        function open(index) {
            if (!Number.isInteger(index) || index < 0 || index >= stories.length) return;
            buildProgress();
            viewer.hidden = false;
            document.body.style.overflow = 'hidden';
            show(index);
        }

        on(track, 'click', event => {
            const item = event.target.closest('.story-mini-item');
            if (item) open(Number(item.dataset.index));
        });

        on(track, 'keydown', event => {
            if (event.key !== 'Enter' && event.key !== ' ') return;
            const item = event.target.closest('.story-mini-item');
            if (!item) return;
            event.preventDefault();
            open(Number(item.dataset.index));
        });

        on(muteButton, 'click', () => {
            const video = $('video', media);
            if (!video) return;
            video.muted = !video.muted;
            setSound(!video.muted);
            setMuteIcon(video.muted);
        });

        on(viewer, 'contextmenu', event => event.preventDefault());
        on(viewer, 'dragstart', event => event.preventDefault());

        function startHold() {
            held = false;
            clearTimeout(holdTimer);
            holdTimer = setTimeout(() => {
                held = true;
                pauseStory();
            }, holdDelay);
        }

        function endHold() {
            clearTimeout(holdTimer);
            if (held) resumeStory();
        }

        [previousButton, nextButton].forEach(button => {
            on(button, 'pointerdown', startHold);
            on(button, 'pointerup', endHold);
            on(button, 'pointerleave', endHold);
            on(button, 'pointercancel', endHold);
        });

        on(previousButton, 'click', () => {
            if (held) {
                held = false;
                return;
            }
            show(current - 1);
        });

        on(nextButton, 'click', () => {
            if (held) {
                held = false;
                return;
            }
            show(current + 1);
        });

        $$('[data-sv-close]', viewer).forEach(button => on(button, 'click', close));
        on(document, 'keydown', event => {
            if (viewer.hidden) return;
            if (event.key === 'Escape') close();
            else if (event.key === 'ArrowLeft') show(current - 1);
            else if (event.key === 'ArrowRight') show(current + 1);
        }, { signal: controller.signal });

        return () => {
            controller.abort();
            close();
        };
    }

    const authStates = [];

    function initPasswordToggles() {
        $$('.login-toggle').forEach(button => {
            on(button, 'click', () => {
                const form = button.closest('form');
                if (!form) return;
                const input = button.dataset.toggleFor
                    ? form.elements.namedItem(button.dataset.toggleFor)
                    : $('input', button.closest('.login-input-wrap'));
                if (!input) return;
                const show = input.type === 'password';
                input.type = show ? 'text' : 'password';
                const label = form.id === 'loginForm' ? 'رمز عبور' : 'گذرواژه';
                button.setAttribute('aria-pressed', String(show));
                button.setAttribute('aria-label', show ? `پنهان کردن ${label}` : `نمایش ${label}`);
            });
        });
    }

    function initAuthForm(options) {
        const form = $(`#${options.formId}`);
        if (!form) return;

        const submitButton = $('#submitButton', form);
        const submitText = $('.login-submit-text', submitButton);
        if (!submitButton || !submitText) return;

        const fields = options.fields.map(field => ({
            ...field,
            input: form.elements.namedItem(field.name),
            container: $(`#${field.id}`, form)
        }));
        if (fields.some(field => !field.input || !field.container)) return;

        const originalText = submitText.textContent;
        const state = { submitting: false, timer: null };

        function setError(field, message) {
            const error = $('.login-error', field.container);
            if (!error) return;
            error.textContent = message || '';
            field.container.classList.toggle('login-field--invalid', Boolean(message));
        }

        function reset() {
            state.submitting = false;
            clearTimeout(state.timer);
            submitButton.classList.remove('is-loading');
            submitButton.removeAttribute('aria-busy');
            submitText.textContent = originalText;
        }

        function validate(values) {
            let firstInvalid = null;
            fields.forEach(field => {
                const message = field.validate(values[field.name], values);
                setError(field, message);
                if (message && !firstInvalid) firstInvalid = field.input;
            });
            return firstInvalid;
        }

        on(form, 'submit', event => {
            if (state.submitting) {
                event.preventDefault();
                event.stopImmediatePropagation();
                return;
            }

            const values = {};
            fields.forEach(field => { values[field.name] = field.input.value; });
            const firstInvalid = validate(values);
            if (!firstInvalid) return;

            event.preventDefault();
            event.stopImmediatePropagation();
            firstInvalid.focus();
        }, { capture: true });

        on(form, 'submit', event => {
            if (event.defaultPrevented || state.submitting) return;

            state.submitting = true;
            submitButton.classList.add('is-loading');
            submitButton.setAttribute('aria-busy', 'true');
            submitText.textContent = options.loadingText;
            state.timer = setTimeout(reset, options.timeout || 15000);
        });

        $$('.login-error', form).forEach(error => {
            if (error.textContent.trim()) error.closest('.login-field').classList.add('login-field--invalid');
        });

        if (options.formId === 'loginForm') {
            const identifier = form.elements.namedItem('Identifier');
            const password = form.elements.namedItem('Password');
            on(identifier, 'input', () => {
                if (identifier.value.trim()) setError(fields[0], '');
            });
            on(password, 'input', () => {
                if (password.value) setError(fields[1], '');
            });
        }

        authStates.push(reset);
        return () => {
            const index = authStates.indexOf(reset);
            if (index >= 0) authStates.splice(index, 1);
            reset();
        };
    }

    function initAuthForms() {
        initPasswordToggles();
        const cleanups = [];
        const collect = options => {
            const cleanup = initAuthForm(options);
            if (cleanup) cleanups.push(cleanup);
        };
        const emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
        const requiredEmail = value => {
            const email = value.trim();
            if (!email) return 'ایمیل را وارد کنید';
            return emailPattern.test(email) ? '' : 'فرمت ایمیل صحیح نیست';
        };
        const requiredPassword = value => value ? '' : 'رمز عبور را وارد کنید';
        const validateNewPassword = value => {
            if (!value) return 'رمز عبور جدید را وارد کنید';
            if (value.length < 8) return 'رمز عبور جدید باید حداقل ۸ کاراکتر باشد';
            if (value.length > 100) return 'رمز عبور جدید نباید بیشتر از ۱۰۰ کاراکتر باشد';
            return '';
        };

        collect({
            formId: 'loginForm',
            loadingText: 'در حال ورود...',
            timeout: 10000,
            fields: [
                { name: 'Identifier', id: 'identifierField', validate: value => value.trim() ? '' : 'نام کاربری یا ایمیل را وارد کنید' },
                { name: 'Password', id: 'passwordField', validate: requiredPassword }
            ]
        });

        collect({
            formId: 'registerForm',
            loadingText: 'در حال ثبتنام...',
            fields: [
                {
                    name: 'Username',
                    id: 'usernameField',
                    validate: value => {
                        const username = value.trim();
                        if (!username) return 'نام کاربری را وارد کنید';
                        if (username.length < 3 || username.length > 50) return 'نام کاربری باید بین ۳ تا ۵۰ کاراکتر باشد';
                        return '';
                    }
                },
                { name: 'Email', id: 'emailField', validate: requiredEmail },
                {
                    name: 'Password',
                    id: 'passwordField',
                    validate: value => {
                        if (!value) return 'رمز عبور را وارد کنید';
                        if (value.length < 8) return 'رمز عبور باید حداقل ۸ کاراکتر باشد';
                        if (value.length > 100) return 'رمز عبور نباید بیشتر از ۱۰۰ کاراکتر باشد';
                        return '';
                    }
                }
            ]
        });

        collect({
            formId: 'changeForm',
            loadingText: 'در حال تغییر...',
            fields: [
                { name: 'OldPassword', id: 'oldPasswordField', validate: value => value ? '' : 'رمز عبور فعلی را وارد کنید' },
                {
                    name: 'NewPassword',
                    id: 'newPasswordField',
                    validate: (value, values) => {
                        const message = validateNewPassword(value);
                        if (message) return message;
                        return value === values.OldPassword ? 'رمز جدید باید با رمز فعلی متفاوت باشد' : '';
                    }
                }
            ]
        });

        ['forgotForm', 'resendForm'].forEach(formId => {
            collect({
                formId,
                loadingText: 'در حال ارسال...',
                fields: [{ name: 'Email', id: 'emailField', validate: requiredEmail }]
            });
        });

        collect({
            formId: 'resetForm',
            loadingText: 'در حال ذخیره...',
            fields: [{ name: 'NewPassword', id: 'newPasswordField', validate: validateNewPassword }]
        });

        return () => cleanups.forEach(cleanup => cleanup());
    }

    initBackToTop();
    initSearchForms();
    syncSiteNavigation = initSiteChrome();
    closeMusicPlayer = initMusicPlayer();
    initPublicNavigation();
    initPublicPage();
    on(window, 'pageshow', () => authStates.forEach(reset => reset()));
})();


