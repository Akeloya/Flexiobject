using FlexiObject.Core.Transport;
using FlexiObject.Core.Transport.DataContracts;

using NLog;

using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Net;
using System.Net.Http.Headers;
using FlexiObject.Core.Exceptions;

namespace FlexiObject.API.Transport
{
    /// <summary>
    /// Клиентская реализация общения с сервером.
    /// Отправляем сообщение и засыпаем до наступления таймаута.
    /// В бэкграунде поток ловит сообщения от сервера. Если сообщение есть в куче - обновляет его и вызывает синхронизацию с заснувшим потоком,
    /// чтобы он забрал сообщение из кучи и отдал ответ.
    /// </summary>
    class Client : IDisposable
    {
        private readonly Guid _clientUid = Guid.NewGuid();
        private readonly ILogger _logger;
        private readonly HttpClient _httpClient;
        private readonly HttpClientHandler _handler;

        public Client()
        {
            _logger = LogManager.GetCurrentClassLogger();
            _handler = new HttpClientHandler();
            _httpClient = new HttpClient(_handler);
        }
        public void Authenticate(string token) => _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
        private static void EnsureSuccess(HttpResponseMessage result)
        {
            if (result.StatusCode is HttpStatusCode.Unauthorized or HttpStatusCode.Forbidden) throw new UnauthorizedException();
            result.EnsureSuccessStatusCode();
        }
        public async Task Open(string hostName, int port)
        {
            _httpClient.BaseAddress = new Uri($"http://{hostName}:{port}");
            if (_httpClient.BaseAddress.IsLoopback) _handler.UseProxy = false;
            _httpClient.Timeout = TimeSpan.FromSeconds(60);
            _logger.Trace($"Creating client to {hostName}:{port}");

            var result = await GetDataAsync<PingDataContract>("/ping", new CancellationTokenSource(TimeSpan.FromSeconds(60)).Token);
            _logger.Info($"Server info. Version: {result.Version}, Time: {result.DateTime}, Info: {result.ServerInfo}");
        }
        public async Task<T> GetDataAsync<T>(string requestUri, CancellationToken token)
        {
            using var result = await _httpClient.GetAsync(requestUri, token).ConfigureAwait(false);
            EnsureSuccess(result);
            return await result.Content.ReadFromJsonAsync<T>();
        }

        public async Task<T> PostDataAsync<T>(string requestUri, object data, CancellationToken token)
        {
            // EmbedIO's managed listener requires a known Content-Length for these JSON requests.
            using var jsonContent = new StringContent(System.Text.Json.JsonSerializer.Serialize(data), System.Text.Encoding.UTF8, "application/json");
            using var result = await _httpClient.PostAsync(requestUri, jsonContent, token).ConfigureAwait(false);
            EnsureSuccess(result);
            return await result.Content.ReadFromJsonAsync<T>();
        }

        public async Task<T> DeleteDataAsync<T>(string requestUri, CancellationToken token)
        {
            var result = await _httpClient.DeleteAsync(requestUri, token);
            result.EnsureSuccessStatusCode();
            return await result.Content.ReadFromJsonAsync<T>();
        }

        public void Dispose()
        {
            _httpClient.Dispose();
        }
    }
}
