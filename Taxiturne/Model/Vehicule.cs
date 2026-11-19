namespace Taxiturne.Model
{
    public class Vehicule
    {
        private const string AucunEquipement = "Aucun";

        public int Id { get; set; }

        public string Immatriculation { get; set; } = string.Empty;

        public int CategorieId { get; set; }

        public CategorieVehicule Categorie { get; set; } = null!;

        public bool PossedeSiegeEnfant { get; set; }

        public bool AccepteAnimaux { get; set; }

        public string Equipements
        {
            get
            {
                List<string> equipements = ListerEquipements();
                return equipements.Any() ? string.Join(", ", equipements) : AucunEquipement;
            }
        }

        private List<string> ListerEquipements()
        {
            List<string> equipements = new();

            if (PossedeSiegeEnfant)
            {
                equipements.Add("Siège d'enfant");
            }
            if (AccepteAnimaux)
            {
                equipements.Add("Animaux acceptés");
            }
            if (Categorie.PossedeRampe)
            {
                equipements.Add("Rampe d'accès");
            }

            return equipements;
        }
    }
}