namespace Entity
{
    public class Classe
    {
        public int Id{get;set;}
        public required string Libelle{get;set;}
        public override string ToString()
        {
            return $"{Id}-{Libelle}";
        }
    }
}