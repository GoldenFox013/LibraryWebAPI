using KonyvtarRendszer.Data;
using KonyvtarRendszer.DTOs;
using KonyvtarRendszer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KonyvtarRendszer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BorrowingsController : ControllerBase
    {
        private readonly LibraryDbContext _context;

        public BorrowingsController(LibraryDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<BorrowingDto>>> GetAll()
        {
            var borrowings = await _context.Borrowings
                .Include(b => b.Book)
                .Include(b => b.Member)
                .ToListAsync();

            return borrowings.Select(b => ToDto(b)).ToList();
        }

        [HttpPost]
        public async Task<ActionResult<BorrowingDto>> Create(int bookId, int memberId, DateTime dueDate)
        {
            var book = await _context.Books.FindAsync(bookId);
            var member = await _context.Members.FindAsync(memberId);

            if (book == null || member == null) return BadRequest("Invalid book or member ID.");
            if (!book.IsAvailable) return BadRequest("Book is not available.");

            var borrowing = new Borrowing
            {
                BookId = bookId,
                MemberId = memberId,
                BorrowDate = DateTime.UtcNow,
                DueDate = dueDate
            };

            book.IsAvailable = false;

            _context.Borrowings.Add(borrowing);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetAll), new { id = borrowing.Id }, ToDto(borrowing));
        }

        [HttpPut("{id:int}/return")]

        public async Task<IActionResult> ReturnBook(int id)
        {
            var borrowing = await _context.Borrowings
                .Include(b => b.Book)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (borrowing == null) return NotFound();
            if (borrowing.ReturnDate != null) return BadRequest("Book already returned.");

            borrowing.ReturnDate = DateTime.UtcNow;
            borrowing.Book.IsAvailable = true;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        private static BorrowingDto ToDto(Borrowing b) => new BorrowingDto
        {
            Id = b.Id,
            BookTitle = b.Book?.Title,
            MemberName = b.Member?.Name,
            BorrowDate = b.BorrowDate,
            ReturnDate = b.ReturnDate,
            DueDate = b.DueDate
        };

    }
}
