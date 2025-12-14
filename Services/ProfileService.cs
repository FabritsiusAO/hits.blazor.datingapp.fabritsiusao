using hits.blazor.datingapp.fabritsiusao.Models;
using Microsoft.EntityFrameworkCore;

namespace hits.blazor.datingapp.fabritsiusao.Services
{
    public class ProfileService
    {
        private readonly DatabaseService _databaseService;
        private readonly ILogger<ProfileService> _logger;

        public ProfileService(DatabaseService databaseService, ILogger<ProfileService> logger)
        {
            _databaseService = databaseService;
            _logger = logger;
        }

        public async Task<List<Profile>> GetProfilesAsync()
        {
            try
            {
                return await _databaseService.GetAllProfilesAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting profiles from database");
                return new List<Profile>();
            }
        }
        
        public async Task<List<Profile>> GetProfilesByFilterAsync(
            int? minAge, 
            int? maxAge, 
            string? gender, 
            string? interest, 
            string? city)
        {
            try
            {
                return await _databaseService.SearchProfilesAsync(minAge, maxAge, gender, interest, city);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error filtering profiles");
                return new List<Profile>();
            }
        }

        public async Task<Profile?> GetProfileAsync(Guid id)
        {
            try
            {
                return await _databaseService.GetProfileByIdAsync(id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting profile with id {id}");
                return null;
            }
        }
        
        public async Task<Profile> AddProfileAsync(Profile profile)
        {
            try
            {
                return await _databaseService.AddProfileAsync(profile);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding profile to database");
                throw;
            }
        }
        
        public async Task<List<Interest>> GetAvailableInterestsAsync()
        {
            try
            {
                return await _databaseService.GetAllInterestsAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting interests from database");
                return new List<Interest>();
            }
        }
    }
}