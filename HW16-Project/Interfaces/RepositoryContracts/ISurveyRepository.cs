using HW16_Project.Domain.Entities;
using HW16_Project.DTOs;

namespace HW16_Project.Interfaces.RepositoryContracts
{
    public interface ISurveyRepository
    {
        public bool SurveyTitleExists(string title);
        SurveyDTO GetByIdDTO(int id);
        public IEnumerable<Survey> GetAll();
        void Add(Survey survey);
        public Survey GetByIdFull(int id);
        void Remove(Survey survey);
        void Save();
    }
}
