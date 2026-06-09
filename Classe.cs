using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HNI_TPmoyennes
{
    class Classe
    {
        public string nomClasse { get; private set; }
        public List<Eleve> eleves;
        public List<string> matieres;

        public Classe(string nomClasse)
        {
            this.nomClasse = nomClasse;
            this.eleves = new List<Eleve>();
            this.matieres = new List<string>();
        }

        public void ajouterEleve(string prenom, string nom)
        {
            if (eleves.Count < 30)
            {
                Eleve e = new Eleve(prenom, nom);
                eleves.Add(e);
            }
        }
        public void ajouterMatiere(string matiere)
        {
            if (matieres.Count < 10)
                matieres.Add(matiere);

        }
        public float moyenneMatiere(int matiere)
        {
            float somme = 0;
            foreach (Eleve e in eleves)
                somme += e.moyenneMatiere(matiere);
            float moyenne = (eleves.Count == 0) ? 0 : somme / eleves.Count;
            return (float)(Math.Truncate((double)moyenne * 100) / 100);
        }
        public float moyenneGeneral()
        {
            float somme = 0;
            for (int i = 0; i < matieres.Count; i++)
                somme += moyenneMatiere(i);
            float moyenne = (matieres.Count == 0) ? 0 : somme / matieres.Count;
            return (float)(Math.Truncate((double)moyenne * 100) / 100);
        }

    }
}