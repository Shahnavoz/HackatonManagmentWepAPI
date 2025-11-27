using HackatonManagmentWebAPI.Entities;
using HackatonManagmentWebAPI.Responses;
using HackatonManagmentWebAPI.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HackatonManagmentWebAPI.Controllers;

[ApiController]
[Route("[controller]")]
public class ParticipantController(IParticipantService participantService) : ControllerBase
{
    [HttpGet("AllParticipants")]
    public async Task<List<Participant>> GetAllParticipantsAsync()
    {
        var participants = await participantService.GetAllParticipantsAsync();
        return participants;
    }

    [HttpGet]
    public async Task<Response<Participant>> GetParticipantByIdAsync(int id)
    {
        var participant = await participantService.GetParticipantByIdAsync(id);
        return participant;
    }

    [HttpPost]
    public async Task<Response<string>> CreateParticipantAsync(Participant participant)
    {
        var response = await participantService.CreateParticipantAsync(participant);
        return response;
    }

    [HttpPut]
    public async Task<Response<string>> UpdateParticipantAsync(Participant participant)
    {
        return await participantService.UpdateGroupAsync(participant);
    }

    [HttpDelete]
    public async Task<Response<string>> DeleteParticipantAsync(int id)
    {
        return await participantService.DeleteGroupAsync(id);
    }
}