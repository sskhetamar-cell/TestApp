using AutoMapper;
using TestApp.DBContex;
using TestApp.Models;

namespace TestApp.Services
{
    public interface IDoctor
    {
        bool Save(DoctorVM obj);
        DoctorVM GetById(int id);
        List<DoctorVM> GetAll();
        bool Delete(int Id);


    }
    public class DoctorRepo : IDoctor
    {
        private readonly ClinicContext ctx;
        Mapper _mapper;
        public DoctorRepo(ClinicContext ctx)
        {
            ILoggerFactory loggerFactory = LoggerFactory.Create(builder =>
            {
                builder.AddConsole();
            });
            MapperConfiguration cnf = new MapperConfiguration(m => m.CreateMap<TblDoctor, DoctorVM>().
            ReverseMap(), loggerFactory);
            _mapper = new Mapper(cnf);
            this.ctx = ctx;
        }
        public bool Delete(int Id)
        {
            try
            {
                var doctor = ctx.TblDoctors.Find(Id);
                if (doctor != null)
                {
                    ctx.TblDoctors.Remove(doctor);
                    ctx.SaveChanges();

                }
                return true;
            }
            catch
            {
                return false;
            }


        }

        public List<DoctorVM> GetAll()
        {
            var drList = ctx.TblDoctors.ToList();
            return _mapper.Map<List<DoctorVM>>(drList);
        }

        public DoctorVM GetById(int id)
        {
            var doctor = ctx.TblDoctors.Find(id);
            return _mapper.Map<DoctorVM>(doctor);
        }

        public bool Save(DoctorVM obj)
        {
            try
            {
                var doctor = _mapper.Map<TblDoctor>(obj);
                ctx.TblDoctors.Attach(doctor);
                ctx.Entry(doctor).State = doctor.DoctorId > 0 ?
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
