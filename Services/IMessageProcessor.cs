using AtlasProject.Models;

namespace AtlasProject.Services
{
    public interface IMessageProcessor
    {
        Task<AssistantResponse> ProcessMessageAsync(UserMessage message);
    }
}
