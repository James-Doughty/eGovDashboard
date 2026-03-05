namespace BusinessObjectLayer
{
    public partial interface ITerminal
    {
        public Task<Model.Action_Result> Save(
        Model.Terminal __data
        );
    }
}