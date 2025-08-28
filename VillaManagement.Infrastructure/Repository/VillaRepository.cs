using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using VillaManagement.Application.Common.Interfaces;
using VillaManagement.Domain.Entities;
using VillaManagement.Infrastructure.Data;


namespace VillaManagement.Infrastructure.Repository
{
    public class VillaRepository : Repository<Villa>, IVillaRepository
    {
        private readonly ApplicationDbContext _db;

        public VillaRepository(ApplicationDbContext db) :base(db)
        {
            _db = db;
        }
        public void Add(Villa entity)
        {
            _db.Villas.Add(entity);
        }

//        public Villa Get(Expression<Func<Villa, bool>> filter, string? IncludeProject = null)
//        {
//            IQueryable<Villa> query = _db.Set<Villa>();
//            if (filter != null)
//            {
//                query = query.Where(filter);
//            }

//            if (!string.IsNullOrEmpty(IncludeProject))
//            {
//                // If IncludeProject is not null or empty, we will include the properties specified in IncludeProject
//                foreach (var includeProperty in IncludeProject.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
//                {
//                    query = query.Include(IncludeProject);
//                }

//            }

//#pragma warning disable CS8603 // Possible null reference return.
//            return query.FirstOrDefault();
//#pragma warning restore CS8603 // Possible null reference return.
//        }

//        public IEnumerable<Villa> GetAll(Expression<Func<Villa, bool>>? filter = null, string? IncludeProject = null)
//        {
//            IQueryable<Villa> query = _db.Set<Villa>();
//            if (filter != null)
//            {
//                query = query.Where(filter);
//            }

//            if (!string.IsNullOrEmpty(IncludeProject))
//            {
//                // If IncludeProject is not null or empty, we will include the properties specified in IncludeProject
//                foreach (var includeProperty in IncludeProject.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
//                {
//                    query = query.Include(IncludeProject);
//                }

//            }
//            return query.ToList();

//        }

        //public void Remove(Villa entity)
        //{
        //    _db.Villas.Remove(entity);
        //}

        public void save()
        {
            _db.SaveChanges();
        }

        public void Update(Villa entity)
        {
            _db.Villas.Update(entity);
        }
    }
}
