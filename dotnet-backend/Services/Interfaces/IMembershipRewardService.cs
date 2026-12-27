using dotnet_business_api.DTOs;
using dotnet_business_api.Models.Business;

namespace dotnet_business_api.Services.Interfaces;

/// <summary>
/// Contract for Membership Subscriptions and Signed-Ledger Loyalty Rewards with Auto-Tier Upgrades.
/// </summary>
public interface IMembershipRewardService
{
    // Membership Plans & Subscriptions
    Task<List<MembershipPlan>> GetAvailablePlansAsync();
    Task<UserMembershipStatusDto> SubscribeUserAsync(SubscribeMembershipRequestDto request);
    Task<UserMembershipStatusDto> GetUserMembershipStatusAsync(long userId);

    // Loyalty Rewards & Tier Auto-Upgrade
    Task<RewardBalanceDto> EarnPointsAsync(EarnRewardsRequestDto request);
    Task<RewardBalanceDto> RedeemPointsAsync(RedeemRewardsRequestDto request);
    Task<RewardBalanceDto> GetRewardBalanceAsync(long userId);
}
