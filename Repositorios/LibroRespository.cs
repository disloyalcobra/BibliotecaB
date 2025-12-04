using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BibliotecaB.Models;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaB.Repositorios
{
    public class LibroRespository
    {
        private readonly DataContext _context;

        public LibroRespository(DataContext context)
        {
            _context = context;
            // Opcional: Asegurarse de que la DB existe y aplicar migraciones si usas EF Core
            _context.Database.EnsureCreated();
        }

        // Comentario: Agrega un nuevo libro a la base de datos y guarda los cambios.
        public async Task AddAsync(Libro libro)
        {
            await _context.Libros.AddAsync(libro);
            await _context.SaveChangesAsync();

        }

        // Comentario: Obtiene todos los libros de la base de datos.
        public async Task<List<Libro>> GetAllAsync()
        {
            return await _context.Libros.ToListAsync();
        }

        // Comentario: Obtiene un libro específico por su ID.
        public async Task<Libro> GetByIdAsync(int id)
        {
            return await _context.Libros.FindAsync(id);
        }

        // Comentario: Actualiza los datos de un libro existente en la base de datos.
        public async Task UpdateAsync(Libro libro)
        {
            _context.Libros.Update(libro);
            await _context.SaveChangesAsync();
        }

        // Comentario: Elimina un libro de la base de datos.
        public async Task DeleteAsync(Libro libro)
        {
            _context.Libros.Remove(libro);
            await _context.SaveChangesAsync();
        }
    }
}
