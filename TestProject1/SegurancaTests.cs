using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using WebApi.Infraestrutura;

namespace WebApi.Tests
{
    [TestFixture]
    public class SegurancaTests
    {
        private string _folder = null!;
        private string _previousFolder = null!;
        private WebApplicationFactory<Program> _factory = null!;
        private const string User = "teste";
        private const string Password = "senha-somente-de-teste";

        [OneTimeSetUp]
        public void Start()
        {
            _previousFolder = Directory.GetCurrentDirectory();
            _folder = Directory.CreateTempSubdirectory("journey-").FullName;
            Directory.SetCurrentDirectory(_folder);
            Environment.SetEnvironmentVariable("ASPNETCORE_TEST_CONTENTROOT_WEBAPI", _folder);
            Environment.SetEnvironmentVariable("Auth__Username", User);
            Environment.SetEnvironmentVariable("Auth__Password", Password);
            Environment.SetEnvironmentVariable("ConnectionStrings__DefaultConnection", $"Data Source={_folder}/teste.db");
            _factory = new WebApplicationFactory<Program>();
            using var scope = _factory.Services.CreateScope();
            scope.ServiceProvider.GetRequiredService<ConnectionContext>().Database.Migrate();
        }

        [OneTimeTearDown]
        public void Stop()
        {
            _factory.Dispose();
            Directory.SetCurrentDirectory(_previousFolder);
        }

        private HttpClient Client() => _factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost")
        });

        private async Task<HttpClient> LoggedClient()
        {
            var client = Client();
            var response = await client.PostAsync($"/api/v1/auth?username={User}&password={Password}", null);
            response.EnsureSuccessStatusCode();
            var token = (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("token").GetString();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            return client;
        }

        [TestCase("v1")]
        [TestCase("v2")]
        public async Task SemLogin_NaoCriaNemAlteraNemApaga(string version)
        {
            var client = Client();
            var body = new { name = "Pessoa", age = 30 };

            Assert.That((await client.PostAsJsonAsync($"/api/{version}/person", body)).StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
            Assert.That((await client.PutAsJsonAsync($"/api/{version}/person/1", body)).StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
            Assert.That((await client.DeleteAsync($"/api/{version}/person/1")).StatusCode, Is.EqualTo(HttpStatusCode.Unauthorized));
        }

        [Test]
        public async Task SenhaErrada_NaoRecebeToken()
        {
            var response = await Client().PostAsync($"/api/v1/auth?username={User}&password=errada", null);

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }

        [Test]
        public async Task ComLogin_CriaAlteraEApaga()
        {
            var client = await LoggedClient();
            var body = new { name = "Pessoa", age = 30 };

            Assert.That((await client.PostAsJsonAsync("/api/v1/person", body)).StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That((await client.PutAsJsonAsync("/api/v1/person/1", body)).StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That((await client.DeleteAsync("/api/v1/person/1")).StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        private static MultipartFormDataContent Upload(string fileName) => new()
        {
            { new StringContent("Pessoa"), "Name" },
            { new StringContent("30"), "Age" },
            { new ByteArrayContent(new byte[] { 1, 2, 3 }), "Photo", fileName }
        };

        [Test]
        public async Task Upload_GravaSoNaPastaStorageComNomeNovo()
        {
            var client = await LoggedClient();

            var response = await client.PostAsync("/api/v1/employee", Upload("../../fora.png"));

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK));
            var files = Directory.GetFiles(_folder, "*.png", SearchOption.AllDirectories);
            Assert.That(files, Has.Length.EqualTo(1));
            Assert.That(Path.GetDirectoryName(files[0]), Is.EqualTo(Path.Combine(_folder, "Storage")));
            Assert.That(Path.GetFileName(files[0]), Is.Not.EqualTo("fora.png"));
            Assert.That(File.Exists(Path.Combine(Path.GetDirectoryName(_folder)!, "fora.png")), Is.False);
            Assert.That((await client.GetAsync("/api/v1/employee/1")).StatusCode, Is.EqualTo(HttpStatusCode.OK));
            Assert.That((await client.PostAsync("/api/v1/employee/1/download", null)).StatusCode, Is.EqualTo(HttpStatusCode.OK));
        }

        [Test]
        public async Task Upload_RecusaOutraExtensao()
        {
            var client = await LoggedClient();

            var response = await client.PostAsync("/api/v1/employee", Upload("pagina.html"));

            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.BadRequest));
        }
    }
}
