const API_BASE = "/api";
const SESSION_KEY = "studylink_utilisateur";

// --- Gestion de la session locale (utilisateur connecté uniquement) ---
const Session = {
  getUtilisateur() {
    const raw = sessionStorage.getItem(SESSION_KEY);
    return raw ? JSON.parse(raw) : null;
  },
  setUtilisateur(utilisateur) {
    sessionStorage.setItem(SESSION_KEY, JSON.stringify(utilisateur));
  },
  deconnecter() {
    sessionStorage.removeItem(SESSION_KEY);
    window.location.href = "/connexion.html";
  },
  exigerConnexion() {
    const user = this.getUtilisateur();
    if (!user) {
      window.location.href = "/connexion.html";
      return null;
    }
    return user;
  }
};

// --- Helper HTTP générique ---
async function apiRequest(endpoint, options = {}) {
  const response = await fetch(`${API_BASE}${endpoint}`, {
    headers: { "Content-Type": "application/json", ...options.headers },
    ...options,
  });

  if (response.status === 204) return null;

  const data = await response.json().catch(() => ({}));
  if (!response.ok) {
    throw new Error(data.message || `Erreur serveur (${response.status})`);
  }
  return data;
}

// --- Client REST StudyLink ---
const StudyLinkApi = {
  // 1. Authentification
  async inscrire(payload) {
    const user = await apiRequest("/utilisateurs/inscription", {
      method: "POST",
      body: JSON.stringify(payload),
    });
    Session.setUtilisateur(user);
    return user;
  },

  async connecter(email, motDePasse) {
    const user = await apiRequest("/utilisateurs/connexion", {
      method: "POST",
      body: JSON.stringify({ email, motDePasse }),
    });
    Session.setUtilisateur(user);
    return user;
  },

  // 2. Créneaux & Annonces
  getCreneaux(matiere = "") {
    const query = matiere ? `?matiere=${encodeURIComponent(matiere)}` : "";
    return apiRequest(`/creneaux${query}`);
  },

  creerCreneau(payload) {
    // payload: { matiere, description, dateHeureDebut, dureeMinutes, lieu, tuteurId }
    return apiRequest("/creneaux", {
      method: "POST",
      body: JSON.stringify(payload),
    });
  },

  // 3. Réservations & Séances
  reserverCreneau(creneauId, tutoreId) {
    return apiRequest(`/creneaux/${creneauId}/reservation`, {
      method: "POST",
      body: JSON.stringify({ tutoreId }),
    });
  },

  getMesSeances(utilisateurId) {
    return apiRequest(`/reservations/utilisateur/${utilisateurId}`);
  },

  annulerReservation(reservationId, motif) {
    return apiRequest(`/reservations/${reservationId}/annulation`, {
      method: "POST",
      body: JSON.stringify({ motif }),
    });
  },

  // 4. Messagerie
  getMessagesUtilisateur(utilisateurId) {
    return apiRequest(`/messages/utilisateur/${utilisateurId}`);
  },

  getConversation(user1Id, user2Id) {
    return apiRequest(`/messages/conversation?user1=${user1Id}&user2=${user2Id}`);
  },

  envoyerMessage(expediteurId, destinataireId, contenu) {
    return apiRequest("/messages", {
      method: "POST",
      body: JSON.stringify({ expediteurId, destinataireId, contenu }),
    });
  }
};