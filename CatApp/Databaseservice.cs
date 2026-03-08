using SQLite;
using CatApp.Models;

namespace CatApp.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection? _database;

        private string DatabasePath =>
            Path.Combine(FileSystem.AppDataDirectory, "cats.db3");

        private async Task InitAsync()
        {
            if (_database is not null)
                return;

            _database = new SQLiteAsyncConnection(DatabasePath);
            await _database.CreateTableAsync<Cat>();
        }

        public async Task<List<Cat>> GetCatsAsync()
        {
            await InitAsync();
            return await _database!.Table<Cat>().OrderBy(c => c.Name).ToListAsync();
        }

        public async Task<Cat?> GetCatAsync(int localId)
        {
            await InitAsync();
            return await _database!.Table<Cat>().Where(c => c.LocalId == localId).FirstOrDefaultAsync();
        }

        private async Task<bool> CatExistsByApiIdAsync(string apiId)
        {
            await InitAsync();
            return await _database!.Table<Cat>().Where(c => c.ApiId == apiId).CountAsync() > 0;
        }

        public async Task<int> SaveCatAsync(Cat cat)
        {
            await InitAsync();
            if (cat.LocalId != 0)
                return await _database!.UpdateAsync(cat);

            return await _database!.InsertAsync(cat);
        }

        // skips cats that exist already!!
        public async Task<int> SaveCatsAsync(IEnumerable<Cat> cats)
        {
            await InitAsync();
            int count = 0;
            foreach (var cat in cats)
            {
                bool alreadySaved = !string.IsNullOrEmpty(cat.ApiId) && await CatExistsByApiIdAsync(cat.ApiId);
                if (alreadySaved) continue;

                await _database!.InsertAsync(cat);
                count++;
            }
            return count;
        }

        public async Task<int> DeleteCatAsync(Cat cat)
        {
            await InitAsync();
            return await _database!.DeleteAsync(cat);
        }
    }
}