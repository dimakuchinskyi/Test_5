using System;

namespace VaultTrack.Domains.ViewModels
{
    public class LoginRequestVm
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    public class LoginResponseVm
    {
        public string Token { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string[] Roles { get; set; } = Array.Empty<string>();
    }

    public class RegisterRequestVm
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
    }

    public class UserProfileVm
    {
        public string UserId { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string DisplayName { get; set; } = string.Empty;
        public string? AvatarUrl { get; set; }
    }

    public class ItemVm
    {
        public string ItemId { get; set; } = string.Empty;
        public string OwnerId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Value { get; set; }
    }

    public class CreateItemVm
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Value { get; set; }
    }

    public class ExchangeRequestVm
    {
        public string FromUserId { get; set; } = string.Empty;
        public string ToUserId { get; set; } = string.Empty;
        public string OfferedItemId { get; set; } = string.Empty;
        public string RequestedItemId { get; set; } = string.Empty;
        public string? Message { get; set; }
    }

    public class ExchangeResponseVm
    {
        public string ExchangeId { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty; // Pending, Accepted, Rejected
    }

    public class NotificationVm
    {
        public string NotificationId { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Body { get; set; }
        public bool IsRead { get; set; }
        public DateTimeOffset CreatedAt { get; set; }
    }

    public class CreateNotificationVm
    {
        public string UserId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Body { get; set; }
    }

    public class InventoryItemVm
    {
        public string InventoryItemId { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string ItemId { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }

    public class TransactionVm
    {
        public string TransactionId { get; set; } = string.Empty;
        public string FromUserId { get; set; } = string.Empty;
        public string ToUserId { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTimeOffset Timestamp { get; set; }
    }

    public class CreateTransactionVm
    {
        public string FromUserId { get; set; } = string.Empty;
        public string ToUserId { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string? Note { get; set; }
    }

    public class PaginationVm
    {
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string? Query { get; set; }
    }

    public class UpdateUserVm
    {
        public string UserId { get; set; } = string.Empty;
        public string? DisplayName { get; set; }
        public string? AvatarUrl { get; set; }
    }

    public class SearchItemsVm
    {
        public string? Term { get; set; }
        public decimal? MinValue { get; set; }
        public decimal? MaxValue { get; set; }
        public PaginationVm? Pagination { get; set; }
    }
}
