

using dRofusClient.Models;

namespace CircuitNumberHandler
{
    public class Revit
    {
        public static int GrabSelection(UIDocument uidoc, Document doc)
        {
            var ListOfCircNumbers = new List<string>();
            var selectedIds = uidoc.Selection.GetElementIds();
            if (selectedIds.Count != 1)
                return 1;

            var panel = doc.GetElement(selectedIds.First()) as FamilyInstance; // <-- Use .First()
            if (panel != null && panel.MEPModel != null)
            {
                var circuits = panel.MEPModel.GetElectricalSystems();

                if (circuits.Count == 0)
                {
                    return 4;
                }
                foreach (ElectricalSystem circuit in circuits)
                {
                    var CircNumber = circuit.LookupParameter("MC Circuit Number");
                    ListOfCircNumbers.Add(CircNumber.AsString());
                }

                if (DuplicateChecker(ListOfCircNumbers) || BlankChecker(ListOfCircNumbers))
                    return 2;
            }
            return 3;
        }

        public static bool DuplicateChecker(List<string> ListOfCircNumbers)
        {
            bool DuplicateStatus = ListOfCircNumbers.Count != ListOfCircNumbers.Distinct().Count();
            return DuplicateStatus;
        }

        public static bool BlankChecker(List<string> ListOfCircNumbers)
        {
            bool BlankStatus = ListOfCircNumbers.Any(s => string.IsNullOrWhiteSpace(s));
            return BlankStatus;
        }

        public static string GetDrofusId(UIDocument uidoc, Document doc)
        {
            var selectedIds = uidoc.Selection.GetElementIds();
            var panel = doc.GetElement(selectedIds.First()) as FamilyInstance;

            var dRofusParam = panel.LookupParameter("drofus_occurrence_id");
            if (dRofusParam == null)
            {
                throw new Exception("Parameter not found");
            }

            switch (dRofusParam.StorageType)
            {
                case StorageType.String:
                    return dRofusParam.AsString();
                case StorageType.Integer:
                    return dRofusParam.AsInteger().ToString();
                default:
                    throw new Exception("Unexpected parameter type");
            }
            
        }
    }
}