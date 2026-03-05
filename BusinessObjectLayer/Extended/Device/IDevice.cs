using Model;

namespace BusinessObjectLayer
{
    public partial interface IDevice
    {
        Task<bool?> Cancel(Model.Cancel? device_Cancel);
        Task<bool?> Clear_Display(Model.Clear_Display? device_Clear_Display);
        Task<Model.Session?> Connect(string? hsn);
        Task<Action_Result> Delete(int? id);
        Task<bool?> Disconnect(Model.Disconnect? device_Disconnect);
        Task<bool?> Display(Model.Display? device_Display);
        Task<IList<Model.Device>?> Find_Devices(int? accountTypeId);
        Task<Pinged?> Ping(Model.Ping? device_ping);
        Task<Card_Read?> Read_Card(Model.Read_Card device_Read_Card);
        Task<Confirmation_Read?> Read_Confirmation(Model.Read_Confirmation? device_Read_Confirmation);
        Task<Input_Read?> Read_Input(Model.Read_Input? device_Read_Input);
        Task<Manual_Read?> Read_Manual(Model.Read_Manual device_Read_Manual);
        Task<Action_Result> Save(Model.Device __data);
        Task<Terminal_Detail?> TerminalDetails(string? hsn);
    }
}
