namespace MESGnattChart
{
    public interface IInput
    {
        void Navigate();
        void SetModel(ExcelPayload payload);
        void Detach();
        event System.Action<ExcelPayload> OnModelUpdated;    // 使用者變更輸入
        event System.Action<ExcelPayload> OnExportRequested; // 點「匯出 Excel」
    }
}