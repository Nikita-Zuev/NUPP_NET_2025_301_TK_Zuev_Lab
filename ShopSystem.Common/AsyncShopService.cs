using System.Collections;
using System.Text.Json;

namespace ShopSystem.Common
{
    public class AsyncShopService<T> : ICrudServiceAsync<T> where T : class
    {
        private List<T> _storage = new List<T>();
        private readonly string _filePath;
        private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1); 

        public AsyncShopService(string filePath)
        {
            _filePath = filePath;
        }

        public async Task<bool> CreateAsync(T element)
        {
            await _semaphore.WaitAsync();
            try
            {
                _storage.Add(element);
                return true;
            }
            finally { _semaphore.Release(); }
        }

        public async Task<IEnumerable<T>> ReadAllAsync() => await Task.FromResult(_storage);

        public async Task<IEnumerable<T>> ReadAllAsync(int page, int amount)
        {
            return await Task.FromResult(_storage.Skip((page - 1) * amount).Take(amount));
        }

        public async Task<T> ReadAsync(Guid id)
        {
            return await Task.FromResult(_storage.FirstOrDefault(x => (Guid)x.GetType().GetProperty("Id").GetValue(x) == id));
        }

        public async Task<bool> UpdateAsync(T element) => await Task.FromResult(true);

        public async Task<bool> RemoveAsync(T element)
        {
            await _semaphore.WaitAsync();
            try { return _storage.Remove(element); }
            finally { _semaphore.Release(); }
        }

        public async Task<bool> SaveAsync()
        {
            await _semaphore.WaitAsync();
            try
            {
                var json = JsonSerializer.Serialize(_storage);
                await File.WriteAllTextAsync(_filePath, json);
                return true;
            }
            finally { _semaphore.Release(); }
        }

        
        public IEnumerator<T> GetEnumerator() => _storage.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}