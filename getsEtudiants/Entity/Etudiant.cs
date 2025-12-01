namespace Entity
{
    public class Etudiant
    {
        public int Id{get;set;}
        public required string NomComplet{get;set;}
        public  Classe ClasseEtu{get;set;}
        public List<Note>? Notes{get;set;}
        public override string ToString()
        {
            return $"{Id}-{NomComplet}-{ClasseEtu.Libelle}";
        }
    }
}