using Taxiturne.Model;

namespace Taxiturne.Tests
{
    public static class DonneesDeTest
    {
        public static readonly CategorieVehicule Berline = new CategorieVehicule { Id = 1, Nom = "Berline", PassagersMax = 4, BagagesMax = 4 };
        public static readonly CategorieVehicule Familiale = new CategorieVehicule { Id = 2, Nom = "Familiale", PassagersMax = 6, BagagesMax = 8 };
        public static readonly CategorieVehicule Adapte = new CategorieVehicule { Id = 3, Nom = "Adapté", PassagersMax = 4, BagagesMax = 4, PossedeRampe = true };

        public static Course NouvelleCourse(CategorieVehicule categorieDemandee)
        {
            return new Course
            {
                Client = new Client { Prenom = "Sophie", Nom = "Caron" },
                AdresseDepart = "Château Frontenac",
                AdresseDestination = "Aéroport Jean-Lesage",
                DateHeurePriseEnCharge = new DateTime(2026, 10, 26, 9, 0, 0),
                NombrePassagers = 2,
                NombreBagages = 2,
                CategorieDemandeeId = categorieDemandee.Id,
                CategorieDemandee = categorieDemandee,
                Statut = StatutCourse.Demandee
            };
        }

        public static Chauffeur NouveauChauffeur(CategorieVehicule categorie)
        {
            return new Chauffeur
            {
                Prenom = "Julie",
                Nom = "Gagnon",
                EstDisponible = true,
                Vehicule = new Vehicule
                {
                    Immatriculation = "T-1001",
                    CategorieId = categorie.Id,
                    Categorie = categorie
                }
            };
        }
    }
}