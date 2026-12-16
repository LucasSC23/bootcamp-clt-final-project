using BootcampCLT.Application.Commands;
using BootcampCLT.Application.Queries;
using BootcampCLT.Application.DTOs;
using BootcampCLT.Requests;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BootcampCLT.Controllers;

// Controlador responsable de gestionar los productos.
[ApiController]
[Route("api/v1/products")]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
[ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status503ServiceUnavailable)]
public class ProductsController : ControllerBase
{
    private readonly ISender _mediator;

    // Recibe MediatR mediante inyeccion de dependencias.
    public ProductsController(ISender mediator)
    {
        _mediator = mediator;
    }

    // GET: api/v1/products
    // Obtiene todos los productos activos.
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ProductDto>),
        StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ProductDto>>> GetAll(
        [FromQuery] string? search,
        CancellationToken cancellationToken)
    {
        var products = await _mediator.Send(
            new GetProductsQuery(search), cancellationToken);

        return Ok(products);
    }

    // GET: api/v1/products/{id}
    // Obtiene un producto mediante su identificador.
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(ProductDto),
        StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails),
        StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductDto>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var product = await _mediator.Send(
            new GetProductByIdQuery(id), cancellationToken);

        // Verifica si el producto existe.
        if (product is null)
            return NotFound();

        return Ok(product);
    }

    // POST: api/v1/products
    // Registra un nuevo producto en el inventario.
    [HttpPost]
    [ProducesResponseType(typeof(ProductDto),
        StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ProductDto>> Create(
        [FromBody] ProductRequest request,
        CancellationToken cancellationToken)
    {
        // Construye el comando de creacion.
        var command = new CreateProductCommand(
            request.Name,
            request.Description,
            request.Price!.Value,
            request.Stock!.Value);

        // Ejecuta el caso de uso mediante MediatR.
        var product = await _mediator.Send(
            command, cancellationToken);

        // Devuelve el producto creado y su ubicacion.
        return CreatedAtAction(
            nameof(GetById),
            new { id = product.Id },
            product);
    }

    // PUT: api/v1/products/{id}
    // Actualiza la informacion de un producto existente.
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(ProductDto),
        StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails),
        StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ProductDto>> Update(
        Guid id,
        [FromBody] ProductRequest request,
        CancellationToken cancellationToken)
    {
        // Construye el comando de actualizacion.
        var command = new UpdateProductCommand(
            id,
            request.Name,
            request.Description,
            request.Price!.Value,
            request.Stock!.Value);

        var product = await _mediator.Send(
            command, cancellationToken);

        // Verifica si el producto existe.
        if (product is null)
            return NotFound();

        return Ok(product);
    }

    // PATCH: modifica únicamente los campos enviados.
    [HttpPatch("{id:guid}")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    public async Task<ActionResult<ProductDto>> Patch(Guid id, [FromBody] PatchProductRequest request,
        CancellationToken cancellationToken)
    {
        var product = await _mediator.Send(new PatchProductCommand(id, request.Name,
            request.Description, request.Price, request.Stock), cancellationToken);
        if (product is null) return NotFound();
        return Ok(product);
    }

    // DELETE: api/v1/products/{id}
    // Ejecuta la eliminacion logica de un producto.
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ProblemDetails),
        StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        var deleted = await _mediator.Send(
            new DeleteProductCommand(id),
            cancellationToken);

        // Verifica si el producto pudo eliminarse.
        if (!deleted)
            return NotFound();

        return NoContent();
    }
}
