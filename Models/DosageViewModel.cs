using TestApp.DBContex;

namespace TestApp.Models
{
    public class DosageViewModel
    {
        public TblDosage NewDosage { get; set; } = new TblDosage();

        public List<TblDosage> DosageList { get; set; } = new List<TblDosage>();
    }
}
