
(function (global) {
    const IDLE_MS = 15 * 1000;
    const POPUP_MS = 15 * 1000;
    const ACTIVITY_REFRESH_DEBOUNCE_MS = 45 * 1000;

    function createSessionManager(config) {
        let idleTimer = null;
        let popupTimer = null;
        let activityRefreshTimer = null;
        let modalOpen = false;

        const modal = document.getElementById('sessionIdleModal');
        const btnYes = document.getElementById('sessionIdleYes');
        const btnNo = document.getElementById('sessionIdleNo');

        function logout() {
            clearTimers();
            config.onLogout();
        }

        function clearTimers() {
            if (idleTimer) {
                clearTimeout(idleTimer);
                idleTimer = null;
            }
            if (popupTimer) {
                clearTimeout(popupTimer);
                popupTimer = null;
            }
            if (activityRefreshTimer) {
                clearTimeout(activityRefreshTimer);
                activityRefreshTimer = null;
            }
        }

        function hideModal() {
            modalOpen = false;
            if (modal) modal.style.display = 'none';
            if (popupTimer) {
                clearTimeout(popupTimer);
                popupTimer = null;
            }
        }

        function showModal() {
            if (modalOpen || !modal) return;
            modalOpen = true;
            modal.style.display = 'flex';
            popupTimer = setTimeout(() => {
                hideModal();
                logout();
            }, POPUP_MS);
        }

        function scheduleIdle() {
            if (modalOpen) return;
            clearTimers();
            idleTimer = setTimeout(showModal, IDLE_MS);
        }

        function scheduleActivityRefresh() {
            if (!config.onActivityRefresh || modalOpen) return;
            if (activityRefreshTimer) clearTimeout(activityRefreshTimer);
            activityRefreshTimer = setTimeout(async () => {
                activityRefreshTimer = null;
                try {
                    await config.onActivityRefresh();
                } catch {
                    
                }
            }, ACTIVITY_REFRESH_DEBOUNCE_MS);
        }

        function resetActivity() {
            if (!modalOpen) scheduleIdle();
            scheduleActivityRefresh();
        }

        async function refreshSession() {
            const token = config.getToken();
            if (!token) {
                logout();
                return false;
            }

            const response = await fetch(`${config.apiBaseUrl}/auth/refresh`, {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                    Authorization: `Bearer ${token}`
                }
            });

            if (!response.ok) {
                logout();
                return false;
            }

            const payload = await response.json();
            config.setToken(payload.token, payload);
            return true;
        }

        async function onYes() {
            hideModal();
            const ok = await refreshSession();
            if (ok) scheduleIdle();
        }

        function onNo() {
            hideModal();
            logout();
        }

        btnYes?.addEventListener('click', onYes);
        btnNo?.addEventListener('click', onNo);

        ['mousedown', 'keydown', 'scroll', 'touchstart'].forEach((eventName) => {
            document.addEventListener(eventName, resetActivity, { passive: true });
        });

        return {
            start: scheduleIdle,
            touch: resetActivity
        };
    }

    global.SessionManager = {
        create: createSessionManager,
        IDLE_MS,
        POPUP_MS,
        ACTIVITY_REFRESH_DEBOUNCE_MS
    };
})(window);
