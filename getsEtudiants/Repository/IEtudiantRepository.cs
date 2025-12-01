using Entity;

namespace Repository
{
    public interface IEtudiantRepository
    {
        public bool AddEtudiant(Etudiant etudiant);
        public Etudiant? FindById(int id);
        public int Count();
        public IEnumerable<Etudiant> FindAll(int offset,int limite);
    }
}