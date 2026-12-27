namespace dotnet_business_api.DTOs;

// 1. Request for POST /api/memberships/subscribe
public record SubscribeMembershipRequestDto(
    long UserId,
    long MembershipId
);

// 2. Response for Membership Status & Subscription (GET /api/memberships/status/{userId})
public record UserMembershipStatusDto(
    long UserId,
    bool HasActiveMembership,
    string PlanCode,
    string PlanName,
    string BillingCycle,
    decimal DiscountPercent,
    DateTime? StartDate,
    DateTime? EndDate,
    int RemainingDays
);

// 3. Request for POST /api/rewards/earn (Called when a booking is COMPLETED)
public record EarnRewardsRequestDto(
    long UserId,
    long BookingId,
    decimal BookingAmount
);

// 4. Request for POST /api/rewards/redeem (User redeems points for discount/voucher)
public record RedeemRewardsRequestDto(
    long UserId,
    int PointsToRedeem
);

// 5. Response for GET /api/rewards/balance/{userId} (Includes Auto-Upgraded Loyalty Tier!)
public record RewardBalanceDto(
    long UserId,
    int AvailablePoints,
    int LifetimeEarnedPoints,
    string LoyaltyTier,          // "SILVER" (<200), "GOLD" (200-499), "PLATINUM" (500+)
    decimal TierBonusDiscount,   // 0% for SILVER, 5% for GOLD, 10% for PLATINUM
    int PointsToNextTier,
    List<RewardHistoryItemDto> RecentTransactions
);

public record RewardHistoryItemDto(
    long RewardId,
    long? BookingId,
    int Points,
    string TransactionType,
    string Description,
    DateTime CreatedAt
);
