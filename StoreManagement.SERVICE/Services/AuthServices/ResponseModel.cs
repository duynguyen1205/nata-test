namespace StoreManagement.SERVICE.Services.AuthServices;

public static class ResponseModel
{
    public record GetAllUser(Guid UserId, string UserName, string FullName, DateTimeOffset CreatedAt);

}