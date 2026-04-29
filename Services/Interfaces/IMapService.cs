namespace QLPhongTro.Services.Interfaces
{
    public interface IMapService
    {
        Task<string> GetDirectionsAsync(string origin, string destination);
    }
}