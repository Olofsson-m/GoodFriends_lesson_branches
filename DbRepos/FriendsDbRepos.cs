using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using System.Data;

using Models;
using Models.DTO;
using DbModels;
using DbContext;

namespace DbRepos;

public class FriendsDbRepos
{
    private ILogger<FriendsDbRepos> _logger;
    private readonly MainDbContext _dbContext;

    public FriendsDbRepos(ILogger<FriendsDbRepos> logger, MainDbContext context)
    {
        _logger = logger;
        _dbContext = context;
    }

    public async Task<ResponsePageDto<IFriend>> ReadFriendsAsync(bool seeded, bool flat, string filter, int pageNumber, int pageSize)
    {
        filter ??= "";
        IQueryable<FriendDbM> query;
        if (flat)
        {
            query = _dbContext.Friends.AsNoTracking();
        }
        else
        {
            query = _dbContext.Friends.AsNoTracking()
                .Include(i => i.AddressDbM)
                .Include(i => i.PetsDbM)
                .Include(i => i.QuotesDbM)
                .Include(i => i.CreditCardsDbM);
        }

        var ret = new ResponsePageDto<IFriend>()
        {
#if DEBUG
            ConnectionString = _dbContext.dbConnection,
#endif
            DbItemsCount = await query

            //Adding filter functionality
            .Where(i => (i.Seeded == seeded) &&
                        (i.FirstName.ToLower().Contains(filter) ||
                            i.LastName.ToLower().Contains(filter))).CountAsync(),

            PageItems = await query

            //Adding filter functionality
            .Where(i => (i.Seeded == seeded) &&
                        (i.FirstName.ToLower().Contains(filter) ||
                            i.LastName.ToLower().Contains(filter)))

            //Adding paging
            .Skip(pageNumber * pageSize)
            .Take(pageSize)

            .ToListAsync<IFriend>(),

            PageNr = pageNumber,
            PageSize = pageSize
        };
        return ret;
    }
    public async Task<ResponseItemDto<IFriend>> ReadFriendAsync(Guid id, bool flat)
{
    IQueryable<FriendDbM> query;
    
    if (flat)
    {
        // Create query without navigation properties
        query = _dbContext.Friends.AsNoTracking();
    }
    else
    {
        // Create query with all navigation properties included
        query = _dbContext.Friends.AsNoTracking()
            .Include(i => i.AddressDbM)
            .Include(i => i.PetsDbM)
            .Include(i => i.QuotesDbM)
            .Include(i => i.CreditCardsDbM);
    }

    // Find the friend by ID and return
    var friend = await query.FirstOrDefaultAsync(f => f.FriendId == id);


    var ret = new ResponseItemDto<IFriend>()
    {
        Item = friend,
        ConnectionString = _dbContext.dbConnection
    };
    return ret;
}

    public async Task<IFriend> DeleteFriendAsync(Guid id)
    {
        //Find the instance with matching id
        var query1 = _dbContext.Friends
            .Where(i => i.FriendId == id);
        var item = await query1.FirstOrDefaultAsync<FriendDbM>();

        //If the item does not exists
        if (item == null) throw new ArgumentException($"Item {id} is not existing");

        //delete in the database model
        _dbContext.Friends.Remove(item);

        //write to database in a UoW
        await _dbContext.SaveChangesAsync();
        return item;
    }
}
