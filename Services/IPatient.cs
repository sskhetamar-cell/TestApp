using AutoMapper;
using System.Numerics;
//using TestApp.DbContex;
using TestApp.DBContex;
using TestApp.Models;

namespace TestApp.Services
{
    public interface IPatient
    {
        bool Save(PatientVM obj);
        PatientVM GetById(int id);
        List<PatientVM> GetAll();
        bool Delete(int Id);


    }
    public class PatientRepo : IPatient
    {
        private readonly ClinicContext ctx;
        Mapper _mapper;
        public PatientRepo(ClinicContext ctx)
        {
            ILoggerFactory loggerFactory = LoggerFactory.Create(builder =>
            {
                builder.AddConsole();
            });
            MapperConfiguration cnf = new MapperConfiguration(m => m.CreateMap<TblPatient, PatientVM>().
            ReverseMap(), loggerFactory);
            _mapper = new Mapper(cnf);
            this.ctx = ctx;
        }
        public bool Delete(int Id)
        {
            try
            {
                var Pat = ctx.TblPatients.Find(Id);
                if (Pat != null)
                {
                    ctx.TblPatients.Remove(Pat);
                    ctx.SaveChanges();

                }
                return true;
            }
            catch
            {
                return false;
            }


        }

        public List<PatientVM> GetAll()
        {
            var PatList = ctx.TblPatients.ToList();
            return _mapper.Map<List<PatientVM>>(PatList);
        }

        public PatientVM GetById(int id)
        {
            var patient = ctx.TblPatients.Find(id);
            return _mapper.Map<PatientVM>(patient);
        }

        public bool Save(PatientVM obj)
        {
            try
            {
                var patient = _mapper.Map<TblPatient>(obj);
                ctx.TblPatients.Attach(patient);
                ctx.Entry(patient).State = patient.PatientId > 0 ?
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
