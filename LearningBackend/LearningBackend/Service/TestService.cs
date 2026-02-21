using LearningBackend.Models;

namespace LearningBackend.Service
{
    public class TestService : ITestService
    {
        public int Attır(int count)
        {
            return count + 1;
        }
        public string ChangeText(string text)
        {
            if (text.ToLower() == "cem")
            {
                return "götveren";
            }

            return text;

        }
        public string GetSpecResponce(UserSpec spec)
        {
            string response = "";


            if (spec.Weight > 100)
            {
                response = "obez";
            }

            if (spec.Name.ToLower() == "cem")
            {
                response = response + ", götveren";
            }

            if (spec.Age > 25)
            {
                response = response + ", orta yaşlı ";
            }


            return response;

        }
        public string BuyCar(Cars car)
        {

            if (
                (car.Colour.ToLower() == "red" || car.Colour.ToLower() == "blue" || car.Colour.ToLower() == "yellow") &&
                car.Year >= 2015 && car.Year <= 2025 &&
                car.Cost >= 15000 && car.Cost <= 20000
               )
            {
                return "koy amına  ";
            }
            else
            {
                return "alma kral ";
            }
        }
    }
}

