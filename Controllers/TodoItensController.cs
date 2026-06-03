using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.Models;

[Route("api/[controller]")]
[ApiController]
public class TodoItensController : ControllerBase
{
    private readonly AppDbContext _context;

    public TodoItensController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TodoItem>>> GetTodos()
    {
        return await _context.Todos.ToListAsync();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TodoItem>> GetTodoItem(int id)
    {
        var item = await _context.Todos.FindAsync(id);

        if (item == null)
            return NotFound();

        return item;
    }

    [HttpPost]
    public async Task<ActionResult<TodoItem>> PostTodoItem(TodoItem todoitem)
    {
        _context.Todos.Add(todoitem);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetTodoItem),
            new { id = todoitem.Id },
            todoitem
        );
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> PutTodoItem(int id, TodoItem todoitem)
    {
        if (id != todoitem.Id)
            return BadRequest();

        _context.Entry(todoitem).State = EntityState.Modified;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTodoItem(int id)
    {
        var item = await _context.Todos.FindAsync(id);

        if (item == null)
            return NotFound();

        _context.Todos.Remove(item);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}


























//using TodoApi.Data;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;

//namespace TodoApi.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class TodoItens : Controller
//    {

//        private readonly AppDbContext _context;

//        public TodoItensController(AppDbContext context)
//        {
//            _context = context;

//        }

//        [HttpGet]
//        public async Task<IActionResult> CriarItem()
//        {
//            var todoitens = await _context.TodoItens.ToListAsync();
//            return Ok(todoitens);
//        }

//        [HttpGet("{id}")]

//        public async Task<ActionResult<TodoItem>> CriarItemId(int id)
//        {
//            var todoitem = await _context.TodoItens.FindAsync(id);
//            if (todoitem == null) return NotFound();
//            return todoitem;
//        }

//        [HttpPut("{id}")]

//        public async Task<ActionResult> PutTodoItem(int id, TodoItem todoitem)
//        {
//            if (id != todoitem.Id)
//            {
//                return BadRequest();
//            }
//            if (!ModelState.IsValid)
//            {
//                return BadRequest(ModelState);
//            }


//            await _context.SaveChangesAsync();
//            return NoContent();
//        }


//        [HttpDelete("{id}")]
//        public async Task<ActionResult> DeleteTodoItem(int id)
//        {
//            var todoitem = await _context.TodoItens.FindAsync(id);
//            if (todoitem== null)
//            {
//                return NotFound();
//            }
//            _context.TodoItens.Remove(todoitem);
//            await _context.SaveChangesAsync();
//            return NoContent();
//        }

//    }
//}
