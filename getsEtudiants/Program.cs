// See https://aka.ms/new-console-template for more information
using Repository;
using Services;
using Views;
//polymorphisme
IEtudiantRepository etudiantRepository = new EtudiantRepository();
IClasseRepository classeRepository=new ClasseRepository();
IEtudiantService etudiantService=new EtudiantService(etudiantRepository,classeRepository);
ConsoleView view=new ConsoleView(etudiantService);
view.menu();
