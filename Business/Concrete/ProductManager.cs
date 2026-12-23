using Business.Abstract;
using Core.Utilities.Results;
using DataAccess.Abstract;
using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Business.Constants;

namespace Business.Concrete
{
    public class ProductManager : IProductService
    {
        private IProductDal _productDal;

        public ProductManager(IProductDal productDal)
        {
            _productDal = productDal;
        }

        public IDataResult<Product> GetById(int productId)
        {
            var product = _productDal.Get(p => p.ProductID == productId);
            if (product == null)
            {
                return new ErrorDataResult<Product>(Messages.ProductNotFound);
            }

            return new SuccessDataResult<Product>(product);
        }

        public IDataResult<List<Product>> GetList()
        {
            return new SuccessDataResult<List<Product>>(_productDal.GetList().ToList());
        }

        public IDataResult<List<Product>> GetListByCategory(int categoryId)
        {
            return new SuccessDataResult<List<Product>>(_productDal.GetList(p => p.CategoryId == categoryId).ToList());
        }

        public IResult Add(Product product)
        {
            _productDal.Add(product);
            return new SuccessResult(Messages.ProductAdded);
        }

        public IResult Delete(Product product)
        {
            if (_productDal.Get(p => p.ProductID == product.ProductID) == null)
            {
                return new ErrorResult(Messages.ProductNotFound);
            }

            _productDal.Delete(product);
            return new SuccessResult(Messages.ProductDeleted);
        }

        public IResult Update(Product product)
        {
            if (_productDal.Get(p => p.ProductID == product.ProductID) == null)
            {
                return new ErrorResult(Messages.ProductNotFound);
            }

            _productDal.Update(product);
            return new SuccessResult(Messages.ProductUpdated);
        }
    }
}