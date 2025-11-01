using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using Domain.Contracts;
using Domain.Entitys.Product;
using Services_Abstraction;
using Shared.DTOS;

namespace Services_Layer
{
    internal class ProductService(IUnitOfWork _uniteofwork ,IMapper _mapper) : IProductService
    {
        public async Task<IEnumerable<BrandDTO>> GetAllBrandsAsync()
        {
            var repo = _uniteofwork.GetRepository<ProductBrand, int>();
            var brand= await repo.GetAllAsync();
            var barndDTo = _mapper.Map <IEnumerable <BrandDTO> > (brand);
            return barndDTo;
        }

        public async Task<IEnumerable<ProductDTO>> GetAllProductsAsync()
        {
           var repo = _uniteofwork.GetRepository<Product, int>();
           var product =await repo.GetAllAsync();
           var productDTO = _mapper.Map<IEnumerable<ProductDTO>>(product);
           return productDTO;
        }

        public async Task<IEnumerable<TypeDTO>> GetAllTypesAsync()
        {
            var repo = _uniteofwork.GetRepository<ProductType, int>();
            var type = await repo.GetAllAsync();
            var typeDTO = _mapper.Map<IEnumerable<TypeDTO>>(type);
            return typeDTO;
        }

        public async Task<ProductDTO> GetProductByIdAsync(int id)
        {
            var repo =await _uniteofwork.GetRepository<Product, int>().GetByIdAsync(id);
            var productDTO = _mapper.Map<ProductDTO>(repo);
            return productDTO;

        }
    }
}
