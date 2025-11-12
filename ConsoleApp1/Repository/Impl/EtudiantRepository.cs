using ConsoleApp1.Entity;

namespace gestion_etudiant.Repository.Impl
{
    public class EtudiantRepository : IEtudiantRepository
    {
        private List<Etudiant> etudiants = new List<Etudiant>();
        private int compteur = 1;

        public void Ajouter(Etudiant e)
        {
            e.Id = compteur++;
            etudiants.Add(e);
        }

        public List<Etudiant> Lister() => etudiants;

        public Etudiant? TrouverParId(int id)
        {
            return etudiants.FirstOrDefault(e => e.Id == id);
        }

        public void Supprimer(int id)
        {
            var etu = TrouverParId(id);
            if (etu != null)
                etudiants.Remove(etu);
        }
    }
}
