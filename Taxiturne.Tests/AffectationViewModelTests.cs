using Taxiturne.Model;
using Taxiturne.Model.Interfaces;
using Taxiturne.ViewModel;

namespace Taxiturne.Tests
{
    public class AffectationViewModelTests
    {
        private readonly Mock<ICourseDAL> _courseDALMock = new Mock<ICourseDAL>();
        private readonly Mock<IChauffeurDAL> _chauffeurDALMock = new Mock<IChauffeurDAL>();

        private readonly Course _courseBerline = DonneesDeTest.NouvelleCourse(DonneesDeTest.Berline);
        private readonly Course _courseFamiliale = DonneesDeTest.NouvelleCourse(DonneesDeTest.Familiale);
        private readonly Chauffeur _chauffeurBerline = DonneesDeTest.NouveauChauffeur(DonneesDeTest.Berline);
        private readonly Chauffeur _chauffeurFamiliale = DonneesDeTest.NouveauChauffeur(DonneesDeTest.Familiale);

        public AffectationViewModelTests()
        {
            SimulerCourses(new List<Course> { _courseBerline, _courseFamiliale });
            SimulerChauffeurs(new List<Chauffeur> { _chauffeurBerline, _chauffeurFamiliale });
        }

        [Fact]
        public void Constructeur_ChargeLesCoursesDemandees()
        {
            AffectationViewModel viewModel = CreerViewModel();

            Assert.Equal(2, viewModel.CoursesEnAttente.Count);
        }

        [Fact]
        public void Constructeur_ChargeLesChauffeursDisponibles()
        {
            AffectationViewModel viewModel = CreerViewModel();

            Assert.Equal(2, viewModel.ChauffeursDisponibles.Count);
        }

        [Fact]
        public void Constructeur_ConserveLOrdreDuDepot()
        {
            AffectationViewModel viewModel = CreerViewModel();

            Assert.Equal(_courseBerline, viewModel.CoursesEnAttente[0]);
        }

        [Fact]
        public void AucuneCourseEnAttente_DepotVide_EstVrai()
        {
            SimulerCourses(new List<Course>());

            AffectationViewModel viewModel = CreerViewModel();

            Assert.True(viewModel.AucuneCourseEnAttente);
        }

        [Fact]
        public void AucuneCourseEnAttente_DepotAvecCourses_EstFaux()
        {
            AffectationViewModel viewModel = CreerViewModel();

            Assert.False(viewModel.AucuneCourseEnAttente);
        }

        [Fact]
        public void AucunChauffeurAffichable_DepotVide_EstVrai()
        {
            SimulerChauffeurs(new List<Chauffeur>());

            AffectationViewModel viewModel = CreerViewModel();

            Assert.True(viewModel.AucunChauffeurAffichable);
        }

        [Fact]
        public void SelectionEstComplete_SansSelection_EstFaux()
        {
            AffectationViewModel viewModel = CreerViewModel();

            Assert.False(viewModel.SelectionEstComplete);
        }

        [Fact]
        public void SelectionEstComplete_CourseSeulement_EstFaux()
        {
            AffectationViewModel viewModel = CreerViewModel();

            viewModel.CourseSelectionnee = _courseBerline;

            Assert.False(viewModel.SelectionEstComplete);
        }

        [Fact]
        public void SelectionEstComplete_ChauffeurSeulement_EstFaux()
        {
            AffectationViewModel viewModel = CreerViewModel();

            viewModel.ChauffeurSelectionne = _chauffeurBerline;

            Assert.False(viewModel.SelectionEstComplete);
        }

        [Fact]
        public void SelectionEstComplete_CourseEtChauffeur_EstVrai()
        {
            AffectationViewModel viewModel = CreerViewModel();

            viewModel.CourseSelectionnee = _courseBerline;
            viewModel.ChauffeurSelectionne = _chauffeurBerline;

            Assert.True(viewModel.SelectionEstComplete);
        }

        [Fact]
        public void Filtre_ActifAvecCourse_MasqueLesAutresCategories()
        {
            AffectationViewModel viewModel = CreerViewModel();

            viewModel.CourseSelectionnee = _courseBerline;
            viewModel.FiltrerParCategorieDemandee = true;

            Assert.DoesNotContain(_chauffeurFamiliale, viewModel.ChauffeursDisponibles);
        }

        [Fact]
        public void Filtre_ActifAvecCourse_GardeLaCategorieDemandee()
        {
            AffectationViewModel viewModel = CreerViewModel();

            viewModel.CourseSelectionnee = _courseBerline;
            viewModel.FiltrerParCategorieDemandee = true;

            Assert.Contains(_chauffeurBerline, viewModel.ChauffeursDisponibles);
        }

        [Fact]
        public void Filtre_ActifSansCourse_AfficheTousLesChauffeurs()
        {
            AffectationViewModel viewModel = CreerViewModel();

            viewModel.FiltrerParCategorieDemandee = true;

            Assert.Equal(2, viewModel.ChauffeursDisponibles.Count);
        }

        [Fact]
        public void Filtre_Desactive_AfficheDeNouveauTousLesChauffeurs()
        {
            AffectationViewModel viewModel = CreerViewModel();
            viewModel.CourseSelectionnee = _courseBerline;
            viewModel.FiltrerParCategorieDemandee = true;

            viewModel.FiltrerParCategorieDemandee = false;

            Assert.Equal(2, viewModel.ChauffeursDisponibles.Count);
        }

        [Fact]
        public void Filtre_AucunChauffeurDeLaCategorie_AucunChauffeurAffichableEstVrai()
        {
            SimulerChauffeurs(new List<Chauffeur> { _chauffeurFamiliale });
            AffectationViewModel viewModel = CreerViewModel();

            viewModel.CourseSelectionnee = _courseBerline;
            viewModel.FiltrerParCategorieDemandee = true;

            Assert.True(viewModel.AucunChauffeurAffichable);
        }

        [Fact]
        public void Filtre_ChauffeurSelectionneMasque_DeselectionneLeChauffeur()
        {
            AffectationViewModel viewModel = CreerViewModel();
            viewModel.ChauffeurSelectionne = _chauffeurFamiliale;

            viewModel.CourseSelectionnee = _courseBerline;
            viewModel.FiltrerParCategorieDemandee = true;

            Assert.Null(viewModel.ChauffeurSelectionne);
        }

        [Fact]
        public void Filtre_ChauffeurSelectionneVisible_ConserveLaSelection()
        {
            AffectationViewModel viewModel = CreerViewModel();
            viewModel.ChauffeurSelectionne = _chauffeurBerline;

            viewModel.CourseSelectionnee = _courseBerline;
            viewModel.FiltrerParCategorieDemandee = true;

            Assert.Equal(_chauffeurBerline, viewModel.ChauffeurSelectionne);
        }

        [Fact]
        public void RafraichirCommand_Executee_RechargeLesCourses()
        {
            AffectationViewModel viewModel = CreerViewModel();

            viewModel.RafraichirCommand.Execute(null);

            _courseDALMock.Verify(dal => dal.ObtenirCoursesDemandees(), Times.Exactly(2));
        }

        [Fact]
        public void RafraichirCommand_Executee_RechargeLesChauffeurs()
        {
            AffectationViewModel viewModel = CreerViewModel();

            viewModel.RafraichirCommand.Execute(null);

            _chauffeurDALMock.Verify(dal => dal.ObtenirChauffeursDisponibles(), Times.Exactly(2));
        }

        [Fact]
        public void ChargerListes_CourseAffecteeEntreTemps_RetireLaCourse()
        {
            AffectationViewModel viewModel = CreerViewModel();
            SimulerCourses(new List<Course> { _courseFamiliale });

            viewModel.ChargerListes();

            Assert.DoesNotContain(_courseBerline, viewModel.CoursesEnAttente);
        }

        [Fact]
        public void ChargerListes_ChauffeurDevenuIndisponible_RetireLeChauffeur()
        {
            AffectationViewModel viewModel = CreerViewModel();
            SimulerChauffeurs(new List<Chauffeur> { _chauffeurFamiliale });

            viewModel.ChargerListes();

            Assert.DoesNotContain(_chauffeurBerline, viewModel.ChauffeursDisponibles);
        }

        [Fact]
        public void ChargerListes_ReinitialiseLaSelection()
        {
            AffectationViewModel viewModel = CreerViewModel();
            viewModel.CourseSelectionnee = _courseBerline;
            viewModel.ChauffeurSelectionne = _chauffeurBerline;

            viewModel.ChargerListes();

            Assert.False(viewModel.SelectionEstComplete);
        }

        [Fact]
        public void Consultation_NeModifieJamaisLesCourses()
        {
            AffectationViewModel viewModel = CreerViewModel();
            viewModel.CourseSelectionnee = _courseBerline;
            viewModel.ChauffeurSelectionne = _chauffeurBerline;

            viewModel.ChargerListes();

            _courseDALMock.Verify(dal => dal.MettreAJour(It.IsAny<Course>()), Times.Never);
        }

        private AffectationViewModel CreerViewModel()
        {
            return new AffectationViewModel(_courseDALMock.Object, _chauffeurDALMock.Object);
        }

        private void SimulerCourses(List<Course> courses)
        {
            _courseDALMock.Setup(dal => dal.ObtenirCoursesDemandees()).Returns(courses);
        }

        private void SimulerChauffeurs(List<Chauffeur> chauffeurs)
        {
            _chauffeurDALMock.Setup(dal => dal.ObtenirChauffeursDisponibles()).Returns(chauffeurs);
        }
    }
}