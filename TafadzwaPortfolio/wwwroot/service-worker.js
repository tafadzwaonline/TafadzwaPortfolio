// Development: no caching, so changes show up on refresh.
// The published build uses service-worker.published.js, which caches the site for offline use.
self.addEventListener('fetch', () => { });
