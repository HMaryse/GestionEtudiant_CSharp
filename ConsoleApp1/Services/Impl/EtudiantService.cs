using ConsoleApp1.Entity;

using gestion_etudiant.Repository;
using gestion_etudiant.Repository.Impl;
using gestion_etudiant.Services;

namespace ConsoleApp1.Services.Impl
{
    public class EtudiantService : IEtudiantService
    {
        private readonly IEtudiantRepository repo;

        public EtudiantService()
        {
            repo = new EtudiantRepository();
        }

        public void AjouterEtudiant(string nom)
        {
            repo.Ajouter(new Etudiant { Nom = nom });
        }

        public void AjouterNote(int id, double note)
        {
            var etu = repo.TrouverParId(id);
            if (etu != null)
            {
                etu.Notes.Add(note);
            }
        }

        public List<Etudiant> ListerEtudiants() => repo.Lister();

        public void SupprimerEtudiant(int id)
        {
            repo.Supprimer(id);
        }

        public Etudiant? MeilleurEtudiant()
        {
            var liste = repo.Lister();
            if (liste.Count == 0) return null;
            return liste.OrderByDescending(e => e.Moyenne()).First();
        }

        public double MoyenneClasse()
        {
            var liste = repo.Lister();
            if (liste.Count == 0) return 0;
            return liste.Average(e => e.Moyenne());
        }
    }
}
