using System.Text;
using WtLab3Music.Controllers;
using WtLab3Music.Models;
using WtLab3Music.Views;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

var controller = new TrackController(TrackCatalog.Create(), new TrackView());
controller.Run();
