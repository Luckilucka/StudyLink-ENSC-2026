/* =========================================================
   StudyLink — Client connecté à l'API ASP.NET Core (/api)
   ========================================================= */
(function () {
  "use strict";

  var SESSION_KEY = "studylink_session_user";
  var CACHE_KEY = "studylink_cache_v2";
  var memory = {};

  var MATIERES = [
    "Mathématiques", "Statistiques", "Informatique", "Sciences cognitives",
    "Traitement du signal", "Psychologie cognitive", "Ergonomie", "IHM",
    "Neurosciences", "Électronique", "Physique", "Anglais",
    "Gestion de projet", "Communication"
  ];
  var LIEUX = ["Bibliothèque", "Salle de travail", "Foyer", "En ligne (visio)"];
  var ANNEES = ["1A", "2A", "3A"];

  /* ---------- Stockage de session & cache local ---------- */
  function ssGet(k) { try { return sessionStorage.getItem(k); } catch (e) { return memory[k] || null; } }
  function ssSet(k, v) { try { sessionStorage.setItem(k, v); } catch (e) { memory[k] = v; } }
  function ssDel(k) { try { sessionStorage.removeItem(k); } catch (e) { delete memory[k]; } }

  var _cache = (function () {
    try {
      var raw = ssGet(CACHE_KEY);
      if (raw) return JSON.parse(raw);
    } catch (e) {}
    return { users: [], slots: [], conversations: [], notifications: [] };
  })();

  function saveCache() {
    ssSet(CACHE_KEY, JSON.stringify(_cache));
  }

  function upsertUser(u) {
    if (!u || !u.id) return;
    var mapped = {
      id: u.id,
      prenom: u.prenom || "",
      nom: u.nom || "",
      email: u.email || "",
      annee: u.promo || u.annee || "1A",
      genre: u.genre || "",
      bio: u.bio || "",
      estTuteur: !!u.estTuteur,
      aide: u.aide || [],
      besoin: u.besoin || []
    };
    var idx = _cache.users.findIndex(function (x) { return String(x.id) === String(mapped.id); });
    if (idx > -1) _cache.users[idx] = Object.assign(_cache.users[idx], mapped);
    else _cache.users.push(mapped);
    saveCache();
    return mapped;
  }

  /* ---------- Helpers dates & formatage ---------- */
  function uid(p) { return (p || "id") + "_" + Math.random().toString(36).slice(2, 8) + Date.now().toString(36).slice(-4); }
  function pad(n) { return String(n).padStart(2, "0"); }
  function iso(d) { return d.getFullYear() + "-" + pad(d.getMonth() + 1) + "-" + pad(d.getDate()); }
  function today() { var d = new Date(); d.setHours(0, 0, 0, 0); return d; }
  function addDays(n) { var d = today(); d.setDate(d.getDate() + n); return iso(d); }
  function cap(s) { return s ? s.charAt(0).toUpperCase() + s.slice(1) : s; }

  var JOURS = ["Dimanche", "Lundi", "Mardi", "Mercredi", "Jeudi", "Vendredi", "Samedi"];
  var MOIS = ["janvier", "février", "mars", "avril", "mai", "juin", "juillet", "août", "septembre", "octobre", "novembre", "décembre"];
  var MOIS_C = ["janv.", "févr.", "mars", "avr.", "mai", "juin", "juil.", "août", "sept.", "oct.", "nov.", "déc."];

  function parseISO(s) { var p = String(s).split("-"); return new Date(+p[0], +p[1] - 1, +p[2]); }
  function fmtShort(s) { var d = parseISO(s); return JOURS[d.getDay()] + " " + d.getDate() + " " + MOIS_C[d.getMonth()]; }
  function fmtLong(s) { var d = parseISO(s); return JOURS[d.getDay()] + " " + d.getDate() + " " + MOIS[d.getMonth()] + " " + d.getFullYear(); }
  function dayNum(s) { return parseISO(s).getDate(); }
  function monthShort(s) { return MOIS_C[parseISO(s).getMonth()].replace(".", ""); }
  function slotStart(sl) { var d = parseISO(sl.date); var t = sl.debut.split(":"); d.setHours(+t[0], +t[1]); return d; }
  function slotEnd(sl) { var d = parseISO(sl.date); var t = sl.fin.split(":"); d.setHours(+t[0], +t[1]); return d; }
  function isPast(sl) { return slotEnd(sl) < new Date(); }
  function hasStarted(sl) { return slotStart(sl) <= new Date(); }

  function relTime(isoStr) {
    var diff = (Date.now() - new Date(isoStr).getTime()) / 60000;
    if (diff < 1) return "à l'instant";
    if (diff < 60) return "il y a " + Math.round(diff) + " min";
    if (diff < 60 * 24) return "il y a " + Math.round(diff / 60) + " h";
    if (diff < 60 * 24 * 7) return "il y a " + Math.round(diff / 1440) + " j";
    var d = new Date(isoStr); return d.getDate() + " " + MOIS_C[d.getMonth()];
  }
  function clock(isoStr) { var d = new Date(isoStr); return pad(d.getHours()) + ":" + pad(d.getMinutes()); }

  /* ---------- Mapping DTO C# <-> Objet Front-End ---------- */
  function mapCreneauDto(dto) {
    var start = new Date(dto.dateHeureDebut);
    var end = new Date(start.getTime() + (dto.dureeMinutes || 60) * 60000);
    var tuteurPseudoId = "tuteur_" + (dto.nomTuteur || "ensc").replace(/\s+/g, "_").toLowerCase();

    // Enregistre un profil minimal du tuteur dans le cache pour fullName() / initials()
    var parts = (dto.nomTuteur || "Tuteur ENSC").split(" ");
    upsertUser({
      id: tuteurPseudoId,
      prenom: parts[0] || "Tuteur",
      nom: parts.slice(1).join(" ") || "ENSC",
      promo: dto.promoTuteur || "2A",
      estTuteur: true
    });

    return {
      id: dto.id,
      type: "offre",
      auteurId: tuteurPseudoId,
      nomTuteur: dto.nomTuteur,
      matiere: dto.matiere,
      annee: dto.promoTuteur || "2A",
      date: iso(start),
      debut: pad(start.getHours()) + ":" + pad(start.getMinutes()),
      fin: pad(end.getHours()) + ":" + pad(end.getMinutes()),
      lieu: dto.lieu,
      details: dto.description || "",
      reservedBy: dto.estReserve ? "reserve" : null,
      statut: dto.estReserve ? "reserve" : "ouvert",
      rating: null,
      feedback: ""
    };
  }

  function mapReservationDto(dto, meId) {
    var start = new Date(dto.dateHeureDebut);
    var end = new Date(start.getTime() + (dto.dureeMinutes || 60) * 60000);
    var statutFront = dto.statut === "Annulee" ? "annule" : (end < new Date() ? "termine" : "reserve");

    return {
      id: dto.creneauId,
      reservationId: dto.id,
      type: "offre",
      auteurId: dto.nomTuteur,
      tutoreId: meId,
      matiere: dto.matiere,
      annee: "",
      date: iso(start),
      debut: pad(start.getHours()) + ":" + pad(start.getMinutes()),
      fin: pad(end.getHours()) + ":" + pad(end.getMinutes()),
      lieu: dto.lieu,
      details: "",
      reservedBy: meId,
      statut: statutFront,
      motifAnnulation: dto.motifAnnulation || ""
    };
  }

  /* ---------- Synchronisation avec l'API C# ---------- */
  async function syncFromApi() {
    try {
      var creneauxDtos = await StudyLinkApi.getCreneaux();
      var slots = creneauxDtos.map(mapCreneauDto);

      var me = currentUser();
      if (me && me.id) {
        var resDtos = await StudyLinkApi.getMesSeances(me.id);
        var mesSlots = resDtos.map(function (r) { return mapReservationDto(r, me.id); });
        // Fusionne les créneaux disponibles et les séances de l'utilisateur
        mesSlots.forEach(function (ms) {
          var idx = slots.findIndex(function (s) { return String(s.id) === String(ms.id); });
          if (idx > -1) slots[idx] = ms;
          else slots.push(ms);
        });

        var msgDtos = await StudyLinkApi.getMessagesUtilisateur(me.id);
        _cache.conversations = buildConversations(msgDtos, me.id);
      }

      _cache.slots = slots;
      saveCache();
    } catch (err) {
      console.error("Erreur de synchronisation API StudyLink :", err);
    }
    return _cache;
  }

  function buildConversations(msgDtos, meId) {
    var byPeer = {};
    (msgDtos || []).forEach(function (m) {
      var peerId = String(m.expediteurId) === String(meId) ? m.destinataireId : m.expediteurId;
      if (!byPeer[peerId]) {
        byPeer[peerId] = {
          id: "c_" + peerId,
          participants: [meId, peerId],
          lastRead: {},
          messages: []
        };
      }
      byPeer[peerId].messages.push({
        id: m.id,
        from: m.expediteurId,
        text: m.contenu,
        at: m.dateEnvoi
      });
    });
    return Object.values(byPeer);
  }

  /* ---------- Utilisateurs / Session ---------- */
  function currentUser() {
    var raw = ssGet(SESSION_KEY);
    if (!raw) return null;
    try { return JSON.parse(raw); } catch (e) { return null; }
  }

  function getUser(id) {
    var me = currentUser();
    if (me && String(me.id) === String(id)) return me;
    return _cache.users.find(function (u) { return String(u.id) === String(id); }) || null;
  }

  function fullName(u) { return u ? u.prenom + " " + u.nom : "Étudiant ENSC"; }
  function shortName(u) { return u ? u.prenom + " " + (u.nom ? u.nom.charAt(0) + "." : "") : "?"; }
  function initials(u) { return u ? ((u.prenom ? u.prenom.charAt(0) : "") + (u.nom ? u.nom.charAt(0) : "")).toUpperCase() : "?"; }
  function studentLabel(u) { return (u && u.genre === "m" ? "Étudiant" : u && u.genre === "f" ? "Étudiante" : "Étudiant(e)") + " · " + (u ? u.annee : ""); }

  async function login(email, password) {
    try {
      var dto = await StudyLinkApi.connecter(String(email || "").trim().toLowerCase(), password);
      var user = upsertUser(dto);
      ssSet(SESSION_KEY, JSON.stringify(user));
      await syncFromApi();
      return { ok: true, user: user };
    } catch (err) {
      return { ok: false, error: err.message || "Adresse mail ou mot de passe incorrect." };
    }
  }

  async function register(data) {
    try {
      var dto = await StudyLinkApi.inscrire({
        nom: cap(data.nom.trim()),
        prenom: cap(data.prenom.trim()),
        email: String(data.email || "").trim().toLowerCase(),
        motDePasse: data.password,
        promo: data.annee || "1A",
        estTuteur: data.annee !== "1A",
        bio: ""
      });
      var user = upsertUser(dto);
      ssSet(SESSION_KEY, JSON.stringify(user));
      await syncFromApi();
      return { ok: true, user: user };
    } catch (err) {
      return { ok: false, field: "email", error: err.message || "Erreur lors de l'inscription." };
    }
  }

  function logout() {
    ssDel(SESSION_KEY);
    ssDel(CACHE_KEY);
    location.href = "index.html";
  }

  function requireAuth() {
    if (!currentUser()) {
      var here = location.pathname.split("/").pop() + location.search;
      location.replace("connexion.html?next=" + encodeURIComponent(here));
    }
  }

  function updateUser(id, patch) {
    var me = currentUser();
    if (me && String(me.id) === String(id)) {
      Object.assign(me, patch);
      ssSet(SESSION_KEY, JSON.stringify(me));
      upsertUser(me);
      return me;
    }
    return null;
  }

  /* ---------- Créneaux & Réservations (API) ---------- */
  function load() { return _cache; }

  function availableSlots(me) {
    return _cache.slots.filter(function (s) {
      return s.statut === "ouvert" && !s.reservedBy && String(s.auteurId) !== String(me) && !isPast(s);
    }).sort(function (a, b) { return slotStart(a) - slotStart(b); });
  }

  async function createSlot(data) {
    var me = currentUser();
    var start = parseISO(data.date);
    var tStart = (data.debut || "14:00").split(":");
    start.setHours(+tStart[0], +tStart[1], 0, 0);

    var end = parseISO(data.date);
    var tEnd = (data.fin || "15:00").split(":");
    end.setHours(+tEnd[0], +tEnd[1], 0, 0);
    var dureeMinutes = Math.max(15, Math.round((end - start) / 60000));

    var createdDto = await StudyLinkApi.creerCreneau({
      matiere: data.matiere,
      description: data.details || "",
      dateHeureDebut: start.toISOString(),
      dureeMinutes: dureeMinutes,
      lieu: data.lieu || "Bibliothèque",
      tuteurId: me ? me.id : data.auteurId
    });

    await syncFromApi();
    return mapCreneauDto(createdDto);
  }

  async function reserveSlot(id, me) {
    try {
      await StudyLinkApi.reserverCreneau(id, me);
      await syncFromApi();
      return { ok: true };
    } catch (err) {
      return { ok: false, error: err.message || "Impossible de réserver ce créneau." };
    }
  }

  async function cancelSlot(id, me) {
    try {
      var slot = getSlot(id);
      var resId = slot && slot.reservationId ? slot.reservationId : id;
      await StudyLinkApi.annulerReservation(resId, "Annulé depuis l'espace étudiant");
      await syncFromApi();
      return { ok: true };
    } catch (err) {
      return { ok: false, error: err.message };
    }
  }

  function completeSlot(id, me, rating, feedback) {
    var s = getSlot(id);
    if (s) { s.statut = "termine"; s.rating = rating || null; s.feedback = feedback || ""; saveCache(); }
    return { ok: true };
  }

  function getSlot(id) { return _cache.slots.find(function (s) { return String(s.id) === String(id); }) || null; }
  function helperOf(sl) { return sl.type === "offre" ? sl.auteurId : sl.reservedBy; }
  function learnerOf(sl) { return sl.type === "offre" ? sl.reservedBy : sl.auteurId; }
  function otherOf(sl, me) { return String(sl.auteurId) === String(me) ? sl.reservedBy : sl.auteurId; }

  function mySlots(me) {
    return _cache.slots.filter(function (s) {
      return String(s.auteurId) === String(me) || String(s.reservedBy) === String(me) || String(s.tutoreId) === String(me);
    });
  }

  function statsFor(me) {
    var done = mySlots(me).filter(function (s) { return s.statut === "termine"; });
    return { given: done.length, received: done.length, avg: null };
  }

  /* ---------- Messagerie (API) ---------- */
  function getOrCreateConversation(me, other) {
    var c = _cache.conversations.find(function (x) {
      return x.participants.map(String).indexOf(String(me)) > -1 && x.participants.map(String).indexOf(String(other)) > -1;
    });
    if (!c) {
      c = { id: "c_" + other, participants: [me, other], lastRead: {}, messages: [] };
      _cache.conversations.push(c);
      saveCache();
    }
    return c.id;
  }

  function conversationsFor(me) {
    return _cache.conversations.filter(function (c) {
      return c.participants.map(String).indexOf(String(me)) > -1;
    });
  }

  function unreadIn() { return 0; }
  function unreadTotal() { return 0; }
  function markConvRead() {}

  async function sendMessage(convId, from, text) {
    var destId = Number(String(convId).replace("c_", ""));
    var dto = await StudyLinkApi.envoyerMessage(from, destId, text);
    await syncFromApi();
    return { id: dto.id, from: dto.expediteurId, text: dto.contenu, at: dto.dateEnvoi };
  }

  /* ---------- Notifications & Utilitaires ---------- */
  function notificationsFor() { return _cache.notifications || []; }
  function markNotifsRead() {}
  function markNotifRead() {}
  function resetDemo() { ssDel(SESSION_KEY); ssDel(CACHE_KEY); }

  function esc(s) {
    return String(s == null ? "" : s).replace(/[&<>"']/g, function (c) {
      return { "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" }[c];
    });
  }
  function param(name) { return new URLSearchParams(location.search).get(name); }

  window.SL = {
    MATIERES: MATIERES, LIEUX: LIEUX, ANNEES: ANNEES,
    load: load, syncFromApi: syncFromApi, resetDemo: resetDemo,
    getUser: getUser, currentUser: currentUser, fullName: fullName, shortName: shortName, initials: initials, studentLabel: studentLabel,
    login: login, register: register, logout: logout, requireAuth: requireAuth, updateUser: updateUser,
    fmtShort: fmtShort, fmtLong: fmtLong, dayNum: dayNum, monthShort: monthShort, relTime: relTime, clock: clock,
    isPast: isPast, hasStarted: hasStarted, slotStart: slotStart, todayISO: function () { return iso(today()); }, addDays: addDays, parseISO: parseISO,
    getSlot: getSlot, helperOf: helperOf, learnerOf: learnerOf, otherOf: otherOf,
    availableSlots: availableSlots, createSlot: createSlot, reserveSlot: reserveSlot, cancelSlot: cancelSlot, completeSlot: completeSlot,
    mySlots: mySlots, statsFor: statsFor,
    getOrCreateConversation: getOrCreateConversation, conversationsFor: conversationsFor, unreadIn: unreadIn, unreadTotal: unreadTotal,
    markConvRead: markConvRead, sendMessage: sendMessage,
    notificationsFor: notificationsFor, markNotifsRead: markNotifsRead, markNotifRead: markNotifRead,
    esc: esc, param: param, uid: uid
  };
})();