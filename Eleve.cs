using System;
using System.Collections.Generic;

namespace HNI_TPmoyennes
{
    class Eleve
    {
        public string prenom { get; private set; }
        public string nom { get; private set; }
        private List<Note> notes;

        public Eleve(string prenom, string nom)
        {
            this.prenom = prenom;
            this.nom = nom;
            this.notes = new List<Note>();
        }

        public void ajouterNote(Note n)
        {
            if (notes.Count < 200)
                notes.Add(n);
        }

        public float moyenneMatiere(int matiere)
        {
            float somme = 0;
            int count = 0;

            foreach (Note n in notes)
            {
                if (n.matiere == matiere)
                {
                    somme += n.note;
                    count++;
                }
            }

            float moyenne = (count == 0) ? 0 : somme / count;
            return (float)(Math.Truncate((double)moyenne * 100) / 100);
        }
        public float moyenneGeneral()
        {
            List<int> matieres = new List<int>();
            foreach (Note n in notes)
            {
                if (!matieres.Contains(n.matiere))
                    matieres.Add(n.matiere);
            }
            float somme = 0;
            foreach (int m in matieres)
                somme += moyenneMatiere(m);
            float moyenne = (matieres.Count == 0) ? 0 : somme / matieres.Count;
            return (float)(Math.Truncate((double)moyenne * 100) / 100);
        }
    }
}