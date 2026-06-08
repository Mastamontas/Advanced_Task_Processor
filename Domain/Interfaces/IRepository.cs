using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Interfaces
{
    public interface IRepository<T> where T : BaseEntity
    {
        Task<T> GetAllAsync();
        Task<T> GetByIdAsync(int id);

        //write methods - singular
        //here its void because it only changes the state of the entity, commited by save changes. 
        //also, as it changes the state of the entity, it should take into the parameter the entity, so it doesnt do 2 operations in one method call
        void DeleteAsync(T entity);

        //here its void because it only changes the state of the entity, commited by save changes.
        void UpdateAsync(T entity);
        Task<T> CreateAsync(T entity);

        //write methods - plural
        //Task DeleteAsync(IEnumerable<int> ids); YAGNI development
    }
}
