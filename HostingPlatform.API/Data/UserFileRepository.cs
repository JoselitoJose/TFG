// HostingPlatform.API/Data/UserFileRepository.cs
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HostingPlatform.API.Models;
using Microsoft.EntityFrameworkCore;

namespace HostingPlatform.API.Data
{
    public class UserFileRepository
    {
        private readonly AppDbContext _context;

        public UserFileRepository(AppDbContext context)
        {
            _context = context;
        }

        // Método para crear un registro de archivo
        public async Task<UserFile> CreateAsync(UserFile file)
        {
            _context.UserFiles.Add(file);
            await _context.SaveChangesAsync();
            return file;
        }

        // Método para obtener archivos de un usuario, opcionalmente filtrados por hosting
        public async Task<List<UserFile>> GetFilesByUserAsync(int userId, int? hostingId = null)
        {
            var query = _context.UserFiles.AsQueryable().Where(f => f.UserId == userId);

            if (hostingId.HasValue)
            {
                query = query.Where(f => f.HostingId == hostingId.Value);
            }

            return await query.ToListAsync();
        }

        // Método para obtener un archivo por su ID
        public async Task<UserFile> GetByIdAsync(int id)
        {
            return await _context.UserFiles.FirstOrDefaultAsync(f => f.Id == id);
        }

        // Método para actualizar un archivo (por si se requiriera, ejemplo: actualizar nombre o metadata)
        public async Task<bool> UpdateAsync(UserFile updatedFile)
        {
            var existingFile = await _context.UserFiles.FirstOrDefaultAsync(f => f.Id == updatedFile.Id);
            if (existingFile == null)
            {
                return false;
            }

            existingFile.FileName = updatedFile.FileName;
            existingFile.FileKey = updatedFile.FileKey;
            existingFile.S3Url = updatedFile.S3Url;
            // Actualiza otros campos que sean necesarios
            await _context.SaveChangesAsync();
            return true;
        }

        // Método para eliminar un archivo de la base de datos
        public async Task<bool> DeleteAsync(int id)
        {
            var file = await _context.UserFiles.FindAsync(id);
            if (file == null)
            {
                return false;
            }
            _context.UserFiles.Remove(file);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
