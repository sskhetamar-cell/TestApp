using AutoMapper;
//using TestApp.DbContex;
using TestApp.DBContex;
using TestApp.Models;

namespace TestApp.Services
{
    public interface IMedicine
    {
        bool Save(MedicineVM obj);
        MedicineVM GetById(int id);
        List<MedicineVM> GetAll();
        bool Delete(int Id);
        List<TblMedicineType> GetAllTypes();
        List<TblCategory> GetAllCategories();

    }
    public class MedicineRepo : IMedicine
    {

        //ClinicContext ctx = new ClinicContext();
        private readonly ClinicContext ctx;
        Mapper _mapper;
        public MedicineRepo(ClinicContext ctx)
        {
            ILoggerFactory loggerFactory = LoggerFactory.Create(builder =>
            {
                builder.AddConsole();
            });
            MapperConfiguration cnf = new MapperConfiguration(m => m.CreateMap<TblMedicine, MedicineVM>().
            ReverseMap(), loggerFactory);
            _mapper = new Mapper(cnf);
            this.ctx = ctx;
        }
        public bool Delete(int Id)
        {
            try
            {
                var Med = ctx.TblMedicines.Find(Id);
                if (Med != null)
                {
                    ctx.TblMedicines.Remove(Med);
                    ctx.SaveChanges();

                }
                return true;
            }
            catch
            {
                return false;
            }


        }

        public List<MedicineVM> GetAll()
        {
            var MedList = ctx.TblMedicines.ToList();
            return _mapper.Map<List<MedicineVM>>(MedList);
        }

        public List<TblMedicineType> GetAllTypes()
        {
            return ctx.TblMedicineTypes.ToList();
        }

        public List<TblCategory> GetAllCategories()
        {
            return ctx.TblCategories.ToList();
        }


        public MedicineVM GetById(int id)
        {
            var Med = ctx.TblMedicines.Find(id);
            return _mapper.Map<MedicineVM>(Med);
        }

        public bool Save(MedicineVM obj)
        {
            try
            {
                var medicine = _mapper.Map<TblMedicine>(obj);
                ctx.TblMedicines.Attach(medicine);
                ctx.Entry(medicine).State = medicine.MedicineId > 0 ?
                                        Microsoft.EntityFrameworkCore.EntityState.Modified
                                        :
                                        Microsoft.EntityFrameworkCore.EntityState.Added;
                ctx.SaveChanges();
                return true;
            }
            catch (Exception)
            {
                return false;
            }


        }


    }
}
