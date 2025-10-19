using Demo1.Models;

namespace Demo1.Repositories
{
    public interface ILoyaltyCardRepository : IBaseRepository<LoyaltyCard>
    {

        Task<IEnumerable<LoyaltyCard>> GetAllLoyaltyCardWithDetailsAsync();



        Task<bool> IsCardNumberUniqueAsync(string name);

    }
}
