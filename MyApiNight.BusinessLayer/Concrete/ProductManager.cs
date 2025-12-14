using MyApiNight.BusinessLayer.Abstract;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyApiNight.EntityLayer.Concrete;
using MyApiNight.DataAccessLayer.Abstract;

namespace MyApiNight.BusinessLayer.Concrete
{
    public class ProductManager : IProductService
    {
        private readonly IProductDal _productdal;
        public ProductManager(IProductDal productdal)
        {
            _productdal = productdal;
        }
        public void TDelete(int id)
        {
            
            _productdal.Delete(id);

        }

        public List<Product> TGetAll()
        {
            return _productdal.GetAll();
        }

        public Product TGetById(int id)
        {
            return _productdal.GetById(id);
        }

        public int TGetProductCount()
        {
           return _productdal.getProductCount();
        }

        public void TInsert(Product entity)
        {
            _productdal.Insert(entity);
        }

        public void TUpdate(Product entity)
        {
            _productdal.Update(entity);
        }
    }
}
