using System.Runtime.CompilerServices;
using Services;
using Entity;

namespace Views
{
    public class ConsoleView
    {
        private readonly IEtudiantService _etudiantService;
        public ConsoleView(IEtudiantService etudiantService)
        {
            _etudiantService = etudiantService;
        }

        public void menu()
        {
            while(true)
            {
                
                Console.WriteLine("1- Ajouter un etudiant");
                Console.WriteLine("2- Lister les etudiants");
                Console.WriteLine("3- Ajouter une note a un etudiant");
                Console.WriteLine("4- Afficher les notes d'un etudiant avec appreciation");
                Console.WriteLine("5- Quitter");
                int choix=int.Parse( Console.ReadLine()??"5");
                switch(choix)
                {
                    case 1:
                        SaisieEtudiant();
                        break;
                    case 2:
                        ListerEtudiants();
                        break;
                    default:
                        return; 
                }
            }
        }

        private int offset=0;
        private readonly int limite=1;
        private int page=1;
        private void ListerEtudiants()
        {
            int position;
            do
            {
                var etudiants=_etudiantService.GetAllEtudiants(offset,limite).ToList();
                int nbreEtudiantsl=_etudiantService.Count();
                int nbrePages=(int)Math.Ceiling((double)nbreEtudiantsl/limite);
                foreach(var etudiant in etudiants)
                {
                    Console.WriteLine(etudiant);
                }
                Console.WriteLine("1-Precedent");
                Console.WriteLine("2-Suivant");
                Console.WriteLine("3-Quitter");
                position=int.Parse(Console.ReadLine()??"2");
                if(position==1 )
                {
                    if (page > 1)
                    {
                        page--;
                        
                    }
                }
                else if(position==2)
                {
                    if (page < nbrePages)
                    {
                        page++;
                    }

                }
                offset=(page-1)*limite;
            }while(position!=3);
            
        }

        private Etudiant SaisieEtudiant()
        {
            String nom;
            do
            {
                Console.WriteLine("Saisir le nom de l'etudiant:");
                nom=Console.ReadLine()??"";
                
            }while(string.IsNullOrEmpty(nom));
            var classees=_etudiantService.GetAllClasses();
            foreach(var classe in classees)
            {
                Console.WriteLine($"{classe.Id}- {classe.Libelle}");
            }
            Console.WriteLine("Entrer l'ID de la classe:");
            int idClasse=int.Parse(Console.ReadLine()??"0");
            var  etudiant=new Etudiant(){
                NomComplet=nom,
                Notes=[],
            };
            var result= _etudiantService.CreateEtudiant(etudiant,idClasse);
            if(result)
            {
                Console.WriteLine("Etudiant Enregistrer avec succes");
            }
            return etudiant;
        }
    }
}