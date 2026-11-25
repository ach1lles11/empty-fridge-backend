using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EmptyFridgeAPI.Models;

[Route("api/[controller]")]
[ApiController]
public class IngredientsController : ControllerBase
{
    private readonly IngredientContext _context;
    public IngredientsController(IngredientContext context)
    {
        _context = context;
    }

    // GET: api/Ingredient
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Ingredient>>> GetIngredient()
    {
        return await _context.Ingredient.ToListAsync();
    }

    // GET: api/Ingredient/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Ingredient>> GetIngredient(long id)
    {
        var ingredient = await _context.Ingredient.FindAsync(id);

        if (ingredient == null)
        {
            return NotFound();
        }

        return ingredient;
    }

    // PUT: api/Ingredient/5
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPut("{id}")]
    public async Task<IActionResult> PutIngredient(long? id, Ingredient ingredient)
    {
        if (id != ingredient.Id)
        {
            return BadRequest();
        }

        _context.Entry(ingredient).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!IngredientExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    // POST: api/Ingredient
    // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
    [HttpPost]
    public async Task<ActionResult<Ingredient>> PostIngredient(Ingredient ingredient)
    {
        _context.Ingredient.Add(ingredient);
        await _context.SaveChangesAsync();

        return CreatedAtAction("GetIngredient", new { id = ingredient.Id }, ingredient);
    }

    // DELETE: api/Ingredient/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteIngredient(long? id)
    {
        var ingredient = await _context.Ingredient.FindAsync(id);
        if (ingredient == null)
        {
            return NotFound();
        }

        _context.Ingredient.Remove(ingredient);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private bool IngredientExists(long? id)
    {
        return _context.Ingredient.Any(e => e.Id == id);
    }
}
