using Taxiturne.Model;

namespace Taxiturne.Utils.Services.Interfaces
{
    public interface IAffectationService
    {
        /// <summary>
        /// Valide si une course peut être affectée à un chauffeur.
        /// </summary>
        /// <returns>
        /// Une liste de messages d'erreur. Si la liste est vide, l'affectation est valide.
        /// </returns>
        List<string> ValiderAffectation(Course course, Chauffeur chauffeur);

        /// <summary>
        /// Effectue l'affectation.
        /// </summary>
        void AffecterCourse(Course course, Chauffeur chauffeur);
    }
}