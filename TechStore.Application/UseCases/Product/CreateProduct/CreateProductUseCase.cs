using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TechStore.Application.Shared;

namespace TechStore.Application.UseCases.Product.CreateProduct
{
    public class CreateProductUseCase : IUseCase<CreateProductUseCaseInput, CreateProductUseCaseOutput>
    {
        public Task<CreateProductUseCaseOutput> ExecuteAsync(CreateProductUseCaseInput useCaseInput)
        {
            // Implementation of the use case logic goes here
            throw new NotImplementedException();
        }
    }
}
