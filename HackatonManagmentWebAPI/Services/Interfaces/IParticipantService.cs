using HackatonManagmentWebAPI.Entities;
using HackatonManagmentWebAPI.Responses;

namespace HackatonManagmentWebAPI.Services.Interfaces;

public interface IParticipantService
{
    Task<List<Participant>> GetAllParticipantsAsync();
    Task<Response<Participant>> GetParticipantByIdAsync(long id);
    Task<Response<string>> CreateParticipantAsync(Participant participant);
    Task<Response<string>> UpdateGroupAsync(Participant participant);
    Task<Response<string>> DeleteGroupAsync(long id);
}