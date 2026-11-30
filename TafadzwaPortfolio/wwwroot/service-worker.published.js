// Caches the whole site on install so it works offline after the first visit.
// service-worker-assets.js is generated at publish time and lists every file with a content hash;
// a changed hash produces a new cache version, and old versions are removed on activation.

self.importScripts('./service-worker-assets.js');
self.addEventListener('install', event => event.waitUntil(onInstall(event)));
self.addEventListener('activate', event => event.waitUntil(onActivate(event)));
self.addEventListener('fetch', event => event.respondWith(onFetch(event)));

const cacheNamePrefix = 'offline-cache-';
const cacheName = `${cacheNamePrefix}${self.assetsManifest.version}`;
const offlineAssetsInclude = [/\.dll$/, /\.pdb$/, /\.wasm/, /\.html/, /\.js$/, /\.json$/, /\.css$/, /\.woff2?$/, /\.png$/, /\.jpe?g$/, /\.gif$/, /\.ico$/, /\.svg$/, /\.webp$/, /\.blat$/, /\.dat$/, /\.webmanifest$/, /Tafadzwa%20Kahwai\.pdf$|Tafadzwa Kahwai\.pdf$/];
// Large images for retired projects, and duplicates nobody links to, stay out of the offline cache.
const offlineAssetsExclude = [/^service-worker\.js$/, /mutezohome\.png$/, /radiationhome\.png$/, /sparklinghome\.png$/, /managefy_dashbaod\.png$/, /managefy_login\.png$/, /assets\/jpeg\/(boreal|crown|dopefolio|wilsonport)/, /staticwebapp\.config\.json$/];

const base = '/';
const baseUrl = new URL(base, self.origin);
const manifestUrlList = self.assetsManifest.assets.map(asset => new URL(asset.url, self.registration.scope).href);

async function onInstall(event) {
    self.skipWaiting();
    const assetsRequests = self.assetsManifest.assets
        .filter(asset => offlineAssetsInclude.some(pattern => pattern.test(asset.url)))
        .filter(asset => !offlineAssetsExclude.some(pattern => pattern.test(asset.url)))
        .map(asset => new Request(new URL(asset.url, self.registration.scope), { integrity: asset.hash, cache: 'no-cache' }));
    await caches.open(cacheName).then(cache => cache.addAll(assetsRequests));
}

async function onActivate(event) {
    const cacheKeys = await caches.keys();
    await Promise.all(cacheKeys
        .filter(key => key.startsWith(cacheNamePrefix) && key !== cacheName)
        .map(key => caches.delete(key)));
    await self.clients.claim();
}

async function onFetch(event) {
    if (event.request.method !== 'GET') {
        return fetch(event.request);
    }

    const url = new URL(event.request.url);
    const sameOrigin = url.origin === self.origin;

    // Page navigations (but not file downloads such as the APK or CV) get the cached app shell,
    // and Blazor's router renders the right page.
    const lastSegment = url.pathname.split('/').pop();
    const looksLikeFile = lastSegment.includes('.');
    const shouldServeIndexHtml = sameOrigin
        && event.request.mode === 'navigate'
        && !looksLikeFile
        && !manifestUrlList.some(u => u === event.request.url);

    const request = shouldServeIndexHtml ? new URL('index.html', self.registration.scope).href : event.request;
    const cache = await caches.open(cacheName);
    const cached = await cache.match(request, { ignoreSearch: shouldServeIndexHtml });
    if (cached) return cached;

    try {
        return await fetch(event.request);
    } catch (err) {
        if (shouldServeIndexHtml) {
            const shell = await cache.match(new URL('index.html', self.registration.scope).href);
            if (shell) return shell;
        }
        throw err;
    }
}
