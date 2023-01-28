using Kiwi.Models;
using Kiwi.ViewModels.Dialogs;
using Microsoft.Identity.Client;

namespace Kiwi.Views.Dialogs;

public partial class DeviceCodeDialog : KiwiDialog<DeviceCodeViewModel>
{
    public DeviceCodeDialog WithCode(DeviceCodeResult code)
    {
        ViewModel!.Code = code;
        return this;
    }
}