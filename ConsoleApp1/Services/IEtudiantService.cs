using ConsoleApp1.Entity;

namespace gestion_etudiant.Services
{
    public interface IEtudiantService
    {
        void AjouterEtudiant(string nom);
        void AjouterNote(int id, double note);
        List<Etudiant> ListerEtudiants();
        void SupprimerEtudiant(int id);
        Etudiant? MeilleurEtudiant();
        double MoyenneClasse();
    }
}
