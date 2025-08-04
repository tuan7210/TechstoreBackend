namespace TechStore.Application.Shared
{
    public interface IUseCase<TUseCaseInput, TUseCaseOutput>
        where TUseCaseInput : class
        where TUseCaseOutput : class
    {
        Task<TUseCaseOutput> ExecuteAsync(TUseCaseInput useCaseInput);
    }
}
