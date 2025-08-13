using System.Text.Json;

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
            return Result.Text.Failed("Check selection.");
        }

        if (GoNoGo == 2)
        {
            return Result.Text.Failed("Check local circuit numbers, duplicates or blank values detected.");
        }

        if (GoNoGo == 4)
        {
            return Result.Text.Failed("The selected electrical panel has no circuits.");
        }

        if (GoNoGo == 3)
            {
                try
                {
                    var client = new dRofusClientFactory().Create(document);
                    var item = client.GetItem(11821);

                    if (item == null)
                    {
                        return Result.Text.Failed("No item found in dRofus");
                    }

                    return Result.Text.Succeeded(item.ToString());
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