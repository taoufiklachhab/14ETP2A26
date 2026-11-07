using Moq;
using Xunit;
using Taxiturne.Model;
using Taxiturne.Model.Interfaces;
using Taxiturne.Utils.Services;

namespace Taxiturne.Tests
{
    public class AffectationServiceTests
    {
        private readonly Mock<ICourseDAL> _mockCourseDal;
        private readonly Mock<IChauffeurDAL> _mockChauffeurDal;
        private readonly AffectationService _service;

        public AffectationServiceTests()
        {
            _mockCourseDal = new Mock<ICourseDAL>();
            _mockChauffeurDal = new Mock<IChauffeurDAL>();

            _service = new AffectationService(_mockCourseDal.Object, _mockChauffeurDal.Object);
        }

        [Fact]
        public void ValiderAffectation_PassagersTropNombreux_RetourneErreur()
        {
            var categorie = new CategorieVehicule { Id = 1, Nom = "Berline", PassagersMax = 4 };
            var vehicule = new Vehicule { Categorie = categorie };
            var chauffeur = new Chauffeur { EstDisponible = true, Vehicule = vehicule };
            var course = new Course
            {
                Statut = StatutCourse.Demandee,
                NombrePassagers = 5,
                CategorieDemandeeId = 1
            };

            var erreurs = _service.ValiderAffectation(course, chauffeur);

            Assert.Contains(erreurs, e => e.Contains("passagers"));
        }

        [Fact]
        public void ValiderAffectation_BagagesTropNombreux_RetourneErreur()
        {
            var categorie = new CategorieVehicule { Id = 1, BagagesMax = 4 };
            var vehicule = new Vehicule { Categorie = categorie };
            var chauffeur = new Chauffeur { EstDisponible = true, Vehicule = vehicule };
            var course = new Course { Statut = StatutCourse.Demandee, NombreBagages = 5, CategorieDemandeeId = 1 };

            var erreurs = _service.ValiderAffectation(course, chauffeur);
            Assert.Contains(erreurs, e => e.Contains("bagages"));
        }

        [Fact]
        public void ValiderAffectation_FauteuilRoulantSansRampe_RetourneErreur()
        {
            var categorie = new CategorieVehicule { Id = 1, PossedeRampe = false };
            var vehicule = new Vehicule { Categorie = categorie };
            var chauffeur = new Chauffeur { EstDisponible = true, Vehicule = vehicule };
            var course = new Course { Statut = StatutCourse.Demandee, FauteuilRoulant = true, CategorieDemandeeId = 1 };

            var erreurs = _service.ValiderAffectation(course, chauffeur);
            Assert.Contains(erreurs, e => e.Contains("rampe"));
        }

        [Fact]
        public void ValiderAffectation_AnimalNonAccepte_RetourneErreur()
        {
            var categorie = new CategorieVehicule { Id = 1 };
            var vehicule = new Vehicule { Categorie = categorie, AccepteAnimaux = false };
            var chauffeur = new Chauffeur { EstDisponible = true, Vehicule = vehicule };
            var course = new Course { Statut = StatutCourse.Demandee, AnimalABord = true, CategorieDemandeeId = 1 };

            var erreurs = _service.ValiderAffectation(course, chauffeur);
            Assert.Contains(erreurs, e => e.Contains("animaux"));
        }

        [Fact]
        public void ValiderAffectation_SiegeEnfantManquant_RetourneErreur()
        {
            var categorie = new CategorieVehicule { Id = 1 };
            var vehicule = new Vehicule { Categorie = categorie, PossedeSiegeEnfant = false };
            var chauffeur = new Chauffeur { EstDisponible = true, Vehicule = vehicule };
            var course = new Course { Statut = StatutCourse.Demandee, SiegeEnfantRequis = true, CategorieDemandeeId = 1 };

            var erreurs = _service.ValiderAffectation(course, chauffeur);
            Assert.Contains(erreurs, e => e.Contains("siège"));
        }

    }
}