using LearningBackend.Models;

namespace LearningBackend.Service
{
    public interface IListCarService
    {
        public CarResponse FilterCars(CarFilterParameter param);

        public List<SahibindenCars> GetCars();

    }
}
