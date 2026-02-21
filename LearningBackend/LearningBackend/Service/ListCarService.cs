using LearningBackend.Models;

namespace LearningBackend.Service
{
    public class ListCarService : IListCarService
    {
        public List<SahibindenCars> GetCars()
        {
            return
            [
                new SahibindenCars { Brand = "BMW", Colour = "Red", Year = 2018, Cost = 18000 },
                new SahibindenCars { Brand = "Audi", Colour = "Blue", Year = 2020, Cost = 22000 },
                new SahibindenCars { Brand = "Toyota", Colour = "Yellow", Year = 2016, Cost = 15000 },
                new SahibindenCars { Brand = "Mercedes", Colour = "Black", Year = 2019, Cost = 25000 },
                new SahibindenCars { Brand = "Honda", Colour = "Red", Year = 2017, Cost = 17000 }
            ];
        }

        public CarResponse FilterCars(CarFilterParameter param)
        {
            CarResponse carResponse = new CarResponse();
            List<SahibindenCars> cars = [];
            string responseMessage = "";
            cars = GetCars();
            cars = cars.Where(car =>
                (string.IsNullOrEmpty(param.Colour) || car.Colour.ToLower() == param.Colour.ToLower()) &&
                (param.MinYear == 0 || param.MinYear == null || car.Year >= param.MinYear) &&
                (param.MaxYear == 0 || param.MaxYear == null || car.Year <= param.MaxYear) &&
                (param.MaxPrice == 0 || param.MaxPrice == null || car.Cost <= param.MaxPrice)
            ).ToList();
            if (cars.Count() == 0)
            {
                responseMessage = "Başarısız";
            }
            else
            {
                responseMessage = "Başarılı;";
            }

            carResponse.Cars = cars;
            carResponse.ResponseMessage = responseMessage;





            return carResponse;
        }
    }
}