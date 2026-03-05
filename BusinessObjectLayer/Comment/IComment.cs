using Model;

namespace BusinessObjectLayer
{
    public interface IComment
    {
        Task<Model.Action_Result> Save(CommentRequest request);
        Task<Model.Action_Result> Delete(CommentRequest request);
    }
}