namespace ConsoleApp1.Entity
{
    public class Etudiant
    {
        public int Id { get; set; }
        public required string Nom { get; set; }
        public List<double> Notes { get; set; } = new List<double>();

        public double Moyenne() => Notes.Count == 0 ? 0 : Notes.Average();

        public string Appreciation()
        {
            double m = Moyenne();
            if (m >= 16) return "Excellent";
            else if (m >= 14) return "Très bien";
            else if (m >= 12) return "Bien";
            else if (m >= 10) return "Passable";
            else return "Insuffisant";
        }
    }
}

