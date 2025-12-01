using Entity;
using Repository;

namespace Services
{
    public class EtudiantService : IEtudiantService
    {
        private readonly IEtudiantRepository _etudiantRepository;
        private readonly IClasseRepository _classeRepository;
        public EtudiantService(IEtudiantRepository etudiantRepository,IClasseRepository classeRepository)
        {
            _etudiantRepository = etudiantRepository;
            _classeRepository=classeRepository;
        }
        public bool CreateEtudiant(Etudiant etudiant,int idClasse)
        {
            var classe=_classeRepository.FindById(idClasse);
            if (classe != null)
            {
                etudiant.ClasseEtu = classe;
                _etudiantRepository.AddEtudiant(etudiant);
                return true;
            } ;
            return false;
            // return _etudiantRepository.AddEtudiant(etudiant);
        }

        public Etudiant? GetEtudiantById(int id)
        {
            return _etudiantRepository.FindById(id);
        }

        public Classe? GetClasseById(int id)
        {
            return _classeRepository.FindById(id);
        }

        public IEnumerable<Etudiant> GetAllEtudiants(int offset, int limite)
        {
            return _etudiantRepository.FindAll(offset,limite);
        }

        public IEnumerable<Classe> GetAllClasses()
        {
            return _classeRepository.FindAll();
        }

        public int Count()
        {
            return _etudiantRepository.Count();
        }
    }
}