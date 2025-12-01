using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Domain.Contracts;
using Services_Abstraction;
using Services_Layer.Service;

namespace Services_Layer.ServiceManger
{
    public class ServiceManger(IUnitOfWork unitOfWork, IMapper mapper) : IServiceManger
    {
        //Contains All Services in one Place such as unitOfWork contains all Repositories
        //Lazy Loading for better Performance thats mean create service only when its needed 

        private readonly Lazy<IProductService> _productService = new Lazy<IProductService>(() => new ProductService(unitOfWork, mapper));
        public IProductService ProductService => _productService.Value;
    }
}
