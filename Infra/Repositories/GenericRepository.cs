using Microsoft.EntityFrameworkCore;
using StartMyNewApp.Domain.Interface;
using DATA.Context;
using System.Reflection;

namespace StartMyNewApp.Infra.Repositories
{
    public class EntityNotFoundException : Exception
    {
        public EntityNotFoundException(string message) : base(message) { }
    }

    // Interface for soft deletable entities
    public interface ISoftDeletable
    {
        bool IsDeleted { get; set; }
    }

    // Generic repository implementation
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly AppDbContext _context;

        public GenericRepository(AppDbContext context)
        {
            _context = context;
        }

        // Fetch a list of entities, ignoring deleted ones if soft deletable
        public async Task<IEnumerable<T>> GetListAsync()
        {
            IQueryable<T> query = _context.Set<T>();

            // Filter out soft-deleted entities
            if (typeof(ISoftDeletable).IsAssignableFrom(typeof(T)))
            {
                query = query.Where(e => EF.Property<bool>(e, nameof(ISoftDeletable.IsDeleted)) == false);
            }

            return await query.ToListAsync();
        }

        // Fetch a single entity by ID, returning null if not found or deleted
        public async Task<T?> GetAsync(int id)
        {
            var entity = await _context.Set<T>().FindAsync(id);

            // Handle soft-deleted entities
            if (entity == null || (entity is ISoftDeletable deletableEntity && deletableEntity.IsDeleted))
            {
                return null;
            }

            return entity;
        }

        // Add a new entity and return its ID
        public async Task<int> AddAsync(T entity)
        {
            await _context.Set<T>().AddAsync(entity);
            await _context.SaveChangesAsync();

            // Retrieve the ID property dynamically
            var idProperty = GetIdProperty();
            if (idProperty == null)
            {
                throw new InvalidOperationException($"Entity type {typeof(T).Name} does not have a valid ID property.");
            }

            return (int)idProperty.GetValue(entity)!;
        }

        // Update an existing entity
        public async Task UpdateAsync(T entity)
        {
            _context.Set<T>().Update(entity);
            await _context.SaveChangesAsync();
        }

        // Delete an entity (soft delete if applicable)
        public async Task DeleteAsync(T entity)
        {
            if (entity is ISoftDeletable deletableEntity)
            {
                deletableEntity.IsDeleted = true;
                _context.Set<T>().Update(entity);
            }
            else
            {
                _context.Set<T>().Remove(entity);
            }

            await _context.SaveChangesAsync();
        }

        // Check if an entity exists and is not soft deleted
        public async Task<bool> ExistsAsync(int id)
        {
            var entity = await _context.Set<T>().FindAsync(id);
            return entity != null && (!(entity is ISoftDeletable deletableEntity) || !deletableEntity.IsDeleted);
        }

        // Helper method to retrieve the ID property of the entity
        private PropertyInfo? GetIdProperty()
        {
            // Look for common ID property names
            return typeof(T).GetProperty("Id") ?? typeof(T).GetProperty("IdUser");
        }
    }
}


