const CACHE_NAME = "studylink-v1";
const STATIC_ASSETS = [
  "/",
  "/index.html",
  "/connexion.html",
  "/inscription.html",
  "/creneaux.html",
  "/seances.html",
  "/messagerie.html",
  "/espace.html",
  "/profil.html",
  "/css/style.css",
  "/js/api.js",
  "/js/api-bridge.js",
  "/js/store.js",
  "/js/ui.js",
  "/assets/favicon.svg"
];

// Installation : mise en cache de l'interface
self.addEventListener("install", (event) => {
  event.waitUntil(
    caches.open(CACHE_NAME).then((cache) => cache.addAll(STATIC_ASSETS))
  );
  self.skipWaiting();
});

// Activation : nettoyage des anciens caches si la version change
self.addEventListener("activate", (event) => {
  event.waitUntil(
    caches.keys().then((keys) =>
      Promise.all(
        keys.filter((k) => k !== CACHE_NAME).map((k) => caches.delete(k))
      )
    )
  );
  self.clients.claim();
});

// Interception des requêtes : réseau prioritaire, cache en secours (hors /api/)
self.addEventListener("fetch", (event) => {
  if (event.request.method !== "GET") return;
  if (event.request.url.includes("/api/")) return;

  event.respondWith(
    fetch(event.request)
      .then((response) => {
        const clone = response.clone();
        caches.open(CACHE_NAME).then((cache) => cache.put(event.request, clone));
        return response;
      })
      .catch(() => caches.match(event.request))
  );
});