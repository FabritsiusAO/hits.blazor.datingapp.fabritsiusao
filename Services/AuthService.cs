using hits.blazor.datingapp.fabritsiusao.Models;
using Microsoft.AspNetCore.Components;

namespace hits.blazor.datingapp.fabritsiusao.Services
{
    public class AuthService
    {
        private Profile? _currentUser;
        private readonly List<Profile> _usersCache = new();
        public event Action? OnUserChanged;

        private IServiceProvider? _serviceProvider;

        public AuthService(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public Profile? CurrentUser
        {
            get => _currentUser;
            private set
            {
                _currentUser = value;
                // Убираем прямой вызов StateHasChanged
                OnUserChanged?.Invoke();
            }
        }

        public bool IsAuthenticated => CurrentUser != null;

        public void SetCurrentUser(Profile user)
        {
            CurrentUser = user;
        }

        public void Logout()
        {
            CurrentUser = null;
        }

        public void AddUserToCache(Profile user)
        {
            if (!_usersCache.Any(u => u.Id == user.Id))
            {
                _usersCache.Add(user);
            }
        }

        public List<Profile> GetCachedUsers() => _usersCache;
    }
}