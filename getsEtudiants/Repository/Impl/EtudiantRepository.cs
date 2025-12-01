using Entity;

namespace Repository
{
    

    public class EtudiantRepository : IEtudiantRepository
    {
        private readonly List<Etudiant> _etudiants=new List<Etudiant>();
        private static int counter=0;
        public EtudiantRepository()
        {
            
        }
        public bool AddEtudiant(Etudiant etudiant)
        {
            etudiant.Id=++counter;
            _etudiants.Add(etudiant);
            return true;
        }
        public Etudiant? FindById(int id)
        {
            return _etudiants.SingleOrDefault(e=>e.Id==id);
        }
        public IEnumerable<Etudiant> FindAll(int offset, int limite)
        {
            return _etudiants.Skip(offset).Take(limite);
        }
        public int Count()
        {
            return _etudiants.Count();
        }
    }
}