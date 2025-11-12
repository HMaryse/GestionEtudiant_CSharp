using ConsoleApp1.Entity;

namespace gestion_etudiant.Repository
{
    public interface IEtudiantRepository
    {
        void Ajouter(Etudiant e);
        List<Etudiant> Lister();
        Etudiant? TrouverParId(int id);
        void Supprimer(int id);
    }
}
