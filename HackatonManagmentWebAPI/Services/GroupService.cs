using System.Net;
using HackatonManagmentWebAPI.Data;
using HackatonManagmentWebAPI.Entities;
using HackatonManagmentWebAPI.Responses;
using HackatonManagmentWebAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HackatonManagmentWebAPI.Services;

public class GroupService(ApplicationDbContext context) : IGroupService
{
    public async Task<List<Group>> GetAllGroupsAsync()
    {
        return await context.Groups.Include(g => g.Participants).ToListAsync();
    }

    public async Task<Response<Group>> GetGroupByIdAsync(long id)
    {
        var group = await context.Groups.FindAsync(id);
        return group == null
            ? new Response<Group>(HttpStatusCode.InternalServerError, "Internal Server Error!")
            : new Response<Group>(HttpStatusCode.OK, "Found successfully!", group);
    }

    public async Task<Response<string>> CreateGroupAsync(Group group)
    {
        var result = await context.Groups.AddAsync(group);
        context.SaveChanges();
        return result == null
            ? new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error!")
            : new Response<string>(HttpStatusCode.OK, "Group created successfully!");
    }

    public async Task<Response<string>> UpdateGroupAsync(Group group)
    {
        var result = context.Groups.Update(group);
        context.SaveChanges();
        return result == null
            ? new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error!")
            : new Response<string>(HttpStatusCode.OK, "Group updated successfully!");
    }

    public async Task<Response<string>> DeleteGroupAsync(long id)
    {
        var result = context.Groups.Where(g => g.Id == id).ExecuteDeleteAsync();
        return result == null
            ? new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error!")
            : new Response<string>(HttpStatusCode.OK, "Group deleted successfully!");
    }
}