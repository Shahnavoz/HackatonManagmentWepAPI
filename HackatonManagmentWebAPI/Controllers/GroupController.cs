using HackatonManagmentWebAPI.Entities;
using HackatonManagmentWebAPI.Responses;
using HackatonManagmentWebAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HackatonManagmentWebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GroupController(IGroupService groupService) : ControllerBase
{
    [HttpGet("GetAllGroups")]
    public async Task<List<Group>> GetAllGroups()
    {
        return await groupService.GetAllGroupsAsync();
    }

    [HttpGet]
    public async Task<Response<Group>> GetGroupById(int id)
    {
        return await groupService.GetGroupByIdAsync(id);
    }

    [HttpPost]
    public async Task<Response<string>> CreateGroupAsync(Group group)
    {
        return await groupService.CreateGroupAsync(group);
    }

    [HttpPut]
    public async Task<Response<string>> UpdateGroupAsync(Group group)
    {
        return await groupService.UpdateGroupAsync(group);
    }

    [HttpDelete]
    public async Task<Response<string>> DeleteGroupAsync(int id)
    {
        return await groupService.DeleteGroupAsync(id);
    }
}