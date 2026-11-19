using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using Taxiturne.Model;
using Taxiturne.Model.Interfaces;
using Taxiturne.Utils;
using Taxiturne.Utils.Commands;
using Taxiturne.Utils.Services.Interfaces;

namespace Taxiturne.ViewModel
{
    public class HomeViewModel : BaseViewModel
    {
        private readonly INavigationService _navigationService;
        private readonly IUserSessionService _userSessionService;
        private readonly IAffectationService _affectationService;
        private readonly ICourseDAL _courseDAL;
        private readonly IChauffeurDAL _chauffeurDAL;

        public User? ConnectedUser => _userSessionService.ConnectedUser;
        public string WelcomeMessage => ConnectedUser == null
            ? "Bienvenue chère personne inconnue!"
            : $"Bienvenue {ConnectedUser.Prenom} ({ConnectedUser.Role})!";

        public ObservableCollection<Course> CoursesDemandees { get; set; }
        public ObservableCollection<Chauffeur> ChauffeursDisponibles { get; set; }

        private Course _courseSelectionnee;
        public Course CourseSelectionnee
        {
            get => _courseSelectionnee;
            set { _courseSelectionnee = value; OnPropertyChanged(); }
        }

        private Chauffeur _chauffeurSelectionne;
        public Chauffeur ChauffeurSelectionne
        {
            get => _chauffeurSelectionne;
            set { _chauffeurSelectionne = value; OnPropertyChanged(); }
        }

        private string _messageAffectation;
        public string MessageAffectation
        {
            get => _messageAffectation;
            set { _messageAffectation = value; OnPropertyChanged(); }
        }

        public ICommand LogoutCommand { get; set; }
        public ICommand AffecterCommand { get; set; }

        public HomeViewModel(INavigationService navigationService,
                             IUserSessionService userSessionService,
                             IAffectationService affectationService,
                             ICourseDAL courseDAL,
                             IChauffeurDAL chauffeurDAL)
        {
            _navigationService = navigationService;
            _userSessionService = userSessionService;
            _affectationService = affectationService;
            _courseDAL = courseDAL;
            _chauffeurDAL = chauffeurDAL;

            LogoutCommand = new RelayCommand(Logout, CanLogout);
            AffecterCommand = new RelayCommand(Affecter, PeutAffecter);

            ChargerDonnees();
        }

        private void ChargerDonnees()
        {
            CoursesDemandees = new ObservableCollection<Course>(_courseDAL.ObtenirCoursesDemandees());
            ChauffeursDisponibles = new ObservableCollection<Chauffeur>(_chauffeurDAL.ObtenirChauffeursDisponibles());
        }

        private bool PeutAffecter()
        {
            return CourseSelectionnee != null && ChauffeurSelectionne != null;
        }

        private void Affecter()
        {
            var erreurs = _affectationService.ValiderAffectation(CourseSelectionnee, ChauffeurSelectionne);

            if (erreurs.Any())
            {
                MessageAffectation = "Refusé :\n" + string.Join("\n", erreurs);
                return;
            }

            _affectationService.AffecterCourse(CourseSelectionnee, ChauffeurSelectionne);
            MessageAffectation = "Course affectée avec succès !";

            CoursesDemandees.Remove(CourseSelectionnee);
            ChauffeursDisponibles.Remove(ChauffeurSelectionne);
        }

        private void Logout()
        {
            _userSessionService.ConnectedUser = null;
            _navigationService.NavigateTo<ConnectUserViewModel>();
        }

        private bool CanLogout()
        {
            return _userSessionService.IsUserConnected;
        }
    }
}