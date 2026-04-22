using Microsoft.EntityFrameworkCore;
using MvcComicsDocker.Data;
using MvcComicsDocker.Models;

namespace MvcComicsDocker.Repositories
{
    public class RepositoryComics
    {
        private ComicsContext context;
        public RepositoryComics(ComicsContext context)
        {
            this.context = context;
        }

        public async Task<List<Comic>> GetComicsAsync()
        {
            return await this.context.Comics.ToListAsync();
        }

        public async Task<Comic> FindComicAsync(int id)
        {
            return await this.context.Comics.FirstOrDefaultAsync(x => x.IdComic == id);
        }
        private async Task<int> GetMaxIdComicAsync()
        {
            return await this.context.Comics.MaxAsync(x => x.IdComic) + 1;
        }

        public async Task CreateComic(string nombre, string imagen)
        {
            Comic comic = new Comic
            {
                IdComic = await this.GetMaxIdComicAsync(),
                Nombre = nombre,
                Imagen = imagen
            };
            await this.context.Comics.AddAsync(comic);
            await this.context.SaveChangesAsync();
        }

    }
}
