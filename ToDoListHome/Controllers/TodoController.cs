using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ToDoListHome.Data;
using ToDoListHome.Models;

namespace ToDoListHome.Controllers;

public class TodoController : Controller
{
    private readonly AppDbContext _db;

    public TodoController(AppDbContext db) => _db = db;

    public async Task<IActionResult> Index(string? status, string? search)
    {
        var query = _db.TodoItems.AsQueryable();

        if (!string.IsNullOrEmpty(search))
            query = query.Where(t => t.Task.Contains(search) || (t.Dependencies != null && t.Dependencies.Contains(search)));

        if (!string.IsNullOrEmpty(status) && Enum.TryParse<TodoStatus>(status, out var statusEnum))
            query = query.Where(t => t.Status == statusEnum);

        ViewBag.CurrentStatus = status;
        ViewBag.CurrentSearch = search;
        ViewBag.Counts = new
        {
            All = await _db.TodoItems.CountAsync(),
            Open = await _db.TodoItems.CountAsync(t => t.Status == TodoStatus.Open),
            InProgress = await _db.TodoItems.CountAsync(t => t.Status == TodoStatus.InProgress),
            Closed = await _db.TodoItems.CountAsync(t => t.Status == TodoStatus.Closed)
        };

        return View(await query.OrderByDescending(t => t.CreatedAt).ToListAsync());
    }

    public IActionResult Create() => View(new TodoItem());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(TodoItem item)
    {
        if (!ModelState.IsValid) return View(item);
        item.CreatedAt = DateTime.UtcNow;
        item.StatusUpdatedAt = DateTime.UtcNow;
        _db.TodoItems.Add(item);
        await _db.SaveChangesAsync();
        TempData["Success"] = "Task created successfully.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var item = await _db.TodoItems.FindAsync(id);
        if (item == null) return NotFound();
        return View(item);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, TodoItem updated)
    {
        if (id != updated.Id) return BadRequest();
        if (!ModelState.IsValid) return View(updated);

        var item = await _db.TodoItems.FindAsync(id);
        if (item == null) return NotFound();

        bool statusChanged = item.Status != updated.Status;
        item.Task = updated.Task;
        item.Dependencies = updated.Dependencies;
        item.Status = updated.Status;
        if (statusChanged) item.StatusUpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        TempData["Success"] = "Task updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateStatus(int id, TodoStatus status)
    {
        var item = await _db.TodoItems.FindAsync(id);
        if (item == null) return NotFound();

        if (item.Status != status)
        {
            item.Status = status;
            item.StatusUpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.TodoItems.FindAsync(id);
        if (item != null)
        {
            _db.TodoItems.Remove(item);
            await _db.SaveChangesAsync();
            TempData["Success"] = "Task deleted.";
        }
        return RedirectToAction(nameof(Index));
    }
}
