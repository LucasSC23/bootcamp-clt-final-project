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
public class ProductsController : ControllerBase
{
    private readonly IMediator _mediator;

    // Recibe MediatR mediante inyección de dependencias.
    public ProductsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    // GET: api/v1/products
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProductDto>>> GetAll(
        CancellationToken cancellationToken)
    {
        var products = await _mediator.Send(
            new GetProductsQuery(), cancellationToken);

        return Ok(products);
    }

    // GET: api/v1/products/{id}
    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ProductDto>> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var product = await _mediator.Send(
            new GetProductByIdQuery(id), cancellationToken);

        if (product is null)
            return NotFound();

        return Ok(product);
    }

    // POST: api/v1/products
    [HttpPost]
    public async Task<ActionResult<ProductDto>> Create(
        [FromBody] ProductRequest request,
        CancellationToken cancellationToken)
    {
        var command = new CreateProductCommand(
            request.Name,
            request.Description,
            request.Price!.Value,
            request.Stock!.Value);

        var product = await _mediator.Send(
            command, cancellationToken);

        return CreatedAtAction(
            nameof(GetById),
            new { id = product.Id },
            product);
    }

    // PUT: api/v1/products/{id}
    [HttpPut("{id:guid}")]
    public async Task<ActionResult<ProductDto>> Update(
        Guid id,
        [FromBody] ProductRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateProductCommand(
            id,
            request.Name,
            request.Description,
            request.Price!.Value,
            request.Stock!.Value);

        var product = await _mediator.Send(
            command, cancellationToken);

        if (product is null)
            return NotFound();

        return Ok(product);
    }

    // DELETE: api/v1/products/{id}
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        var deleted = await _mediator.Send(
            new DeleteProductCommand(id), cancellationToken);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}