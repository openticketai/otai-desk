using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Components;

namespace OtaiDesk.Ui;

public abstract class UiComponent : ComponentBase
{
    protected override void OnParametersSet()
    {
        Validator.ValidateObject(this, new ValidationContext(this), true);
    }
}
