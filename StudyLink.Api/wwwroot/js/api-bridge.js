/* =========================================================
   StudyLink — Pont asynchrone entre les formulaires HTML et l'API C#
   ========================================================= */
(function () {
  "use strict";

  // 1. Synchronise les données SQLite dès l'ouverture de la page
  document.addEventListener("DOMContentLoaded", async function () {
    if (window.SL && typeof SL.syncFromApi === "function") {
      await SL.syncFromApi();
      // Déclenche un événement personnalisé si un script de page écoute le rechargement
      document.dispatchEvent(new CustomEvent("studylink:synced"));
    }
  });

  // 2. Intercepte les soumissions de formulaires (connexion, inscription, création de créneau)
  document.addEventListener("submit", async function (e) {
    var form = e.target;
    if (!form) return;

    var page = location.pathname.split("/").pop();

    // --- Connexion (connexion.html) ---
    if (page === "connexion.html") {
      e.preventDefault();
      e.stopImmediatePropagation();
      var email = (form.querySelector('[name="email"], #email') || {}).value || "";
      var pass = (form.querySelector('[name="password"], #password') || {}).value || "";
      var res = await SL.login(email, pass);
      if (res.ok) {
        var next = SL.param("next") || "espace.html";
        location.href = next;
      } else {
        alert(res.error || "Identifiants incorrects.");
      }
    }

    // --- Inscription (inscription.html) ---
    else if (page === "inscription.html") {
      e.preventDefault();
      e.stopImmediatePropagation();
      var data = {
        prenom: (form.querySelector('[name="prenom"], #prenom') || {}).value || "",
        nom: (form.querySelector('[name="nom"], #nom') || {}).value || "",
        email: (form.querySelector('[name="email"], #email') || {}).value || "",
        password: (form.querySelector('[name="password"], #password') || {}).value || "",
        annee: (form.querySelector('[name="annee"], #annee') || {}).value || "1A"
      };
      var reg = await SL.register(data);
      if (reg.ok) {
        location.href = "espace.html";
      } else {
        alert(reg.error || "Erreur lors de l'inscription.");
      }
    }

    // --- Création de créneau (proposer.html / demander.html) ---
    else if (page === "proposer.html" || page === "demander.html") {
      e.preventDefault();
      e.stopImmediatePropagation();
      var me = SL.currentUser();
      if (!me) { location.href = "connexion.html"; return; }

      try {
        await SL.createSlot({
          type: page === "proposer.html" ? "offre" : "demande",
          auteurId: me.id,
          matiere: (form.querySelector('[name="matiere"], #matiere') || {}).value || "Mathématiques",
          annee: (form.querySelector('[name="annee"], #annee') || {}).value || me.annee,
          date: (form.querySelector('[name="date"], #date') || {}).value || SL.todayISO(),
          debut: (form.querySelector('[name="debut"], #debut') || {}).value || "14:00",
          fin: (form.querySelector('[name="fin"], #fin') || {}).value || "15:00",
          lieu: (form.querySelector('[name="lieu"], #lieu') || {}).value || "Bibliothèque",
          details: (form.querySelector('[name="details"], #details') || {}).value || ""
        });
        location.href = "seances.html";
      } catch (err) {
        alert(err.message || "Impossible de publier le créneau.");
      }
    }
  }, true); // true = phase de capture (passe avant les anciens listeners synchrones)
})();