using Microsoft.EntityFrameworkCore;
using UserService.Context;
using UserService.Contracts;
using UserService.Models;
using UserService.Utils;

namespace UserService.Services;

public interface IRescueRepository
{
   Task<TypeUser> GetUserType(Guid UserId);
   Task<List<Rescue>> GetAll(Guid userId);
   Task<List<Rescue>> GetRescue(Guid userId);
   Task<List<Rescue>> GetVictim(Guid userId);
   Task<List<RecentUser>> GetRecentUser(Guid userId, double radius, string type, int page = 1, int pageSize = 20);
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
         .Where(s => s.RescueUserId == userId || s.VictimUserId == userId)
         .OrderByDescending(s => s.CreatedAt)
         .ToListAsync();
   }

   public async Task<List<RecentUser>> GetRecentUser(Guid userId, double radius, string type, int page, int pageSize)
   {
      var selected = await _context.RecueUserOnMaps
      .FirstAsync(x => x.UserId == userId);

      int offset = (page - 1) * pageSize;
      int limit = pageSize;

      var result = await _context.RecueUserOnMaps
         .FromSqlInterpolated($@"
            WITH cte AS (
               SELECT r.*,
                  (6371 * acos(
                     LEAST(1, GREATEST(-1,
                        cos(radians({selected.Latitude}))
                        * cos(radians(r.""Latitude""))
                        * cos(radians(r.""Longitude"") - radians({selected.Longitude}))
                        + sin(radians({selected.Latitude})) * sin(radians(r.""Latitude""))
                     ))
                  )) AS distance
               FROM ""RecueUserOnMaps"" r
               WHERE r.""UserId"" != {userId}
               AND (
                  ({type} = 'victim' AND r.""TypeUser"" = 'victim')
                  OR
                  ({type} <> 'victim' AND r.""TypeUser"" IN ('rescuer','rescuer_level1','rescuer_level2'))
               )
            )
            SELECT *
            FROM cte
            WHERE distance <= {radius}
            ORDER BY ""IsOnline"" DESC, distance ASC
            LIMIT {limit}
            OFFSET {offset};
         ")
         .AsNoTracking()
         .ToListAsync();


      var userIds = result.Select(x => x.UserId).ToList();
      var users = await _context.Users
          .Where(u => userIds.Contains(u.Id))
          .ToListAsync();

      return result
          .Select(item =>
          {
             var (value, unit) = Distance.Distance2Point(
                selected.Latitude,
                selected.Longitude,
                item.Latitude,
                item.Longitude);

             var user = users.FirstOrDefault(u => u.Id == item.UserId);

             return new RecentUser
             (
                item.Id.ToString(),
                item.UserId.ToString(),
                item.Latitude,
                item.Longitude,
                item.IsOnline,
                item.TypeUser,
                item.OnStatus,
                item.OnlineAt,
                item.OfflineAt,
                value,
                unit,
                user?.FirstName,
                user?.LastName,
                user?.Email,
                user?.Phone,
                user?.Picture
             );
          })
          .ToList();
   }

   public async Task<List<Rescue>> GetRescue(Guid userId)
   {
      return await _context.Rescues
         .Where(s => s.RescueUserId == userId)
         .OrderByDescending(s => s.CreatedAt)
         .ToListAsync();
   }

   public async Task<TypeUser> GetUserType(Guid UserId)
   {
      var result = await _context.RecueUserOnMaps.FirstOrDefaultAsync(s => s.UserId == UserId);
      if(result is null) return TypeUser.unknown;
      return result.TypeUser.ToTypeUser();
   }

   public async Task<List<Rescue>> GetVictim(Guid userId)
   {
      return await _context.Rescues
         .Where(s => s.VictimUserId == userId)
         .OrderByDescending(s => s.CreatedAt)
         .ToListAsync();
   }
}