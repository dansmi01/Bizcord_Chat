namespace Bizcord.Web.Shared.DTOs;

public record MessageDTO(long Id, int ChannelId, int UserId, string Content, DateTime SentAt);