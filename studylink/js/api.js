const API_BASE = "http://localhost:5253/api";

async function apiRequest(endpoint, options = {}) {
  const response = await fetch(`${API_BASE}${endpoint}`, {
    headers: { "Content-Type": "application/json", ...options.headers },
    ...options,
  });

  if (response.status === 204) return null;

  const data = await response.json().catch(() => ({}));
  if (!response.ok) {
    throw new Error(data.message || `Erreur HTTP ${response.status}`);
  }
  return data;
}

const StudyLinkApi = {
  // Utilisateurs
  inscrire: (payload) =>
    apiRequest("/utilisateurs/inscription", { method: "POST", body: JSON.stringify(payload) }),
  connecter: (email, motDePasse) =>
    apiRequest("/utilisateurs/connexion", { method: "POST", body: JSON.stringify({ email, motDePasse }) }),

  // Créneaux
  getCreneaux: (matiere = "") =>
    apiRequest(`/creneaux${matiere ? `?matiere=${encodeURIComponent(matiere)}` : ""}`),
  creerCreneau: (payload) =>
    apiRequest("/creneaux", { method: "POST", body: JSON.stringify(payload) }),
  reserverCreneau: (creneauId, tutoreId) =>
    apiRequest(`/creneaux/${creneauId}/reservation`, { method: "POST", body: JSON.stringify({ tutoreId }) }),

  // Séances & Annulation
  getMesSeances: (utilisateurId) =>
    apiRequest(`/reservations/utilisateur/${utilisateurId}`),
  annulerReservation: (reservationId, motif) =>
    apiRequest(`/reservations/${reservationId}/annulation`, { method: "POST", body: JSON.stringify({ motif }) }),
};