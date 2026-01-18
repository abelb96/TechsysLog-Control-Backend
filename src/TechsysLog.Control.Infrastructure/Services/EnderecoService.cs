using System.Text.Json;
using TechsysLog.Control.Application.Interfaces.Services;

namespace TechsysLog.Control.Infrastructure.Services;

public class EnderecoService(HttpClient httpClient) : IEnderecoService
{
    private readonly HttpClient _httpClient = httpClient;
    private const string URLVIACEP = "https://viacep.com.br/ws/";
    public async Task<Endereco?> ObterEnderecoAsync(string cep)
    {
        try
        {
            var cepSomenteDigitos = new string(cep.Where(char.IsDigit).ToArray());

            if (cepSomenteDigitos.Length != 8)
                return null;

            var response = await _httpClient.GetAsync($"{URLVIACEP}{cepSomenteDigitos}/json/");

            if (!response.IsSuccessStatusCode)
                return null;

            var content = await response.Content.ReadAsStringAsync();
            var viaCepResponse = JsonSerializer.Deserialize<ViaCepResponse>(content, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (viaCepResponse == null || viaCepResponse.Erro)
                return null;

            return new Endereco(
                cep: viaCepResponse.Cep.Replace("-", ""),
                rua: viaCepResponse.Logradouro,
                numero: "",
                bairro: viaCepResponse.Bairro,
                cidade: viaCepResponse.Localidade,
                estado: viaCepResponse.Uf
            );
        }
        catch
        {
            return null;
        }
    }

    private class ViaCepResponse
    {
        public string Cep { get; set; } = string.Empty;
        public string Logradouro { get; set; } = string.Empty;
        public string Complemento { get; set; } = string.Empty;
        public string Bairro { get; set; } = string.Empty;
        public string Localidade { get; set; } = string.Empty;
        public string Uf { get; set; } = string.Empty;
        public bool Erro { get; set; }
    }
}
