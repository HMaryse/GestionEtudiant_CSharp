using System;
using ConsoleApp1.Services;
using ConsoleApp1.Services.Impl;
using gestion_etudiant.Services;

namespace ConsoleApp1.Views
{
    public class Menu
    {
        private readonly IEtudiantService service;

        public Menu()
        {
            service = new EtudiantService();
        }

        private int LireInt(string prompt)
        {
            int val;
            Console.Write(prompt);
            while (!int.TryParse(Console.ReadLine(), out val))
            {
                Console.Write("Entrée invalide. ");
                Console.Write(prompt);
            }
            return val;
        }

        private double LireDouble(string prompt)
        {
            double val;
            Console.Write(prompt);
            while (!double.TryParse(Console.ReadLine(), out val))
            {
                Console.Write("Entrée invalide. ");
                Console.Write(prompt);
            }
            return val;
        }

        public void Afficher()
        {
            int choix;
            do
            {
                Console.WriteLine("\n=== MENU GESTION DES ETUDIANTS ===");
                Console.WriteLine("1. Ajouter un étudiant");
                Console.WriteLine("2. Afficher les étudiants");
                Console.WriteLine("3. Ajouter une note à un étudiant");
                Console.WriteLine("4. Supprimer un étudiant");
                Console.WriteLine("5. Afficher le meilleur étudiant");
                Console.WriteLine("6. Moyenne de la classe");
                Console.WriteLine("7. Quitter");
                choix = LireInt("Choix : ");

                switch (choix)
                {
                    case 1:
                        Console.Write("Nom de l'étudiant : ");
                        string nom = Console.ReadLine() ?? string.Empty;
                        service.AjouterEtudiant(nom);
                        break;

                    case 2:
                        var etudiants = service.ListerEtudiants();
                        etudiants.ForEach(e =>
                            Console.WriteLine($"{e.Id} - {e.Nom} | Moyenne: {e.Moyenne():F2} ({e.Appreciation()})"));
                        break;

                    case 3:
                        int id = LireInt("ID de l'étudiant : ");
                        double note = LireDouble("Note : ");
                        service.AjouterNote(id, note);
                        break;

                    case 4:
                        int idSup = LireInt("ID à supprimer : ");
                        service.SupprimerEtudiant(idSup);
                        break;

                    case 5:
                        var best = service.MeilleurEtudiant();
                        if (best != null)
                            Console.WriteLine($"Meilleur étudiant : {best.Nom} ({best.Moyenne():F2})");
                        else
                            Console.WriteLine("Aucun étudiant trouvé.");
                        break;

                    case 6:
                        Console.WriteLine($"Moyenne de la classe : {service.MoyenneClasse():F2}");
                        break;

                    case 7:
                        Console.WriteLine("Fin du programme.");
                        break;

                    default:
                        Console.WriteLine("Choix invalide !");
                        break;
                }

            } while (choix != 7);
        }
    }
}
