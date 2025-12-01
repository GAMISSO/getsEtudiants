namespace Entity
{
    public enum AppreciationEnum
    {
        PASSABLE,
        TBIEN,
        BIEN
    }
    public class Note
    {
        public int Id{get;set;}
        public AppreciationEnum Appreciation{get;set;}
        public int Valeur{get;set;}
        public override string ToString()
        {
            return $"{Id}-{Valeur}-{Appreciation.ToString()}";
        }
    }
}