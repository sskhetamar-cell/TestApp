using TestApp.DBContex;

namespace TestApp.Models
{
    public class Frequency
    {
        public TblFrequency NewFrequency { get; set; } = new TblFrequency();
        public List<TblFrequency> FrequencyList { get; set; } = new List<TblFrequency>();
    }
}
