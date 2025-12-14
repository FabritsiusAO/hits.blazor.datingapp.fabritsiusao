using hits.blazor.datingapp.fabritsiusao.Data;
using hits.blazor.datingapp.fabritsiusao.Models;
using Microsoft.EntityFrameworkCore;

namespace hits.blazor.datingapp.fabritsiusao.Services
{
    public class DatabaseService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<DatabaseService> _logger;

        public DatabaseService(ApplicationDbContext context, ILogger<DatabaseService> logger)
        {
            _context = context;
            _logger = logger;
            InitializeDatabase();
        }

        private void InitializeDatabase()
        {
            try
            {
                // Создаем базу данных, если ее нет
                _context.Database.EnsureCreated();
                
                // Добавляем начальные интересы, если их нет
                if (!_context.Interests.Any())
                {
                    var defaultInterests = new List<Interest>
                    {
                        new Interest { Name = "Музыка", Category = "Развлечения" },
                        new Interest { Name = "Кино", Category = "Развлечения" },
                        new Interest { Name = "Спорт", Category = "Активный отдых" },
                        new Interest { Name = "Путешествия", Category = "Активный отдых" },
                        new Interest { Name = "Книги", Category = "Образование" },
                        new Interest { Name = "Программирование", Category = "Образование" },
                        new Interest { Name = "Кулинария", Category = "Хобби" },
                        new Interest { Name = "Фотография", Category = "Хобби" }
                    };
                    
                    _context.Interests.AddRange(defaultInterests);
                    _context.SaveChanges();
                    _logger.LogInformation("Default interests added to database");
                }
                
                _logger.LogInformation("Database initialized successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error initializing database");
            }
        }

        public async Task<List<Profile>> GetAllProfilesAsync()
        {
            return await _context.Profiles
                .Include(p => p.Interests)
                .Where(p => p.IsActive)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<Profile?> GetProfileByIdAsync(Guid id)
        {
            return await _context.Profiles
                .Include(p => p.Interests)
                .FirstOrDefaultAsync(p => p.Id == id && p.IsActive);
        }

        public async Task<Profile> AddProfileAsync(Profile profile)
        {
            _context.Profiles.Add(profile);
            await _context.SaveChangesAsync();
            return profile;
        }

        public async Task UpdateProfileAsync(Profile profile)
        {
            _context.Profiles.Update(profile);
            await _context.SaveChangesAsync();
        }

        public async Task<List<Interest>> GetAllInterestsAsync()
        {
            return await _context.Interests
                .OrderBy(i => i.Category)
                .ThenBy(i => i.Name)
                .ToListAsync();
        }

        // Методы для сообщений
        public async Task<Message> AddMessageAsync(Message message)
        {
            _context.Messages.Add(message);
            await _context.SaveChangesAsync();
            return message;
        }

        public async Task<List<Message>> GetMessagesBetweenUsersAsync(Guid user1Id, Guid user2Id)
        {
            return await _context.Messages
                .Where(m => (m.SenderId == user1Id && m.ReceiverId == user2Id) ||
                           (m.SenderId == user2Id && m.ReceiverId == user1Id))
                .OrderBy(m => m.SentAt)
                .ToListAsync();
        }

        public async Task<List<Message>> GetUnreadMessagesAsync(Guid userId)
        {
            return await _context.Messages
                .Where(m => m.ReceiverId == userId && !m.IsRead)
                .OrderByDescending(m => m.SentAt)
                .ToListAsync();
        }

        public async Task MarkMessagesAsReadAsync(Guid userId, Guid partnerId)
        {
            var messages = await _context.Messages
                .Where(m => m.ReceiverId == userId && m.SenderId == partnerId && !m.IsRead)
                .ToListAsync();
            
            foreach (var message in messages)
            {
                message.IsRead = true;
            }
            
            await _context.SaveChangesAsync();
        }

        public async Task<List<Guid>> GetConversationPartnersAsync(Guid userId)
        {
            return await _context.Messages
                .Where(m => m.SenderId == userId || m.ReceiverId == userId)
                .Select(m => m.SenderId == userId ? m.ReceiverId : m.SenderId)
                .Distinct()
                .ToListAsync();
        }

        public async Task<int> GetUnreadCountAsync(Guid userId)
        {
            return await _context.Messages
                .CountAsync(m => m.ReceiverId == userId && !m.IsRead);
        }

        public async Task<List<Profile>> SearchProfilesAsync(
            int? minAge = null,
            int? maxAge = null,
            string? gender = null,
            string? interest = null,
            string? city = null)
        {
            var query = _context.Profiles
                .Include(p => p.Interests)
                .Where(p => p.IsActive)
                .AsQueryable();

            if (minAge.HasValue)
                query = query.Where(p => p.Age >= minAge.Value);
            
            if (maxAge.HasValue)
                query = query.Where(p => p.Age <= maxAge.Value);
            
            if (!string.IsNullOrEmpty(gender))
                query = query.Where(p => p.Gender == gender);
            
            if (!string.IsNullOrEmpty(city))
                query = query.Where(p => p.City.Contains(city));
            
            if (!string.IsNullOrEmpty(interest))
                query = query.Where(p => p.Interests.Any(i => i.Name.Contains(interest)));

            return await query
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }
    }
}