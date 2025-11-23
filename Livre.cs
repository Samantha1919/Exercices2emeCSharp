using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace serie4
{
    public class Livre
    {
        private string _titre;
        private string _auteur;
        private int _nbPages;
        private double _prix;
        private bool _emprunte;

        // le constructeur sert a initialiser les valeurs par defaut

        public Livre(string titre, string auteur, int nbPages, double prix) {
            _titre = titre;
            _auteur = auteur;
            _nbPages = nbPages;
            if (prix >= 0)
            {
                _prix = prix;
            }
            else {
                _prix = 0; // on met un egal psq c pr attribuer

            }
            _emprunte = false;
        }

        public Livre(string titre, string auteur, int nbPages) { // si tu donnes 3 parametres a linitialison di livre il va comprendre que c ce constructeur quil faut utiliser et dcp le prix de base ca sera de 10 vu quil est deja mis par defaut ici dedans
                                                                 // Livre livre1 = new Livre("Nivea","Samantha",34);
            _titre = titre;
            _auteur = auteur;
            _nbPages = nbPages;
            _prix = 10;
            _emprunte = false; // pas bs de le mettre dans les parametres psq on lui met directement une valeur par defaut

        }

        public string Titre {
            get => _titre;
            set => _titre = value;

        }

        public string Auteur {
            get => _auteur;
            set => _auteur = value;

        }

        public int NbPages
        {
            get => _nbPages;
            set => _nbPages = value;

        }

        public double Prix
        {
            get => _prix;

            set
            {
                if (value >= 0)
                {
                    _prix = value;
                }
            }

        }

        public void Emprunter_Livre() {
            if (_emprunte == false) // cv dire que le livre est pas emprunté dcp tu peux l'emprunter
            {
                Console.WriteLine("Vous venez d'emprunter " + _titre); // vu quoon est dans la classe livre on peut utiliser celui avec le _
                _emprunte = true;
            }
            else {
                Console.WriteLine("Ce livre est déjà en location");
            }
        
        }

        public override string ToString() // override ca sert a modifier une fonction qui existe deja
        {
            return "Nom: " + _titre + "Auteur: " + _auteur + "Nombre de pages: " + _nbPages + "prix: " + _prix + "Emprunté ou pas :" + _emprunte;
        }


    }
}
