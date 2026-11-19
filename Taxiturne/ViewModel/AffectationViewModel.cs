using System.Collections.ObjectModel;
using System.Windows.Input;
using Taxiturne.Model;
using Taxiturne.Model.Interfaces;
using Taxiturne.Utils;
using Taxiturne.Utils.Commands;

namespace Taxiturne.ViewModel
{
    public class AffectationViewModel : BaseViewModel
    {
        private readonly ICourseDAL _courseDAL;
        private readonly IChauffeurDAL _chauffeurDAL;

        private IReadOnlyList<Chauffeur> _tousLesChauffeursDisponibles = new List<Chauffeur>();
        private Course? _courseSelectionnee;
        private Chauffeur? _chauffeurSelectionne;
        private bool _filtrerParCategorieDemandee;

        public AffectationViewModel(ICourseDAL courseDAL, IChauffeurDAL chauffeurDAL)
        {
            _courseDAL = courseDAL;
            _chauffeurDAL = chauffeurDAL;

            RafraichirCommand = new RelayCommand(ChargerListes);

            ChargerListes();
        }

        public ObservableCollection<Course> CoursesEnAttente { get; } = new();
        public ObservableCollection<Chauffeur> ChauffeursDisponibles { get; } = new();

        public ICommand RafraichirCommand { get; }

        public Course? CourseSelectionnee
        {
            get => _courseSelectionnee;
            set
            {
                _courseSelectionnee = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(EstCourseSelectionnee));
                OnPropertyChanged(nameof(AucuneCourseSelectionnee));
                OnPropertyChanged(nameof(SelectionEstComplete));
                AfficherChauffeursSelonFiltre();
            }
        }

        public Chauffeur? ChauffeurSelectionne
        {
            get => _chauffeurSelectionne;
            set
            {
                _chauffeurSelectionne = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(EstChauffeurSelectionne));
                OnPropertyChanged(nameof(AucunChauffeurSelectionne));
                OnPropertyChanged(nameof(SelectionEstComplete));
            }
        }

        public bool FiltrerParCategorieDemandee
        {
            get => _filtrerParCategorieDemandee;
            set
            {
                _filtrerParCategorieDemandee = value;
                OnPropertyChanged();
                AfficherChauffeursSelonFiltre();
            }
        }

        public bool EstCourseSelectionnee => CourseSelectionnee != null;
        public bool EstChauffeurSelectionne => ChauffeurSelectionne != null;
        public bool AucuneCourseSelectionnee => !EstCourseSelectionnee;
        public bool AucunChauffeurSelectionne => !EstChauffeurSelectionne;
        public bool SelectionEstComplete => EstCourseSelectionnee && EstChauffeurSelectionne;
        public bool AucuneCourseEnAttente => CoursesEnAttente.Count == 0;
        public bool AucunChauffeurAffichable => ChauffeursDisponibles.Count == 0;

        public void ChargerListes()
        {
            ChargerCourses();
            ChargerChauffeurs();
        }

        private void ChargerCourses()
        {
            CoursesEnAttente.RemplacerPar(_courseDAL.ObtenirCoursesDemandees());
            CourseSelectionnee = null;
            OnPropertyChanged(nameof(AucuneCourseEnAttente));
        }

        private void ChargerChauffeurs()
        {
            _tousLesChauffeursDisponibles = _chauffeurDAL.ObtenirChauffeursDisponibles();
            ChauffeurSelectionne = null;
            AfficherChauffeursSelonFiltre();
        }

        private void AfficherChauffeursSelonFiltre()
        {
            ChauffeursDisponibles.RemplacerPar(FiltrerChauffeurs());
            DeselectionnerChauffeurMasque();
            OnPropertyChanged(nameof(AucunChauffeurAffichable));
        }

        private IEnumerable<Chauffeur> FiltrerChauffeurs()
        {
            if (!FiltrerParCategorieDemandee || CourseSelectionnee == null)
            {
                return _tousLesChauffeursDisponibles;
            }

            int categorieDemandeeId = CourseSelectionnee.CategorieDemandeeId;
            return _tousLesChauffeursDisponibles.Where(chauffeur => chauffeur.Vehicule.CategorieId == categorieDemandeeId);
        }

        private void DeselectionnerChauffeurMasque()
        {
            bool chauffeurSelectionneEstMasque = ChauffeurSelectionne != null
                                              && !ChauffeursDisponibles.Contains(ChauffeurSelectionne);
            if (chauffeurSelectionneEstMasque)
            {
                ChauffeurSelectionne = null;
            }
        }
    }
}