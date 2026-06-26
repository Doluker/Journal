using JournalWPF.Data.Interfaces;
using JournalWPF.ViewModels.Auth;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;

namespace JournalWPF.ViewModels.Handlers
{
    public class JwtRefreshHandler : DelegatingHandler
    {
        private readonly IUserSession _userSession;
        private readonly INavigationService _navService;
        private readonly IServiceProvider _serviceProvider;

        public JwtRefreshHandler(IUserSession userSession, INavigationService navService, IServiceProvider serviceProvider)
        {
            _userSession = userSession;
            _navService = navService;
            _serviceProvider = serviceProvider;
        }

        // Перехват всех исходящих HTTP-запросов для внедрения Bearer токена и обработки ошибок 401 Unauthorized
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            try
            {
                // Пропускаем запрос без модификации заголовков, если это сам эндпоинт обновления токенов
                if (request.RequestUri.AbsolutePath.Contains("refresh", StringComparison.OrdinalIgnoreCase))
                {
                    return await base.SendAsync(request, cancellationToken);
                }

                if (!string.IsNullOrEmpty(_userSession.Token))
                {
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _userSession.Token);
                }

                var response = await base.SendAsync(request, cancellationToken);

                // Если сервер вернул 401, пробуем обновить Access Token по Refresh Token и повторить исходный запрос
                if (response.StatusCode == HttpStatusCode.Unauthorized && !string.IsNullOrEmpty(_userSession.RefreshToken))
                {
                    bool isRefreshed = await TryRefreshTokenAsync();

                    if (isRefreshed)
                    {
                        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", _userSession.Token);
                        return await base.SendAsync(request, cancellationToken);
                    }
                    else
                    {
                        _userSession.Clear();
                        _navService.NavigateTo<LoginViewModel>();
                        return response;
                    }
                }

                return response;
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка в JwtRefreshHandler: {ex.Message}", ex);
            }
        }

        // Асинхронный запрос к API для получения новой пары токенов (использует Service Locator для обхода круговой зависимости)
        private async Task<bool> TryRefreshTokenAsync()
        {
            try
            {
                var authService = _serviceProvider.GetRequiredService<IAuthService>();
                var newTokens = await authService.RefreshSessionAsync(_userSession.Token, _userSession.RefreshToken);

                if (newTokens != null)
                {
                    _userSession.Token = newTokens.AccessToken;
                    _userSession.RefreshToken = newTokens.RefreshToken;
                    return true;
                }
            }
            catch
            {
                // Подавление ошибок сети или невалидного токена для корректного выброса пользователя на форму входа
            }
            return false;
        }
    }
}