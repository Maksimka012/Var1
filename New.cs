using System.Globalization;

namespace Common
{
    public class New
    {
        public string Name { get; set; }
        public DateTime Date { get; set; }
        public string Src { get; set; }
        public string Tag { get; set; }
        public New (string name, DateTime date, string src, string tag)
        {
            Name = name;
            Date = date;
            Src = src;
            Tag = tag;
        }
    }
}
