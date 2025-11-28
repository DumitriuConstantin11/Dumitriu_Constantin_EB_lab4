using Microsoft.AspNetCore.Mvc;
using Microsoft.ML;
using static Dumitriu_Constantin_EB_lab4.PricePredictionModel;
//using static Dumitriu_Constantin_EB_lab4.TimePredictionModel;
namespace Dumitriu_Constantin_EB_lab4.Controllers
{
    public class PredictionController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Price(ModelInput input)
        {
            // Load the model
            MLContext mlContext = new MLContext();
            // Create prediction engine related to the loaded train model
            ITransformer mlModel = mlContext.Model.Load(@"D:\Titi scoala\master\medii avansate\lab4\Dumitriu_Constantin_EB_lab4\PricePredictionModel.mlnet", out var modelInputSchema);
            var predEngine = mlContext.Model.CreatePredictionEngine<ModelInput, ModelOutput>(mlModel);

            //Try model on sample data to predict fair price
            ModelOutput result = predEngine.Predict(input);

            ViewBag.Price = result.Score;
            return View(input);
        }
        public IActionResult Time(TimePredictionModel.ModelInput input)
        {
            // Load the model
            MLContext mlContext = new MLContext();
            // Create prediction engine related to the loaded train model
            ITransformer mlModel = mlContext.Model.Load(@"D:\Titi scoala\master\medii avansate\lab4\Dumitriu_Constantin_EB_lab4\TimePredictionModel.mlnet", out var modelInputSchema);
            var predEngine = mlContext.Model.CreatePredictionEngine<TimePredictionModel.ModelInput, TimePredictionModel.ModelOutput>(mlModel);

            //Try model on sample data to predict fair price
            TimePredictionModel.ModelOutput result = predEngine.Predict(input);

            ViewBag.Time = result.Score;
            return View(input);
        }
    }
}
