using Entity;

namespace Repository
{
    public interface IClasseRepository
    {
        public Classe? FindById(int id);
        public IEnumerable<Classe> FindAll();
    }
}