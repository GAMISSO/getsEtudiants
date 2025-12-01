using Entity;

namespace Repository
{
    

    public class ClasseRepository : IClasseRepository
    {
        private readonly List<Classe> _classes=new List<Classe>();
        public ClasseRepository()
        {
            _classes.AddRange([
                new Classe(){
                    Libelle="L3 GLRS",
                    Id=1
                },
                new Classe(){
                    Libelle="L3 CDSD",
                    Id=2
                }
            ]);
        }
        public Classe? FindById(int id)
        {
            return _classes.SingleOrDefault(e=>e.Id==id);
        }
        public IEnumerable<Classe> FindAll()
        {
            return _classes;
        }
    }
}