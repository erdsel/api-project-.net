using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyApiNight.DataAccessLayer.Repositories;
using MyApiNight.DataAccessLayer.Abstract;
using MyApiNight.EntityLayer.Concrete;
using MyApiNight.DataAccessLayer.Context;


namespace MyApiNight.DataAccessLayer.EntityFramework
{
    public class EfProductDal : GenericRepository<Product>, IProductDal
    {
        public EfProductDal(ApiContext context) : base(context)
        {

        }

        public int getProductCount()
        {
            var _context = new ApiContext(); //bir örnek almak
            var value = _context.Products.Count();
            return value;   
        }
    }
}
