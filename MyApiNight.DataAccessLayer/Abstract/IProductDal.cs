using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyApiNight.EntityLayer.Concrete;

namespace MyApiNight.DataAccessLayer.Abstract
{
    public interface IProductDal : IGenericDal<Product>
    {
        // metoda özgü olduğu için DAL tarafına geldik
        int getProductCount();



    }
}
