using BE.DTOs.Courses;

namespace BE.Services.Interfaces
{
    public interface IWebScraperService
    {
        Task<List<WebPageContentDto>> ExtractContentFromUrlsAsync(List<string> urls);
        Task<WebPageContentDto> ExtractContentFromUrlAsync(string url);
    }

}
