namespace Common
{
    public class New
    {
        public string Name { get; set; }
        public DateTime Date { get; set; }
        public string Src { get; set; }
        public New (string name, DateTime date, string src)
        {
            Name = name;
            Date = date;
            Src = src;
        }
    }
}
