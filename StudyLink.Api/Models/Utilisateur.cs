public class Utilisateur
{
    public int Id { get; set; }
    public string Nom { get; set; }
    public string Prenom { get; set; }
    public string Email { get; set; }
    public string MotDePasseHash { get; set; }
    public bool EstTuteur {get ; set;}
    public string Bio { get; set; }
    private static readonly string[] PromosValides = ["1A", "2A", "3A"];
    private string _promo = "1A";

    public string Promo
    {
        get => _promo;
        set
        {
            if (!PromosValides.Contains(value))
                throw new DomainValidationException($"Promo invalide : '{value}'. Valeurs autorisées : 1A, 2A, 3A.");
            _promo = value;
        }
    }

    public ICollection<Creneau> CreneauxProposes { get; set; } = [];

    

}