using Taxiturne.Model;

namespace Taxiturne.Tests
{
    public class AffichageModeleTests
    {
        [Fact]
        public void ExigencesParticulieres_AucuneExigence_RetourneAucune()
        {
            Course course = DonneesDeTest.NouvelleCourse(DonneesDeTest.Berline);

            Assert.Equal("Aucune", course.ExigencesParticulieres);
        }

        [Fact]
        public void ExigencesParticulieres_UneExigence_RetourneCetteExigence()
        {
            Course course = DonneesDeTest.NouvelleCourse(DonneesDeTest.Berline);
            course.AnimalABord = true;

            Assert.Equal("Animal à bord", course.ExigencesParticulieres);
        }

        [Fact]
        public void ExigencesParticulieres_TroisExigences_LesListeToutes()
        {
            Course course = DonneesDeTest.NouvelleCourse(DonneesDeTest.Berline);
            course.AnimalABord = true;
            course.SiegeEnfantRequis = true;
            course.FauteuilRoulant = true;

            Assert.Equal("Animal à bord, Siège d'enfant, Fauteuil roulant", course.ExigencesParticulieres);
        }

        [Fact]
        public void PriseEnChargeAffichee_RetourneDateEtHeure()
        {
            Course course = DonneesDeTest.NouvelleCourse(DonneesDeTest.Berline);

            Assert.Equal("2026-10-26 09:00", course.PriseEnChargeAffichee);
        }

        [Fact]
        public void Equipements_AucunEquipement_RetourneAucun()
        {
            Vehicule vehicule = DonneesDeTest.NouveauChauffeur(DonneesDeTest.Berline).Vehicule;

            Assert.Equal("Aucun", vehicule.Equipements);
        }

        [Fact]
        public void Equipements_SiegeEtAnimaux_LesListeTous()
        {
            Vehicule vehicule = DonneesDeTest.NouveauChauffeur(DonneesDeTest.Berline).Vehicule;
            vehicule.PossedeSiegeEnfant = true;
            vehicule.AccepteAnimaux = true;

            Assert.Equal("Siège d'enfant, Animaux acceptés", vehicule.Equipements);
        }

        [Fact]
        public void Equipements_CategorieAvecRampe_AfficheLaRampe()
        {
            Vehicule vehicule = DonneesDeTest.NouveauChauffeur(DonneesDeTest.Adapte).Vehicule;

            Assert.Equal("Rampe d'accès", vehicule.Equipements);
        }

        [Fact]
        public void NomComplet_Chauffeur_CombinePrenomEtNom()
        {
            Chauffeur chauffeur = DonneesDeTest.NouveauChauffeur(DonneesDeTest.Berline);

            Assert.Equal("Julie Gagnon", chauffeur.NomComplet);
        }

        [Fact]
        public void NomComplet_Client_CombinePrenomEtNom()
        {
            Course course = DonneesDeTest.NouvelleCourse(DonneesDeTest.Berline);

            Assert.Equal("Sophie Caron", course.Client.NomComplet);
        }
    }
}