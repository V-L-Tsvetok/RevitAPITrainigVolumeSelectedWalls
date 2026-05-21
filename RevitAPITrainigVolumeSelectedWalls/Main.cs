using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Selection;

namespace RevitAPITrainigVolumeSelectedWalls
{
    [Transaction(TransactionMode.Manual)]
    public class Main : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            UIApplication uiapp = commandData.Application;
            UIDocument uidoc = uiapp.ActiveUIDocument;
            Document doc = uidoc.Document;

            List<Wall> selectedWalls = new List<Wall>();

            Reference selectedFaceRef;
            while (true)
            {
                try
                {
                    selectedFaceRef = uidoc.Selection.PickObject(ObjectType.Face, "Выберите грань стены (для завершения нажмите Esc)");
                    Element faceOwner = doc.GetElement(selectedFaceRef);
                    selectedWalls.Add((Wall)faceOwner);
                }
                catch
                {
                    break;
                }
            }

            double totalVolume = 0.0;

                foreach (Wall wall in selectedWalls)
                {
                    Parameter volumeParameter = wall.get_Parameter(BuiltInParameter.HOST_VOLUME_COMPUTED);
                    double volumeInternal = volumeParameter.AsDouble();
                    totalVolume += UnitUtils.ConvertFromInternalUnits(volumeInternal, UnitTypeId.CubicMeters);
                }

            string messageText = $"{totalVolume:F3} м³";
            TaskDialog.Show("Volume walls", messageText);

            return Result.Succeeded;
        }
    }
}