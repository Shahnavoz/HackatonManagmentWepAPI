using System.Net;
using HackatonManagmentWebAPI.Data;
using HackatonManagmentWebAPI.Entities;
using HackatonManagmentWebAPI.Responses;
using HackatonManagmentWebAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace HackatonManagmentWebAPI.Services;

public class ParticipantService(ApplicationDbContext context) : IParticipantService
{
    public async Task<List<Participant>> GetAllParticipantsAsync()
    {
        return await context.Participants.ToListAsync();
    }

    public async Task<Response<Participant>> GetParticipantByIdAsync(long id)
    {
        var participant = await context.Participants.FindAsync(id);
        return participant == null
            ? new Response<Participant>(HttpStatusCode.InternalServerError, "Internal Server Error!")
            : new Response<Participant>(HttpStatusCode.OK, "Found successfully!", participant);
    }

    public async Task<Response<string>> CreateParticipantAsync(Participant participant)
    {
        var result = await context.Participants.AddAsync(participant);
        context.SaveChanges();
        return result == null
            ? new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error!")
            : new Response<string>(HttpStatusCode.OK, "Added successfully!", result.ToString());
    }

    public async Task<Response<string>> UpdateGroupAsync(Participant participant)
    {
        var result = context.Participants.Update(participant);
        context.SaveChanges();
        return result == null
            ? new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error!")
            : new Response<string>(HttpStatusCode.OK, "Updated successfully!", result.ToString());
    }

    public async Task<Response<string>> DeleteGroupAsync(long id)
    {
        var result = context.Participants.Where(p => p.Id == id).ExecuteDeleteAsync();
        return result == null
            ? new Response<string>(HttpStatusCode.InternalServerError, "Internal Server Error!")
            : new Response<string>(HttpStatusCode.OK, "Deleted successfully!");
    }
}