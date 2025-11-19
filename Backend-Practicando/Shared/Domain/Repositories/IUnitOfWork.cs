namespace Backend_Practicando.Shared.Domain.Repositories;


public interface IUnitOfWork
{
    Task CompleteAsync();
}


