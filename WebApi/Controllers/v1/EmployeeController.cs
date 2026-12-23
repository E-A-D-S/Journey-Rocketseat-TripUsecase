using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApi.Application.Mapping;
using WebApi.Application.ViewModel;
using WebApi.Domain.DTOs;
using WebApi.Domain.Model.EmployeeAggregate;


namespace WebApi.Controllers.v1
{
    /// <summary>
    /// Controlador para lidar com operações relacionadas a funcionários.
    /// </summary>
    [ApiController]
    [Route("api/v{version:apiVersion}/employee")]
    [ApiVersion("1.0")]
    public class EmployeeController : ControllerBase
    {
        private readonly IEmployeeRepository _employeeRepository;
        private readonly ILogger<EmployeeController> _logger;

        /// <summary>
        /// Inicializa uma nova instância de <see cref="EmployeeController"/>.
        /// </summary>
        /// <param name="employeeRepository">O repositório de funcionários.</param>
        /// <param name="logger">O logger.</param>
        public EmployeeController(IEmployeeRepository employeeRepository, ILogger<EmployeeController> logger)
        {
            _employeeRepository = employeeRepository ?? throw new ArgumentNullException(nameof(employeeRepository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Adiciona um novo funcionário.
        /// </summary>
        /// <param name="employeeView">Os dados do funcionário a serem adicionados.</param>
        /// <returns>O resultado da operação.</returns>
        [Authorize]
        [HttpPost]
        public IActionResult Add([FromForm] EmployeeViewModel employeeView)
        {

            // Do nome enviado só se aproveita a extensão: o arquivo é gravado com nome gerado aqui.
            var extension = Path.GetExtension(Path.GetFileName(employeeView.Photo.FileName)).ToLowerInvariant();
            if (extension is not (".png" or ".jpg" or ".jpeg"))
                return BadRequest("Envie uma imagem .png ou .jpg.");

            Directory.CreateDirectory("Storage");
            var filePath = Path.Combine("Storage", $"{Guid.NewGuid():N}{extension}");

            using Stream fileStream = new FileStream(filePath, FileMode.CreateNew);
            employeeView.Photo.CopyTo(fileStream);

            var employee = new Employee(employeeView.Name, employeeView.Age, filePath);

            _employeeRepository.Add(employee);

            return Ok();
        }

        /// <summary>
        /// Faz o download da foto de um funcionário.
        /// </summary>
        /// <param name="id">O ID do funcionário.</param>
        /// <returns>O arquivo de imagem do funcionário.</returns>
        [Authorize]
        [HttpPost]
        [Route("{id}/download")]
        public IActionResult DownloadPhoto(int id)
        {
            var employee = _employeeRepository.Get(id);

            if (employee?.photo is null || !System.IO.File.Exists(employee.photo))
                return NotFound();

            var dataBytes = System.IO.File.ReadAllBytes(employee.photo);
            var contentType = employee.photo.EndsWith(".png") ? "image/png" : "image/jpeg";

            return File(dataBytes, contentType);
        }

        /// <summary>
        /// Obtém uma página de funcionários.
        /// </summary>
        /// <param name="pageNumber">O número da página.</param>
        /// <param name="pageQuantity">A quantidade de funcionários por página.</param>
        /// <returns>A página de funcionários.</returns>
        [HttpGet]
        public IActionResult Get(int pageNumber, int pageQuantity)
        {
            _logger.Log(LogLevel.Error, "Teve um Erro");

            var employess = _employeeRepository.Get(pageNumber, pageQuantity);

            _logger.LogInformation("Teste");

            return Ok(employess);
        }
        /// <summary>
        /// Busca um funcionário pelo ID.
        /// </summary>
        /// <param name="id">O ID do funcionário.</param>
        /// <returns>O funcionário encontrado.</returns>
        [HttpGet]
        [Route("{id}")]
        public IActionResult Search(int id)
        {
            var employess = _employeeRepository.Get(id);

            if (employess is null)
                return NotFound();

            return Ok(employess.ToDTO());
        }
    }
}