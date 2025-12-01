using Entity;

namespace Services
{
    public interface IEtudiantService
    {
        public bool CreateEtudiant(Etudiant etudiant,int idClasse);
        public Etudiant? GetEtudiantById(int id);
        public Classe? GetClasseById(int id);
        public IEnumerable<Etudiant> GetAllEtudiants(int offset,int limite);
        public IEnumerable<Classe> GetAllClasses();
        public int Count();
    }
}