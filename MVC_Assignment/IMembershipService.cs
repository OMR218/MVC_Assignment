namespace MVC_Assignment
{
    internal interface IMembershipService
    {
        Task<string?> GetAllMembersAsync();
    }
}