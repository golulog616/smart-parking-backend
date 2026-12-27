using dotnet_business_api.Data;
using dotnet_business_api.DTOs;
using dotnet_business_api.Models.Business;
using dotnet_business_api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace dotnet_business_api.Services;

/// <summary>
/// Manages Membership Subscriptions and Append-Only Signed Ledger Loyalty Rewards with Auto-Tier Upgrades.
/// </summary>
public class MembershipRewardService : IMembershipRewardService
{
    private readonly AppDbContext _context;
    private readonly ILogger<MembershipRewardService> _logger;

    public MembershipRewardService(AppDbContext context, ILogger<MembershipRewardService> logger)
    {
        _context = context;
        _logger = logger;
    }

    // 1. GET /api/memberships/plans
    public async Task<List<MembershipPlan>> GetAvailablePlansAsync()
    {
        _logger.LogInformation("Fetching active membership plans");
        return await _context.Memberships
            .Where(m => m.IsActive)
            .OrderBy(m => m.Price)
            .ToListAsync();
    }

    // 2. POST /api/memberships/subscribe
    public async Task<UserMembershipStatusDto> SubscribeUserAsync(SubscribeMembershipRequestDto request)
    {
        _logger.LogInformation("Subscribing UserId={UserId} to MembershipId={MembershipId}",
            request.UserId, request.MembershipId);

        var userExists = await _context.Users.AnyAsync(u => u.UserId == request.UserId);
        if (!userExists)
            throw new KeyNotFoundException($"User with ID {request.UserId} not found.");

        var plan = await _context.Memberships
            .FirstOrDefaultAsync(m => m.MembershipId == request.MembershipId && m.IsActive)
            ?? throw new KeyNotFoundException($"Active membership plan {request.MembershipId} not found.");

        // Expire any previous ACTIVE membership for this user so only 1 pass stays active
        var existingActive = await _context.UserMemberships
            .Where(um => um.UserId == request.UserId && um.Status == "ACTIVE")
            .ToListAsync();

        foreach (var oldSub in existingActive)
        {
            oldSub.Status = "EXPIRED";
        }

        var nowUtc = DateTime.UtcNow;
        var newSubscription = new UserMembership
        {
            UserId = request.UserId,
            MembershipId = plan.MembershipId,
            StartDate = nowUtc,
            EndDate = nowUtc.AddDays(plan.DurationDays), // Uses DurationDays from MembershipPlan!
            Status = "ACTIVE",
            CreatedAt = nowUtc
        };

        _context.UserMemberships.Add(newSubscription);
        await _context.SaveChangesAsync();

        return new UserMembershipStatusDto(
            request.UserId,
            HasActiveMembership: true,
            PlanCode: plan.Code,
            PlanName: plan.Name,
            BillingCycle: plan.BillingCycle,
            DiscountPercent: plan.DiscountPercent,
            StartDate: newSubscription.StartDate,
            EndDate: newSubscription.EndDate,
            RemainingDays: plan.DurationDays
        );
    }

    // 3. GET /api/memberships/status/{userId}
    public async Task<UserMembershipStatusDto> GetUserMembershipStatusAsync(long userId)
    {
        var nowUtc = DateTime.UtcNow;

        var activeSub = await (from um in _context.UserMemberships
                               join m in _context.Memberships on um.MembershipId equals m.MembershipId
                               where um.UserId == userId && um.Status == "ACTIVE" && um.EndDate > nowUtc
                               orderby um.EndDate descending
                               select new { um, m })
                               .FirstOrDefaultAsync();

        if (activeSub == null)
        {
            return new UserMembershipStatusDto(
                userId,
                HasActiveMembership: false,
                PlanCode: "NONE",
                PlanName: "Standard Free User",
                BillingCycle: "NONE",
                DiscountPercent: 0m,
                StartDate: null,
                EndDate: null,
                RemainingDays: 0
            );
        }

        int remainingDays = Math.Max(0, (int)Math.Ceiling((activeSub.um.EndDate - nowUtc).TotalDays));

        return new UserMembershipStatusDto(
            userId,
            HasActiveMembership: true,
            PlanCode: activeSub.m.Code,
            PlanName: activeSub.m.Name,
            BillingCycle: activeSub.m.BillingCycle,
            DiscountPercent: activeSub.m.DiscountPercent,
            StartDate: activeSub.um.StartDate,
            EndDate: activeSub.um.EndDate,
            RemainingDays: remainingDays
        );
    }
    // 4. POST /api/rewards/earn (Called when a booking is COMPLETED: 1 point per ₹10 spent)
    public async Task<RewardBalanceDto> EarnPointsAsync(EarnRewardsRequestDto request)
    {
        _logger.LogInformation("Earning reward points for UserId={UserId}, BookingId={BookingId}, Amount={Amount}",
            request.UserId, request.BookingId, request.BookingAmount);

        var userExists = await _context.Users.AnyAsync(u => u.UserId == request.UserId);
        if (!userExists)
            throw new KeyNotFoundException($"User with ID {request.UserId} not found.");

        // Prevent duplicate points for the same booking
        bool alreadyAwarded = await _context.Rewards
            .AnyAsync(r => r.BookingId == request.BookingId && r.TransactionType == "EARNED");

        if (alreadyAwarded)
            throw new InvalidOperationException($"Reward points have already been awarded for Booking {request.BookingId}.");

        // 1 point per ₹10 spent (minimum 5 points per completed booking)
        int pointsEarned = Math.Max(5, (int)Math.Floor(request.BookingAmount / 10m));

        var entry = new RewardTransaction
        {
            UserId = request.UserId,
            BookingId = request.BookingId,
            Points = pointsEarned, // Positive (+) for EARNED
            TransactionType = "EARNED",
            Description = $"Earned {pointsEarned} pts for Booking #{request.BookingId}",
            CreatedAt = DateTime.UtcNow
        };

        _context.Rewards.Add(entry);
        await _context.SaveChangesAsync();

        return await GetRewardBalanceAsync(request.UserId);
    }

    // 5. POST /api/rewards/redeem (Redeem points -> Negative ledger entry)
    public async Task<RewardBalanceDto> RedeemPointsAsync(RedeemRewardsRequestDto request)
    {
        _logger.LogInformation("Redeeming {Points} points for UserId={UserId}", request.PointsToRedeem, request.UserId);

        if (request.PointsToRedeem <= 0)
            throw new ArgumentException("Points to redeem must be greater than zero.");

        var currentSummary = await GetRewardBalanceAsync(request.UserId);
        if (currentSummary.AvailablePoints < request.PointsToRedeem)
            throw new InvalidOperationException(
                $"Insufficient points. Available: {currentSummary.AvailablePoints}, Requested: {request.PointsToRedeem}.");

        var entry = new RewardTransaction
        {
            UserId = request.UserId,
            BookingId = null, // No booking tied to wallet redemption
            Points = -request.PointsToRedeem, // Negative (-) for REDEEMED
            TransactionType = "REDEEMED",
            Description = $"Redeemed {request.PointsToRedeem} pts for parking discount voucher",
            CreatedAt = DateTime.UtcNow
        };

        _context.Rewards.Add(entry);
        await _context.SaveChangesAsync();

        return await GetRewardBalanceAsync(request.UserId);
    }

    // 6. GET /api/rewards/balance/{userId} (Computes Balance, Lifetime Points & Auto-Upgraded Loyalty Tier!)
    public async Task<RewardBalanceDto> GetRewardBalanceAsync(long userId)
    {
        int availablePoints = await _context.Rewards
            .Where(r => r.UserId == userId)
            .SumAsync(r => (int?)r.Points) ?? 0;

        int lifetimeEarned = await _context.Rewards
            .Where(r => r.UserId == userId && r.Points > 0)
            .SumAsync(r => (int?)r.Points) ?? 0;

        // Auto-Upgrade Loyalty Tier based on Lifetime Earned Points
        string tier;
        decimal tierBonusDiscount;
        int pointsToNextTier;

        if (lifetimeEarned >= 500)
        {
            tier = "PLATINUM";
            tierBonusDiscount = 10.00m;
            pointsToNextTier = 0;
        }
        else if (lifetimeEarned >= 200)
        {
            tier = "GOLD";
            tierBonusDiscount = 5.00m;
            pointsToNextTier = 500 - lifetimeEarned;
        }
        else
        {
            tier = "SILVER";
            tierBonusDiscount = 0.00m;
            pointsToNextTier = 200 - lifetimeEarned;
        }

        var recentHistory = await _context.Rewards
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.CreatedAt)
            .Take(10)
            .Select(r => new RewardHistoryItemDto(
                r.RewardId,
                r.BookingId,
                r.Points,
                r.TransactionType,
                r.Description,
                r.CreatedAt
            ))
            .ToListAsync();

        return new RewardBalanceDto(
            userId,
            availablePoints,
            lifetimeEarned,
            tier,
            tierBonusDiscount,
            pointsToNextTier,
            recentHistory
        );
    }
}

