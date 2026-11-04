using Taxiturne.Model;
using Taxiturne.Model.Interfaces;
using Taxiturne.Utils.Services.Interfaces;

namespace Taxiturne.Utils.Services
{
    public class AffectationService : IAffectationService
    {
        private readonly ICourseDAL _courseDAL;
        private readonly IChauffeurDAL _chauffeurDAL;

        public AffectationService(ICourseDAL courseDAL, IChauffeurDAL chauffeurDAL)
        {
            _courseDAL = courseDAL;
            _chauffeurDAL = chauffeurDAL;
        }

        public List<string> ValiderAffectation(Course course, Chauffeur chauffeur)
        {
            var erreurs = new List<string>();

            if (course.Statut != StatutCourse.Demandee)
                erreurs.Add("La course n'est pas à l'état 'demandée'.");

            if (!chauffeur.EstDisponible)
                erreurs.Add("Le chauffeur n'est pas disponible.");

            if (chauffeur.Vehicule == null || chauffeur.Vehicule.Categorie == null)
            {
                erreurs.Add("Le chauffeur n'a pas de véhicule ou de catégorie assigné.");
                return erreurs;
            }

            var categorie = chauffeur.Vehicule.Categorie;

            if (categorie.Id != course.CategorieDemandeeId)
                erreurs.Add($"La catégorie du véhicule ({categorie.Nom}) ne correspond pas à celle demandée.");

            if (categorie.PassagersMax < course.NombrePassagers)
                erreurs.Add($"Le véhicule ne peut accueillir que {categorie.PassagersMax} passagers (demandé : {course.NombrePassagers}).");

            if (categorie.BagagesMax < course.NombreBagages)
                erreurs.Add($"Le véhicule ne peut accueillir que {categorie.BagagesMax} bagages (demandé : {course.NombreBagages}).");

            if (course.FauteuilRoulant && !categorie.PossedeRampe)
                erreurs.Add("Le véhicule ne possède pas de rampe d'accès.");

            if (course.AnimalABord && !chauffeur.Vehicule.AccepteAnimaux)
                erreurs.Add("Le véhicule n'accepte pas les animaux.");

            if (course.SiegeEnfantRequis && !chauffeur.Vehicule.PossedeSiegeEnfant)
                erreurs.Add("Le véhicule ne possède pas de siège d'enfant.");

            return erreurs;
        }

        public void AffecterCourse(Course course, Chauffeur chauffeur)
        {
            course.Statut = StatutCourse.Affectee;
            course.ChauffeurId = chauffeur.Id;
            chauffeur.EstDisponible = false;

            _courseDAL.MettreAJour(course);
            _chauffeurDAL.MettreAJour(chauffeur);
        }
    }
}