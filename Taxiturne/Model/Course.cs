namespace Taxiturne.Model
{
    public class Course
    {
        private const string AucuneExigence = "Aucune";
        private const string FormatPriseEnCharge = "yyyy-MM-dd HH:mm";

        public int Id { get; set; }

        public int ClientId { get; set; }

        public Client Client { get; set; } = null!;

        public string AdresseDepart { get; set; } = string.Empty;

        public string AdresseDestination { get; set; } = string.Empty;

        public DateTime DateHeurePriseEnCharge { get; set; }

        public int NombrePassagers { get; set; }

        public int NombreBagages { get; set; }

        public int CategorieDemandeeId { get; set; }

        public CategorieVehicule CategorieDemandee { get; set; } = null!;

        public bool AnimalABord { get; set; }

        public bool SiegeEnfantRequis { get; set; }

        public bool FauteuilRoulant { get; set; }

        public StatutCourse Statut { get; set; }

        public int? ChauffeurId { get; set; }

        public Chauffeur? Chauffeur { get; set; }

        public string PriseEnChargeAffichee => DateHeurePriseEnCharge.ToString(FormatPriseEnCharge);

        public string ExigencesParticulieres
        {
            get
            {
                List<string> exigences = ListerExigences();
                return exigences.Any() ? string.Join(", ", exigences) : AucuneExigence;
            }
        }

        private List<string> ListerExigences()
        {
            List<string> exigences = new();

            if (AnimalABord)
            {
                exigences.Add("Animal à bord");
            }
            if (SiegeEnfantRequis)
            {
                exigences.Add("Siège d'enfant");
            }
            if (FauteuilRoulant)
            {
                exigences.Add("Fauteuil roulant");
            }

            return exigences;
        }
    }
}