using HackatonManagmentWebAPI.Entities;
using HackatonManagmentWebAPI.Responses;

namespace HackatonManagmentWebAPI.Services.Interfaces;

public interface IGroupService
{
    Task<List<Group>> GetAllGroupsAsync();
    Task<Response<Group>> GetGroupByIdAsync(long id);
    Task<Response<string>> CreateGroupAsync(Group group);
    Task<Response<string>> UpdateGroupAsync(Group group);
    Task<Response<string>> DeleteGroupAsync(long id);
}