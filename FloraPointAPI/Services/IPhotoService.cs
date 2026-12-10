using FloraPointAPI.DTOs;
using FloraPointAPI.Models;

namespace FloraPointAPI.Services
{
    public interface IPhotoService
    {
        Task<List<Photo>> GetAllPhotosAsync();
        Task<Photo?> GetPhotoByIdAsync(string id);
        Task<List<Photo>> GetPhotosByPlantIdAsync(string plantId);

        //wyszukiwanie po lokalizacji (+ konkretna roślina)
        Task<List<Photo>> GetPhotosInAreaAsync(double minLat, double maxLat, double minLng, double maxLng, List<string>? plantIds = null);

        //przy dodawaniu zdjecia kompresja
        Task<string> AddPhotoAsync(CreatePhotoDto dto, string userId, string species);
        Task<bool> ReportPhotoAsync(string photoId, string userId);
        Task<bool> DeletePhotoAsync(string photoId, string userId, bool isAdmin = false);

        Task<string?> GetPhotoImageAsync(string photoId);

        Task<List<Photo>> GetPhotosInRadiusAsync(double centerLat, double centerLng, double radius, List<string>? plantIds = null);



        Task<List<Photo>> GetReportedPhotosAsync(int minReports = 1);
        Task<bool> DismissPhotoReportsAsync(string photoId);

        Task<List<SpeciesPhotoCountDto>> GetPhotoCountBySpeciesAsync(DateTime? startDate = null,DateTime? endDate = null, List<string>? plantIds = null, bool groupByMonth = false);

    }
}