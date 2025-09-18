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
    public class MembersController : ControllerBase
    {
        private readonly LibraryDbContext _context;

        public MembersController(LibraryDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Member>>> GetAll()
        {
            return await _context.Members.ToListAsync();
        }

        [HttpGet("{id}")]

        public async Task<ActionResult<Member>> GetById(int id)
        {
            var member = await _context.Members.FindAsync(id);

            if(member == null)
            
                return NotFound();            

            return member;
        }

        [HttpPost]
        public async Task<ActionResult<MemberDto>> Create(CreateMemberDto dto)
        {
            var member = new Member
            {
                Name = dto.Name,
                Email = dto.Email,
                PhoneNumber = dto.PhoneNumber,
                IsActive = true
            };

            _context.Members.Add(member);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new {id = member.Id}, ToDto(member));
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var member = await _context.Members.FindAsync(id);
            if (member == null)
            {
                return NotFound();
            }

            _context.Members.Remove(member);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private static MemberDto ToDto(Member m) => new MemberDto
        {
            Id = m.Id,
            Name = m.Name,
            Email = m.Email,
            PhoneNumber = m.PhoneNumber,
            RegistrationDate = m.RegistrationDate,
            IsActive = m.IsActive
        };
    }
}
