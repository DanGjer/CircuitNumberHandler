using System.IO;
using System.Text.Json;
using dRofusClient.Systems;

namespace CircuitNumberHandler;

public class CircuitNumberHandlerCommand : IRevitExtension<AssistantArgs>
{
    public IExtensionResult Run(IRevitExtensionContext context, AssistantArgs args, CancellationToken cancellationToken)
    {
        var document = context.UIApplication.ActiveUIDocument?.Document;
        var uidoc = context.UIApplication.ActiveUIDocument;

        if (document is null)
            return Result.Text.Failed("Revit has no active model open");

        var GoNoGo = Revit.GrabSelection(uidoc, document);

        if (GoNoGo == 1)
        {
            return Result.Text.Failed("Check selection, you need to select a singular electrical panel.");
        }

        if (GoNoGo == 2)
        {
            return Result.Text.Failed("Check local circuit numbers; duplicates or blank values detected.");
        }

        if (GoNoGo == 4)
        {
            return Result.Text.Failed("The selected electrical panel has no circuits.");
        }

        if (GoNoGo == 3)
            {
                try
                {
                    var dRofusId = Revit.GetDrofusId(uidoc, document);

                    var client = new dRofusClientFactory().Create(document);
                    var AllSystems = client.GetSystems(Query.List());

                    if (AllSystems == null)
                    {
                        return Result.Text.Failed("No systems found in dRofus");
                    }

                    var relevantSystems = AllSystems.Where(s => s.SystemComponentId.ToString() == dRofusId).ToList();

                if (!relevantSystems.Any())
                    {
                    return Result.Text.Failed($"No systems found for system component with ID {dRofusId}");
                    }

                    var systemInfo = string.Join("\n", relevantSystems.Select(s => $"System: {s.Name} (Base Occurrence ID: {s.SystemComponentId}) (Serial number: {s.SerialNumber})"));

                    return Result.Text.Succeeded(systemInfo);
                }

                catch (JsonException ex)
                {
                    return Result.Text.Failed($"JSON parsing error: {ex.Message}");
                }

                catch (Exception ex)
                {
                    return Result.Text.Failed($"General exception: {ex.Message}");
                }
            }

        return Result.Text.Succeeded("Success!");

    }
}