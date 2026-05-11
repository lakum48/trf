using Task1Framework.Models;

namespace Task1Framework.Services;

public interface IStudyItemStore
{
    IReadOnlyList<StudyItem> GetAll(string? sortBy, string? order, decimal? minHours);
    StudyItem? GetById(Guid id);
    StudyItem Add(string title, decimal estimatedHours);
}
