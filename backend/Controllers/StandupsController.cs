using Microsoft.AspNetCore.Mvc;
using StandupBuddy.Models;
using StandupBuddy.Stores;

namespace StandupBuddy.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StandupsController : ControllerBase
{
    private readonly StandupStore _store;
    public StandupsController(StandupStore store) => _store = store;

    [HttpGet]
    public IActionResult GetAll() => Ok(_store.GetAll());

    [HttpGet("{id}")]
    public IActionResult Get(Guid id) => _store.Get(id) is { } e ? Ok(e) : NotFound();

    [HttpPost]
    public IActionResult Create(CreateEntryRequest req) {
        var e = new StandupEntry(Guid.NewGuid(), req.UserName, req.Yesterday, req.Today, req.Blockers, DateTime.UtcNow);
        _store.Add(e);
        return CreatedAtAction(nameof(Get), new { id = e.Id }, e);
    }

    [HttpPut("{id}")]
    public IActionResult Update(Guid id, UpdateEntryRequest req) {
        var existing = _store.Get(id);
        if (existing == null) return NotFound();
        var updated = existing with { Yesterday = req.Yesterday, Today = req.Today, Blockers = req.Blockers };
        _store.Update(updated);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(Guid id) {
        _store.Delete(id);
        return NoContent();
    }
}