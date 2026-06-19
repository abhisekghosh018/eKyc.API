using eKyc.API.DTOs.DlqDtos;
using eKyc.API.Events;

namespace eKyc.API.Interface
{
    public interface IDlqService
    {
        Task<DlqStatusResponse> GetDlqDataAsync();
        Task<UserCreatedEvent> GetFirstDlqDataAsync();
    }
}
