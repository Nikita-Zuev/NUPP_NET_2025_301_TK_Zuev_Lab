using ShopSystem.Common;
using ShopSystem.Infrastructure.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;


namespace ShopSystem.Infrastructure
{

    public class DbShopService<T> : ICrudServiceAsync<T> where T : class
    {
        private readonly IRepository<T> _repository;
        private readonly ShopSystemContext _context;

        public DbShopService(IRepository<T> repository, ShopSystemContext context)
        {
            _repository = repository;
            _context = context;
        }

        public async Task<bool> CreateAsync(T element)
        {
            await _repository.AddAsync(element);
            return await SaveAsync();
        }

        public async Task<T> ReadAsync(Guid id)
        {

            return await _repository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<T>> ReadAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<IEnumerable<T>> ReadAllAsync(int page, int amount)
        {

            var all = await _repository.GetAllAsync();
            return all.Skip((page - 1) * amount).Take(amount);
        }

        public async Task<bool> UpdateAsync(T element)
        {
            await _repository.Update(element);
            return await SaveAsync();
        }

        public async Task<bool> RemoveAsync(T element)
        {
            await _repository.Delete(element);
            return await SaveAsync();
        }

        public async Task<bool> SaveAsync()
        {

            return await _context.SaveChangesAsync() > 0;
        }


        public IEnumerator<T> GetEnumerator()
        {
            return _context.Set<T>().ToList().GetEnumerator();
        }

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}