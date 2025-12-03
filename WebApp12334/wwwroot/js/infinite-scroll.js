window.infiniteScroll = {
    observer: null,
    initialize: function (component, sentinelId, methodName) {
        const sentinel = document.getElementById(sentinelId);
        if (!sentinel) return;

        this.observer = new IntersectionObserver(async (entries) => {
            for (const entry of entries) {
                if (entry.isIntersecting) {
                    await component.invokeMethodAsync(methodName);
                }
            }
        });

        this.observer.observe(sentinel);
    },
    dispose: function () {
        if (this.observer) {
            this.observer.disconnect();
            this.observer = null;
        }
    }
};
