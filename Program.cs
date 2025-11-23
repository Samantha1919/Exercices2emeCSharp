using System.Diagnostics;
using System.Text;

namespace serie4
{
    public class Program
    {
        static void Main(string[] args)
        {
            //Livre livre1 = new Livre("Nivea","Samantha",34); // c les valeurd sans _
            //livre1.Prix = -1000;
            //Livre livre2 = new Livre("Jsp","Fabio",23,-100);
            //Console.WriteLine(livre2.Prix);
            //Console.WriteLine(livre1.Titre); // on utilise le truc avec la maj vu que ce qui est publique et on utilise ca au lieu dappeler la vraie variable pr pas quôn puisse la modifier direcetement
            //Console.WriteLine(livre2.ToString());

            //1.Créez une instance de la classe "Livre" avec le premier constructeur
            //2.Faites - en sorte que le premier livre soit emprunté

            Livre premierLivre = new Livre("Coucou", "P", 23, 45);
            premierLivre.Emprunter_Livre(); // ca met dcp emprunte a true grace a la methode
            //3.Créez une instance de la classe "Livre" avec le deuxième constructeur
            Livre deuxiemeLivre = new Livre("Moby Dick", "Claude", 45); // le prix sera de 10 chf
            //4.Affichez grâce à la méthode "ToString()" les informations des deux livres
            Console.WriteLine(premierLivre.ToString());
            Console.WriteLine(deuxiemeLivre.ToString());
            //5.Changez le titre du premier livre
            premierLivre.Titre = "Coeur coco"; // modifie le titre grace au set
            //6.Affichez les informations pour qu'on puisse vérifier le changement effectué
            Console.WriteLine("Nouveau titre du premier livre: " + premierLivre.Titre); // lit le titre grace au get
            //7.Changez le prix du deuxième livre
            deuxiemeLivre.Prix = 12; // je pense que cv pas marcher vu que c 10 par defaut ? si ca marche mais comment ? 
            //8.Affichez les informations du livre pour qu'on puisse vérifier le changement effectué
            Console.WriteLine(deuxiemeLivre.Prix);

        }

    }
}
