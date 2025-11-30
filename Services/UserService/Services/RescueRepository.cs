using Microsoft.EntityFrameworkCore;
using UserService.Context;
using UserService.Models;

namespace UserService.Services;

public interface IRescueRepository
{
   Task<List<Rescue>> GetAll(Guid userId);
   Task<List<Rescue>> GetRescue(Guid userId);
   Task<List<Rescue>> GetVictim(Guid userId);
}
public class RescueRepository : IRescueRepository
{
   private readonly UserContext _context;

   public RescueRepository(UserContext context)
   {
      _context = context;
   }

   public async Task<List<Rescue>> GetAll(Guid userId)
   {
      return await _context.Rescues
         .Where(s=>s.RescueUserId == userId || s.VictimUserId == userId)
         .OrderByDescending(s => s.CreatedAt)
         .ToListAsync();
   }

   public async Task<List<Rescue>> GetRescue(Guid userId)
   {
      return await _context.Rescues
         .Where(s=>s.RescueUserId == userId)
         .OrderByDescending(s => s.CreatedAt)
         .ToListAsync();
   }

   public async Task<List<Rescue>> GetVictim(Guid userId)
   {
      return await _context.Rescues
         .Where(s=>s.VictimUserId == userId)
         .OrderByDescending(s => s.CreatedAt)
         .ToListAsync();
   }
}