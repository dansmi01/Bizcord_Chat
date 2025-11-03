namespace Bizcord.Web.Shared.DTOs;

public record CreateMessageDTO(int ChannelId, int UserId, string Content);